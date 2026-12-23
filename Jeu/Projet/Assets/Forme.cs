using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
namespace Port {
 // Géométrie peinte par sommet. Un seul maillage par groupe rigide.
 internal sealed partial class Forme {
    readonly List<V> pts=new List<V>(64), norm=new List<V>(64);
    readonly List<Vector2> uv=new List<Vector2>(64);
    readonly List<Color32> colors=new List<Color32>(64);
    readonly List<int> ids=new List<int>(128);
    public V origin; public Q axes=Q.identity;
    public const int Bois=1,Pierre=2,Or=3,Toile=4,Feuille=6,Peau=7,Lumiere=9,Teinte=11;
    public static V P(float x,float y,float z)=>new V(x,y,z);
    public static Q R(float x,float y=0,float z=0)=>Q.Euler(x,y,z);
    public static Color32 C(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    public static int T(int c,float k)=>Clamp((int)((c>>16)*k),0,255)*65536+Clamp((int)((c>>8&255)*k),0,255)*256+Clamp((int)((c&255)*k),0,255);
    public static Transform Node(string name,Transform parent,V at){
        var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=at;return t;
    }
    public void Repere(V p,float angle=0){origin=p;axes=R(0,angle);}
    int Add(V p,V n,int c,float mat,float oc=1){
        int i=pts.Count;
        Sommet(axes*p+origin,axes*n,C(c),mat,oc);
        return i;
    }
    void Sommet(V p,V n,Color32 c,float mat,float oc=1){
        pts.Add(p);norm.Add(n);colors.Add(c);uv.Add(new Vector2(mat,oc));
    }
    // Les trois primitives de révolution utilisent les mêmes angles de longitude.
    // Les grands anneaux restent calculés à la demande, sans mémoire persistante.
    [ThreadStatic] static Vector2[][] longitudes;
    static Vector2[] CercleForme(int n){
        if(n<1||n>64)return null;
        if(longitudes==null)longitudes=new Vector2[65][];
        if(longitudes[n]!=null)return longitudes[n];
        var table=new Vector2[n];
        for(int k=0;k<n;k++){
            float angle=2*PI*k/n;
            table[k]=new Vector2(Cos(angle),Sin(angle));
        }
        return longitudes[n]=table;
    }
    void I(int a,int b,int c){ids.Add(a);ids.Add(b);ids.Add(c);}
    public void Tri(V a,V b,V c,int col,int mat=0,V n=default){
        if(n==default)n=V.Cross(b-a,c-a).normalized;
        TriangleForme(a,b,c,col,mat,n);
    }
    // Sur le dessus d'une dalle, la fraction de la première coordonnée est nulle
    // sur tout le contour. Elle augmente vers le centre, y compris sur un éclat.
    public void DessusDalle(V milieu,V a,V b,int ton,int mat,V normale){
        TriangleForme(milieu,a,b,ton,mat,normale,mat+.4f);
    }
    void TriangleForme(V a,V b,V c,int col,int mat,V n,float? premier=null){
        int i=pts.Count;
        V direction=axes*n;Color32 couleur=C(col);
        Sommet(axes*a+origin,direction,couleur,premier??mat);
        Sommet(axes*b+origin,direction,couleur,mat);
        Sommet(axes*c+origin,direction,couleur,mat);
        I(i,i+1,i+2);
    }
    public void Face(V a,V b,V c,V d,int col,int mat=0,V n=default,float oc=1){
        if(n==default)n=V.Cross(b-a,c-a).normalized;
        QuadForme(axes*a+origin,axes*b+origin,axes*c+origin,axes*d+origin,C(col),mat,axes*n,oc);
    }
    void QuadForme(V a,V b,V c,V d,Color32 couleur,int mat,V n,float oc=1){
        int i=pts.Count;
        Sommet(a,n,couleur,mat,oc);Sommet(b,n,couleur,mat,oc);
        Sommet(c,n,couleur,mat);Sommet(d,n,couleur,mat);
        I(i,i+1,i+2);I(i,i+2,i+3);
    }
    public void Box(V p,V size,int c,int m=0,Q rot=default){
        if(rot==default)rot=Q.identity;
        V x=rot*V.right*(size.x*.5f),y=rot*V.up*(size.y*.5f),z=rot*V.forward*(size.z*.5f);
        // Calculer huit positions, mais conserver les 24 sommets et les arêtes franches.
        V a=axes*(p-x-y-z)+origin,b=axes*(p-x+y-z)+origin;
        V d=axes*(p+x-y-z)+origin,e=axes*(p+x+y-z)+origin;
        V g=axes*(p-x-y+z)+origin,h=axes*(p-x+y+z)+origin;
        V j=axes*(p+x-y+z)+origin,k=axes*(p+x+y+z)+origin;
        Color32 couleur=C(c);
        QuadForme(a,b,e,d,couleur,m,axes*(rot*V.back));
        QuadForme(j,k,h,g,couleur,m,axes*(rot*V.forward));
        QuadForme(g,h,b,a,couleur,m,axes*(rot*V.left));
        QuadForme(d,e,k,j,couleur,m,axes*(rot*V.right));
        QuadForme(b,h,k,e,couleur,m,axes*(rot*V.up));
        QuadForme(g,a,d,j,C(T(c,.88f)),m,axes*(rot*V.down));
    }
    public void Bloc(V p,V s,float bevel,int c,int m=Pierre){
        float x=s.x*.5f,y=s.y*.5f,z=s.z*.5f;
        float b=Min(bevel,Min(x,z)*.65f);
        Span<V> ring=stackalloc V[8]{P(-x+b,0,-z),P(-x,0,-z+b),P(-x,0,z-b),P(-x+b,0,z),P(x-b,0,z),P(x,0,z-b),P(x,0,-z+b),P(x-b,0,-z)};
        V top=p+V.up*y,btm=p-V.up*y;
        V S(V a)=>P(a.x*(1-b*.58f/x),0,a.z*(1-b*.58f/z));
        int eclat=T(c,1.035f);
        for(int i=0;i<8;i++){
            V a=ring[i],d=ring[(i+1)%8],l=top+a-V.up*b*.7f,r=top+d-V.up*b*.7f;
            V na=(a+d).normalized,sa=top+S(a),sd=top+S(d);
            Face(btm+a,l,r,btm+d,c,m,na);
            Face(l,sa,sd,r,eclat,m,(na+V.up).normalized);
            Tri(top,sa,sd,c,m,V.up);
        }
    }
    public void Bar(V a,V b,float w,int c,int m=Bois,float thickness=0){
        V direction=(b-a).normalized;
        Box((a+b)*.5f,P(w,thickness>0?thickness:w,V.Distance(a,b)),c,m,Q.LookRotation(direction,Abs(direction.y)>.999f?V.forward:V.up));
    }
    public void Rod(V a,V b,float ra,float rb,int col,int mat=0,int count=10,bool caps=true){
        V axis=b-a;float len=axis.magnitude;if(len<.0001f)return;
        axis/=len;
        V u=V.Cross(Abs(axis.y)<.95f?V.up:V.forward,axis).normalized,w=V.Cross(axis,u);
        int id=pts.Count;
        var cercle=CercleForme(count);
        Color32 couleur=C(col);
        for(int j=0;j<count;j++){
            float th=2*PI*j/count;
            Vector2 sc=cercle==null?new Vector2(Cos(th),Sin(th)):cercle[j];
            V D=u*sc.x+w*sc.y,n=axes*((D+axis*((ra-rb)/len)).normalized);
            Sommet(axes*(a+D*ra)+origin,n,couleur,mat,.95f);
            Sommet(axes*(b+D*rb)+origin,n,couleur,mat);
        }
        // Conserver l'aller-retour du repère des bouchons, jusque dans les arrondis.
        bool bas=caps&&ra>.0001f,haut=caps&&rb>.0001f;
        Q inverse=bas||haut?Q.Inverse(axes):Q.identity;
        V d=bas&&count>0?inverse*(pts[id]-origin):default;
        V f=haut&&count>0?inverse*(pts[id+1]-origin):default;
        for(int j=0;j<count;j++){
            int i=id+j*2,k=id+(j+1)%count*2;
            I(i,k,i+1);I(i+1,k,k+1);
            if(bas){
                V e=inverse*(pts[k]-origin);
                Tri(a,e,d,col,mat,-axis);d=e;
            }
            if(haut){
                V g=inverse*(pts[k+1]-origin);
                Tri(b,f,g,col,mat,axis);f=g;
            }
        }
    }
    public void Band(V p,float r,float h,int c,int m=Or,int sides=14)=>Rod(p-V.up*(h/2),p+V.up*(h/2),r,r,c,m,sides);
    public void Rope(V a,V b,float arc,float r,int c=0x8f5833,int count=10){
        V prev=a;
        for(int i=1;i<=count;i++){
            float t=(float)i/count;
            V p=V.Lerp(a,b,t)-V.up*(4*t*(1-t)*arc);
            Rod(prev,p,r,r,c,Toile,6,false);prev=p;
        }
    }
    public void Ball(V p,V r,int col,int mat=0,int N=12,Q rot=default){
        if(rot==default)rot=Q.identity;
        int rows=Max(3,N/2),id=pts.Count;
        var cercle=CercleForme(N);
        for(int j=0;j<=rows;j++){
            float a=PI*(j/(float)rows-.5f),h=Sin(a),w=Cos(a);
            for(int k=0;k<N;k++){
                float b=k*2*PI/N;
                Vector2 sc=cercle==null?new Vector2(Cos(b),Sin(b)):cercle[k];
                V v=P(w*sc.x,h,w*sc.y);
                V n=P(v.x/r.x,v.y/r.y,v.z/r.z).normalized;
                Add(p+rot*V.Scale(v,r),rot*n,col,mat,.94f+.06f*h);
            }
        }
        for(int j=0;j<rows;j++)for(int k=0;k<N;k++){
            int i=id+j*N+k,l=id+j*N+(k+1)%N;
            if(j>0)I(i,i+N,l);if(j<rows-1)I(l,i+N,l+N);
        }
        if(mat==53)MarquerTour(id,N,32);
    }
    // Un tour complet vaut un nombre entier de maillons. Les deux
    // premières coordonnées encodent l'angle sans couture au dernier sommet.
    // Les coordonnées sont écrites au repos et suivent le coude articulé.
    internal const int AcierDecore=56;
    List<Vector4> patrons;
    void MarquerTour(int debut,int tour,int anneaux){
        patrons??=new List<Vector4>();
        while(patrons.Count<debut)patrons.Add(Vector4.zero);
        for(int i=debut;i<pts.Count;i++){
            float a=2*PI*((i-debut)%tour)/tour;
            if(anneaux==0){
                // Une seule île par côté du plastron, sans projection sur le dos.
                float u=(Min(a,2*PI-a)-.792f)/.576f+.5f;
                float v=(pts[i].y-.339f)/.159f+.5f;
                patrons.Add(new Vector4(u,v,0,0));
            }else patrons.Add(new Vector4(Sin(a),Cos(a),pts[i].y*103f,anneaux));
        }
    }
    void ReporterDessin(Mesh mesh){
        if(patrons==null)return;
        while(patrons.Count<pts.Count)patrons.Add(Vector4.zero);
        mesh.SetUVs(2,patrons);
    }
    // Sections elliptiques. Chaque entrée contient hauteur, demi-largeur, profondeur, décalage.
    public void Loft(int c,int mat,int N,params (float y,float x,float z,float dz)[] rings){
        int id=pts.Count;
        var cercle=CercleForme(N);
        for(int j=0;j<rings.Length;j++){
            var row=rings[j];var a=rings[Max(0,j-1)];var b=rings[Min(j+1,rings.Length-1)];
            for(int k=0;k<N;k++){
                float an=2*PI*k/N,x=cercle==null?Sin(an):cercle[k].y,z=cercle==null?Cos(an):cercle[k].x;
                V n=V.Cross(P(z*row.x,0,-x*row.z),P((b.x-a.x)*x,b.y-a.y,(b.z-a.z)*z+b.dz-a.dz)).normalized;
                Add(P(row.x*x,row.y,row.z*z+row.dz),n,c,mat);
                if(j==0)continue;
                int i=id+j*N+k,l=id+j*N+(k+1)%N;
                I(i-N,l-N,i);I(l-N,l,i);
            }
        }
        if(mat==53)MarquerTour(id,N,N==18?27:72);
    }
    // Les éclats d'une pierre partagent la même coupe dans la texture.
    List<Vector2> coupes;
    public void Veine(V centre,float angle,Vector2 origine,float taille){
        if(coupes==null)coupes=new List<Vector2>(pts.Count);
        float c=Cos(angle)*taille,s=Sin(angle)*taille;
        for(int i=coupes.Count;i<pts.Count;i++){
            V q=pts[i]-centre;
            coupes.Add(origine+new Vector2((q.x*c-q.z*s)*.5625f,q.z*c+q.x*s));
        }
    }
    public Transform Finish(string name,Transform parent,Material mat,V at=default,bool shadow=true){
        var tr=Node(name,parent,at);
        Mesh mesh=new Mesh{name=name};
        if(pts.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(pts);mesh.SetNormals(norm);mesh.SetColors(colors);mesh.SetUVs(0,uv);
        ReporterDessin(mesh);
        if(coupes!=null)mesh.SetUVs(1,coupes);
        mesh.SetTriangles(ids,0,true);
#if PORT_ESSAI
        mesh.UploadMeshData(false); // Le parcours d'essai vérifie les volumes de vol triangle par triangle.
#else
        mesh.UploadMeshData(true);
#endif
        tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        MeshRenderer mr=tr.gameObject.AddComponent<MeshRenderer>();mr.sharedMaterial=mat;
        mr.shadowCastingMode=shadow?ShadowCastingMode.TwoSided:ShadowCastingMode.Off;
        mr.receiveShadows=true;return tr;
    }
    public static void Embleme(Forme f,V p,float w,int col,bool front=true){
        Ecusson(f,(x,y)=>p+P(x*w,y*w,0),col,front?V.forward:V.back);
    }
    public static void Ecusson(Forme f,System.Func<float,float,V> pose,int col,V n,int decoupe=2){
        void Piece(Vector2 a,Vector2 b,Vector2 c,int profondeur=-1){
            if(profondeur==-1)profondeur=decoupe;
            if(profondeur==0){f.Tri(pose(a.x,a.y),pose(b.x,b.y),pose(c.x,c.y),col,Toile,n);return;}
            var d=(a+b)*.5f;var e=(b+c)*.5f;var g=(a+c)*.5f;
            int k=profondeur-1;
            Piece(a,d,g,k); Piece(d,e,g,k); Piece(g,e,c,k);Piece(d,b,e,k);
        }
        for(int s=-1;s<=1;s+=2){
            Vector2 F(float x,float y)=>new Vector2(s*x,y);
            var haut=F(0,.28f);var nez=F(0,-.55f);
            var front=F(.23f,.20f);var oreille=F(.455f,.53f);
            var joue=F(.316f,-.015f);
            var oeil=F(.081f,-.056f);var coin=F(.231f,.039f);
            var bas=F(.124f,-.129f);var pointe=F(.37f,-.181f);
            Piece(haut,front,oeil);Piece(haut,oeil,nez);
            Piece(oeil,front,coin);Piece(oreille,joue,front);
            Piece(joue,coin,front);Piece(joue,coin,bas);
            Piece(joue,pointe,bas);Piece(bas,nez,oeil);
            Piece(nez,bas,F(.21f,-.168f));
        }
    }
 }
}
