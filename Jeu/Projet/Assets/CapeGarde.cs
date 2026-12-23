using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Forme {
    // Une cape, une seule pièce au calcul des ombres. Les os et le tissu ont
    // la même origine au repos, à hauteur des deux attaches du dos.
    internal Transform Finish(string nom,Transform parent,OmbresMaelle mat,V origine,
                              Transform[] plis,System.Func<V,BoneWeight> peser){
        mat.Relief(nom,pts,norm,ids,uv);
        var racine=Node(nom,parent,origine);
        var matrices=new Matrix4x4[plis.Length];
        for(int i=0;i<plis.Length;i++){
            plis[i]=Node("Pli de cape "+i,racine,V.zero);
            matrices[i]=Matrix4x4.identity;
        }
        var poids=new BoneWeight[pts.Count];
        for(int i=0;i<poids.Length;i++)poids[i]=peser(pts[i]);
        var mesh=new Mesh{name=nom};
        mesh.SetVertices(pts);
        mesh.SetNormals(norm);
        mesh.SetColors(colors);
        mesh.SetUVs(0,uv);
        mesh.SetTriangles(ids,0,true);
        mesh.bindposes=matrices;
        mesh.boneWeights=poids;
        var rendu=racine.gameObject.AddComponent<SkinnedMeshRenderer>();
        rendu.sharedMesh=mesh;
        rendu.bones=plis;
        rendu.rootBone=racine;
        rendu.quality=SkinQuality.Bone4;
        rendu.sharedMaterial=mat.tissu;
        rendu.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        rendu.localBounds=new Bounds(P(0,-.58f,-.48f),P(1.8f,1.66f,1.65f));
        return racine;
    }

    // Le même sommet sert aux deux faces voisines sauf au changement de
    // matière. La normale reste continue sous la broderie et les deux galons.
    internal int FilDeCape(V p,V n,int couleur,int mat)=>Add(p,n,couleur,mat);
    internal void PointDeCape(int a,int b,int c)=>I(a,b,c);
 }

 internal sealed partial class Maelle {
    const int EtagesCape=10;
    readonly Transform[] plisCape=new Transform[3*(EtagesCape+1)];
    static float AmpleurCape(float t)=>.173f+.077f*(1-Exp(-5.7f*t))+.299f*SmoothStep(0,1,InverseLerp(.391f,1,t));

    // La couture suit la gorge du col. La pente aux épaules se raccorde
    // progressivement au tombé vertical, sans palier à la première rangée.
    static V CoupeCape(float u,float t){
        float a=Abs(u),ouvert=SmoothStep(0,1,InverseLerp(.54f,1,t));
        float retombe=.036f*(1-u*u)*Exp(-8*t);
        float retour=SmoothStep(0,1,InverseLerp(.69f,1,a));
        float ourlet=a<.1875f?.24f*(1-a/.1875f):
            a<.78f?.154f*(a-.1875f)/.5925f:.154f-.091f*(a-.78f)/.22f;
        float x=u*AmpleurCape(t)-Sign(u)*retour*ouvert*.112f;
        float y=-1.161f*t-retombe+ouvert*(ourlet+.008f*Sin(u*7.91f));
        float roule=1-Exp(-11.4f*t);
        float z=-.111f*(1-u*u)-(.028f+.087f*u*u)*roule-.128f*t-.049f*t*t;
        float fronces=(1-Exp(-8.5f*t))*(.23f+.77f*SmoothStep(0,1,a*1.52f));
        float plis=Sin(14.8f*u+.28f*Sin(5*t+3*u))+.29f*Sin(26*u-2.3f*t);
        z+=fronces*((.015f+.025f*t)*plis+.005f*Cos(34*u+5*t));
        z+=retour*ouvert*.109f-.011f*Sin(t*5*PI-.81f*a)*t*(1-t);
        return P(x,y,z);
    }
    static V NormaleCape(float u,float t){
        V travers=CoupeCape(Min(u+.006f,1),t)-CoupeCape(Max(u-.006f,-1),t);
        V pente=CoupeCape(u,Min(t+.004f,1))-CoupeCape(u,Max(t-.004f,0));
        return V.Cross(travers*100,pente*100).normalized;
    }

    static BoneWeight PoidsCape(V p){
        // Même interpolation dans l'épaisseur de la broderie et du drap.
        float t=Clamp01((-p.y-.077f)/1.10f);
        float a=Clamp(p.x/AmpleurCape(-p.y/1.161f),-1,1);
        float v=t*EtagesCape;
        int ligne=Min(EtagesCape-1,(int)v);
        float y=v-ligne,x=Abs(a);
        int i=ligne*3+1,j=a<0?i-1:i+1;
        if(y>.5f){i+=3;j+=3;y=1-y;return PoidsPlis(i,j,-3,x,y);}
        return PoidsPlis(i,j,3,x,y);
    }
    static BoneWeight PoidsPlis(int i,int j,int pas,float x,float y){
        if(x>.5f){int k=i;i=j;j=k;x=1-x;}
        bool cote=x>y;
        return new BoneWeight{
            boneIndex0=i,weight0=(1-x)*(1-y),
            boneIndex1=cote?j:i+pas,weight1=cote?x*(1-y):y*(1-x),
            boneIndex2=cote?i+pas:j,weight2=cote?y*(1-x):x*(1-y),
            boneIndex3=j+pas,weight3=x*y
        };
    }

    void MonterCapeGarde(){
        var f=new Forme();
        const int nx=98,ny=80,hauteur=ny-4,centre=nx/2;
        float Largeur(int i)=>i==0?-1:i==nx?1:(i-centre)*(.979f/(centre-1));
        float Longueur(int j)=>j<=hauteur?j*(.955f/hauteur):
            j==hauteur+1?.959f:j==hauteur+2?.981f:j==hauteur+3?.985f:1;
        var points=new V[(ny+1)*(nx+1)];
        var normales=new V[points.Length];
        for(int j=0;j<=ny;j++)for(int i=0;i<=nx;i++){
            float u=Largeur(i),t=Longueur(j);
            int k=j*(nx+1)+i;
            points[k]=CoupeCape(u,t);
            normales[k]=NormaleCape(u,t);
        }
        var marques=new int[points.Length*3];
        int Fil(int i,int j,int couche){
            int k=j*(nx+1)+i,cle=3*k+couche;
            if(marques[cle]==0){
                float u=Largeur(i),t=Longueur(j);
                float creux=.925f-.064f*Sin(14.8f*u+.28f*Sin(5*t+3*u));
                creux*=1-.16f*Exp(-16*t)-.077f*Exp(-55*Abs(u));
                float ombre=creux*(.817f+.18f*SmoothStep(0,1,t*8));
                int ton=couche==0?0xfff2e9:couche==1?0xffda81:0xffbd5e;
                int couleur=T(ton,couche==0?ombre:.97f+.03f*Cos(36*u));
                marques[cle]=1+f.FilDeCape(points[k],normales[k],couleur,couche==0?Teinte:Toile);
            }
            return marques[cle]-1;
        }
        for(int j=0;j<ny;j++)for(int i=0;i<nx;i++){
            int couche=(i==0||i==nx-1||j==ny-1)?1:(j==hauteur||j==hauteur+2)?2:0;
            int a=Fil(i,j,couche),b=Fil(i+1,j,couche);
            int c=Fil(i+1,j+1,couche),d=Fil(i,j+1,couche);
            f.PointDeCape(a,b,c);f.PointDeCape(a,c,d);
        }

        // Un galon rond donne de l’épaisseur au bord vu de profil.
        for(int cote=0;cote<=nx;cote+=nx){
            f.BordLisse(ny-1,j=>points[(j+1)*(nx+1)+cote],.0034f,0xe4ac58,Toile,5);
        }
        f.BordLisse(nx,i=>points[ny*(nx+1)+i],.0035f,0xffce71,Toile,5);

        // Reprendre la diagonale du drap pour plaquer chaque point du fil
        // ivoire sur son pli, même au creux des oreilles du renard.
        int Broder(Vector2 motif,int ton){
            float y=.281f+motif.y*.00242f,x=motif.x*.00303f;
            float t=y/1.161f;
            for(int i=0;i<3;i++){
                float u=x/AmpleurCape(t);
                t=(y-.036f*(1-u*u)*Exp(-8*t))/1.161f;
            }
            float col=centre+x/AmpleurCape(t)*((centre-1)/.979f),ligne=t*(hauteur/.955f);
            int a=(int)col,b=(int)ligne,k=b*(nx+1)+a;
            float du=col-a,dv=ligne-b;
            V Interpoler(V[] table)=>table[k]*(1-Max(du,dv))+table[k+nx+2]*Min(du,dv)
                +(du>dv?table[k+1]:table[k+nx+1])*Abs(du-dv);
            V n=Interpoler(normales).normalized;
            return f.FilDeCape(Interpoler(points)+n*.0026f,n,ton,Toile);
        }
        // Les angles sont relevés autour de l'axe du museau, en unités du dessin.
        const int rang=12;
        var triangle=new int[(rang+1)*(rang+1)];
        void Piece(Vector2 a,Vector2 b,Vector2 c,int ton){
            if((b.x-a.x)*(c.y-a.y)<(c.x-a.x)*(b.y-a.y)){var q=b;b=c;c=q;}
            for(int j=0;j<=rang;j++)for(int i=0;i<=rang-j;i++){
                int k=j*(rang+1)+i;
                Vector2 p=a+((b-a)*i+(c-a)*j)/rang;
                triangle[k]=Broder(p,T(ton,1-.041f*Abs(Sin(1.27f*p.y+.49f*p.x))));
                if(j>0){
                    f.PointDeCape(triangle[k-rang-1],triangle[k-rang],triangle[k]);
                    if(i>0)f.PointDeCape(triangle[k-rang-1],triangle[k],triangle[k-1]);
                }
            }
        }
        for(int s=-1;s<=1;s+=2){
            Vector2 F(float x,float y)=>new Vector2(x*s,y);
            var front=F(0,-41);var oreille=F(43,-62);var baseOreille=F(22,-30);
            var tempe=F(35,-17);var oeil=F(9,4);var oeilBas=F(16,12);
            var joue=F(43,21);var bas=F(24,20);var nez=F(0,72);
            Piece(oreille,tempe,baseOreille,0xffeab9);
            Piece(front,baseOreille,tempe,0xfadba2);
            Piece(front,tempe,oeil,0xffe4ae);
            Piece(tempe,joue,oeilBas,0xffe8b1);
            Piece(front,oeil,nez,0xffe3aa);
            Piece(oeil,bas,nez,0xfadd9f);
        }
        pan=f.Finish("Cape de la Garde",buste,mat,P(0,.508f,-.058f),plisCape,PoidsCape);
    }

    void AnimerCapeGarde(float t,float cyclePas,float marche,float course){
        // Les trois attaches hautes ne bougent jamais dans le repère du buste.
        // Intégrer chaque bande depuis l'épaule conserve sa longueur pendant le vol.
        float vent=Sin(1.78f*t)+.43f*Sin(3.09f*t);
        for(int k=0;k<3;k++){
            int cote=k-1;
            V precedent=P(0,-.077f,-.148f),mobile=precedent;
            Q amont=Q.identity;
            for(int j=1;j<=EtagesCape;j++){
                float u=j/(float)EtagesCape;
                V repos=P(0,-.077f-1.10f*u,-.148f-.177f*u);
                float pas=Sin(cyclePas-2.86f*u+.49f*cote);
                float souffle=Sin(t*2.69f-4.75f*u+.85f*cote);
                float onde=Sin(2*cyclePas-5.2f*u+.31f*cote);
                float pression=marche*(19+course*16+(2.4f+course*1.8f)*pas*cote+
                    u*(2.8f+course*4.2f)*onde);
                float levee=pression*(1-Exp(-5*u))+u*(2.2f*souffle+1.52f*vent);
                float derive=u*(1.55f*vent+1.21f*souffle+marche*pas*4.2f);
                Q rotation=R(levee,u*(1.87f*souffle+marche*pas*5.1f),derive);
                // Les deux extrémités donnent les tangentes du pli.
                V segment=repos-precedent;
                mobile+=.5f*(amont*segment+rotation*segment);
                plisCape[j*3+k].SetLocalPositionAndRotation(mobile-rotation*repos,rotation);
                precedent=repos;
                amont=rotation;
            }
        }
    }
 }
}
