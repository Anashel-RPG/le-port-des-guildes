using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Forme {
    // Sections fermées avec des normales communes aux faces voisines.
    // Le premier et le dernier anneau peuvent être cachés sous une autre pièce.
    public void Galbe(int tour,int rangs,System.Func<float,int,V> point,int couleur,int mat){
        int debut=pts.Count;
        for(int i=0;i<=rangs;i++)for(int k=0;k<tour;k++)
            Add(point(k*(2*PI/tour),i),V.up,couleur,mat);
        for(int i=0;i<=rangs;i++)for(int k=0;k<tour;k++){
            int ligne=debut+i*tour;
            int j=ligne+k,g=ligne+(k+tour-1)%tour,d=ligne+(k+1)%tour;
            V transverse=pts[d]-pts[g];
            V pente=pts[i<rangs?j+tour:j]-pts[i==0?j:j-tour];
            norm[j]=V.Cross(transverse,pente).normalized;
            if(i==0)continue;
            I(j-tour,d-tour,j);I(d-tour,d,j);
        }
        if(mat==53||mat==AcierDecore)MarquerTour(debut,tour,mat==AcierDecore?0:44);
    }
    // La zone du coude reste continue. Les deux os sont les pivots du jeu.
    // Les poids sont calculés une seule fois, dans la pose de repos.
    public SkinnedMeshRenderer BrasSouple(Transform bras,V pivot,OmbresMaelle mat){
        mat.Relief(bras.name,pts,norm,ids,uv);
        var poids=new BoneWeight[pts.Count];
        for(int j=0;j<pts.Count;j++){
            V p=pts[j]-pivot;
            // La peau se replie côté paume. Élargir la transition sur cette face.
            float etendue=.087f+.032f*InverseLerp(-.021f,.041f,p.z);
            float w=InverseLerp(etendue,-etendue,p.y);
            w=Lerp(w,SmoothStep(0,1,w),.46f);
            poids[j]=new BoneWeight{
                boneIndex0=w<.5f?0:1,boneIndex1=w<.5f?1:0,
                weight0=Max(w,1-w),weight1=Min(w,1-w)};
        }
        var mesh=new Mesh{name=bras.name};
        mesh.SetVertices(pts);
        mesh.SetNormals(norm);
        mesh.SetColors(colors);
        mesh.SetUVs(0,uv);
        ReporterDessin(mesh);
        mesh.SetTriangles(ids,0,true);
        mesh.bindposes=new[]{Matrix4x4.identity,Matrix4x4.Translate(-pivot)};
        mesh.boneWeights=poids;
        var rendu=bras.gameObject.AddComponent<SkinnedMeshRenderer>();
        rendu.sharedMesh=mesh;
        rendu.rootBone=bras;
        rendu.quality=SkinQuality.Bone2;
        rendu.sharedMaterial=mat.tissu;
        rendu.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        return rendu;
    }
 }

 internal sealed partial class Maelle {
    const int Basane=0x693628,Tranche=0xb97642,Laiton=0xda9947;
    void Membres(int i,int s){
        var f=new Forme();
        if(garde)CuisseGarde(f,s);else HautDeChausse(f,s);
        cuisse[i]=f.Finish("Jambe",bassin,mat,P(.115f*s,0,0));
        f=new Forme();
        if(garde)GreveGarde(f,s);else Guetre(f,s);
        mollet[i]=f.Finish("Guêtre",cuisse[i],mat,P(0,-.404f,0));
        f=new Forme();
        if(garde)SoleretGarde(f,s);else Botte(f,s);
        pied[i]=f.Finish("Botte",mollet[i],mat,P(0,-.382f,0));

        f=new Forme();
        if(garde)MancheGarde(f,s);
        else{
            DuPoignetALaClavicule(f,s);
            if(s<0)Bretelle(f);else Epauliere(f);
        }
        bras[i]=Node("Bras et épaulière",buste,P(s*.247f,.46f,0));
        V coude=P(0,-.29f,0);
        var peau=f.BrasSouple(bras[i],coude,mat);
        f=new Forme();
        if(garde)GanteletGarde(f,s);
        else{
            Brassard(f,s);
            MainGantee(f,s);
        }
        avant[i]=f.Finish("Brassard",bras[i],mat,coude);
        peau.bones=new[]{bras[i],avant[i]};
        // Unity consulte les matrices de repos dès que le volume est fixé.
        // Les deux os doivent déjà être liés au maillage.
        peau.localBounds=new Bounds(P(0,-.18f,.04f),P(.62f,.82f,.7f));
    }

    static void DuPoignetALaClavicule(Forme f,int s){
        // Sections à hauteur, demi-largeur, demi-profondeur et centre variables.
        // Le pouce est en avant. L'olécrâne dessine une petite saillie à l'arrière.
        var sections=new (float y,float x,float z,float dx,float dz)[]{
            (-.518f,.031f,.036f,0,0),(-.462f,.038f,.044f,0,0),
            (-.407f,.048f,.054f,.002f,.002f),(-.377f,.055f,.06f,.004f,.003f),
            (-.355f,.056f,.06f,.004f,.002f),(-.336f,.054f,.058f,.003f,0),
            (-.318f,.052f,.054f,.002f,-.002f),(-.303f,.051f,.054f,.001f,-.005f),
            (-.29f,.051f,.054f,0,-.008f),(-.278f,.051f,.053f,0,-.006f),
            (-.261f,.051f,.054f,-.001f,-.003f),(-.243f,.052f,.058f,-.002f,0),
            (-.221f,.054f,.063f,-.003f,.003f),(-.188f,.056f,.068f,-.004f,.006f),
            (-.156f,.06f,.072f,-.004f,.006f),(-.125f,.061f,.069f,-.001f,.003f),
            (-.099f,.065f,.07f,.002f,0),(-.073f,.073f,.074f,.003f,-.002f),
            (-.047f,.08f,.079f,0,-.003f),(-.02f,.083f,.081f,-.007f,-.003f),
            (.008f,.079f,.08f,-.013f,0),(.031f,.073f,.071f,-.023f,0),
            (.051f,.06f,.055f,-.034f,0),(.062f,.044f,.032f,-.047f,0),
            (.066f,.008f,.006f,-.062f,0)
        };
        f.Galbe(22,sections.Length-1,(a,j)=>{
            var q=sections[j];
            float os=.003f*Cos(2*a)*Clamp01(1-Abs(q.y+.29f)/.04f);
            return P(q.dx*s+(q.x+os)*Sin(a),q.y,q.dz+q.z*Cos(a));
        },Sable,Peau);
    }

    static void Bretelle(Forme f){
        V Bande(float u,float v){
            float a=PI*u;
            float x=.053f+.027f*v-.01f*Cos(a);
            return P(x,-.021f+.096f*Sin(a)-.005f*v*v,.092f*Cos(a));
        }
        // Empiècement cousu sur l'épaule gauche.
        for(int j=0;j<14;j++){
            float a=j/14f,b=(j+1)/14f;
            for(int k=-1;k<=1;k+=2){
                V p=Bande(a,k),q=Bande(b,k);
                V n=P(k*.14f,Sin(PI*a),Cos(PI*a)).normalized;
                f.Face(Bande(a,0),p,q,Bande(b,0),Basane,Peausserie,n);
                f.Bar(p,q,.005f,Tranche,Peausserie);
                f.Face(p,q,q-n*.014f,p-n*.014f,0x512723,Peausserie,V.right*k);
            }
        }
        for(int j=-1;j<=1;j+=2)
            f.Ball(Bande(.5f+j*.376f,0),V.one*.009f,Laiton,Or,8);
    }

    static void Brassard(Forme f,int s){
        // Un canon de cuir aminci au poignet, deux sangles de serrage et un renfort latéral.
        float Rayon(float t)=>.046f+.019f*t+.005f*t*t;
        V Manche(float a,float t,float epaisseur=0){
            float r=Rayon(t)+epaisseur;
            return P(Sin(a)*r,-.242f+.162f*t+.016f*t*t*s*Sin(a),
                Cos(a)*(r+.003f)+.003f*t);
        }
        f.Galbe(20,5,(a,j)=>Manche(a,j*.2f),Basane,Peausserie);
        for(int j=0;j<2;j++){
            float t=j==0?.096f:.87f,h=j==0?.074f:.101f;
            f.Galbe(20,4,(a,k)=>Manche(a,t+h*(k*.5f-1),.003f+.004f*Sin(k*PI/4)),
                j==0?0x975032:0x804228,Peausserie);
            for(int k=-1;k<=1;k+=2){
                float v=t+k*h;
                f.Galbe(20,1,(a,m)=>Manche(a,v+.018f*(m-.5f),.004f),Tranche,Peausserie);
            }
            for(int k=-1;k<=1;k+=2)
                f.Ball(Manche(s*PI*.5f+k*.924f,t,.007f),V.one*.0057f,Laiton,Or,7);
        }
        // Le retour du cuir recouvre sa tranche jusqu'à la peau.
        for(int k=0;k<2;k++)
            f.Galbe(20,3,(a,j)=>Manche(a,k+(k==1?1:-1)*.014f*Sin(j*PI/3),
                -.006f*(k==1?j:3-j)),0x915639,Peausserie);
        V Plaque(float u,float t)=>Manche(s*PI*.5f+.409f*u,t,.008f+.002f*(1-u*u));
        for(int k=-2;k<2;k++){
            float u=k*.5f,v=u+.5f;
            for(int j=0;j<6;j++){
                float a=j/6f,b=(j+1)/6f;
                f.Face(Plaque(u,a),Plaque(v,a),Plaque(v,b),Plaque(u,b),0x82452b,Peausserie);
            }
        }
        for(int k=-1;k<=1;k+=2){
            for(int j=0;j<8;j++){
                float t=j*.125f;
                f.Bar(Plaque(k,t),Plaque(k,t+.125f),.0038f,Tranche,Peausserie);
            }
            f.Ball(Plaque(0,.5f+.39f*k),V.one*.008f,Fil,Or,8);
        }
    }
    static void MainGantee(Forme f,int s){
        // Le dos du gant regarde vers le côté extérieur. La paume est tournée
        // vers la hanche. Le pouce reste en avant, contre l'index replié.
        f.Loft(Basane,Peausserie,16,
            (-.326f,.024f,.045f,.001f),(-.313f,.032f,.054f,.001f),
            (-.291f,.034f,.052f,.005f),(-.271f,.034f,.048f,.002f),
            (-.247f,.035f,.044f,0),(-.226f,.041f,.047f,0));
        V Patte(float u,float v)=>P(s*(.035f-.006f*Pow(2*u-1,2)-.002f*v),
              -.269f-.043f*v+.006f*Cos(u*2*PI)*v,.068f*(u-.5f)+.003f);
        for(int i=0;i<8;i++){
            float a=i*.125f,b=a+.125f;
            f.Face(Patte(a,0),Patte(b,0),Patte(b,1),Patte(a,1),0x805137,Peausserie,s*V.right);
            f.Rod(Patte(a,1),Patte(b,1),.0027f,.0027f,Tranche,Peausserie,5,false);
            f.Rod(Patte(a,.86f),Patte(a+.073f,.86f),.0011f,.0011f,Lin,Toile,5,false);
        }
        for(int k=0;k<2;k++)f.Ball(Patte(.14f+.72f*k,.23f),V.one*.0044f,Laiton,Or,7);

        for(int k=0;k<4;k++){
            float z=.037f-.024f*k;
            float r=.0119f-.00074f*k;
            float l=k==3?.069f:k==1?.092f:.086f;
            float pli=.044f+.004f*k;
            V Centre(float t)=>P(s*(.004f+.018f*t-pli*t*t*t),-.309f-l*t+.006f*t*t*t,z-.002f*k*t);
            void Phalanges(float debut,float fin,int n,int ton,int matiere){
                f.Galbe(9,n,(a,j)=>{
                    float t=Lerp(debut,fin,(float)j/n);
                    float rayon=r*(matiere==Peau?1.01f-.17f*t:1.12f);
                    if(t>.9f)rayon*=Sqrt(Max(.003f,1-Pow((t-.9f)*10,2)));
                    V direction=(Centre(t+.001f)-Centre(t-.001f)).normalized;
                    V cote=V.Cross(V.forward,direction).normalized;
                    return Centre(t)+rayon*(cote*Cos(a)+V.forward*Sin(a));
                },ton,matiere);
            }
            Phalanges(0,.29f,2,Teck,Peausserie);
            Phalanges(.275f,1,8,Sable,Peau);
        }
        V Pouce(float t)=>P(-s*( .012f+.046f*t),-.275f-.074f*t,.034f+.078f*t-.056f*t*t);
        f.Galbe(10,10,(a,j)=>{
            float t=j*.1f;
            V axe=(Pouce(t+.01f)-Pouce(t-.01f)).normalized;
            V d=V.Cross(V.forward,axe).normalized;
            float r=j==10?.0004f:.019f-.007f*t;
            return Pouce(t)+r*(d*Cos(a)+V.Cross(axe,d)*Sin(a));
        },Curry,Peau);
        f.Rod(Pouce(0),Pouce(.42f),.022f,.018f,Teck,Peausserie,10);
    }

    static void HautDeChausse(Forme f,int s){
        // Même pièce de toile du bassin à la rotule. Les plis sont pris dans le volume.
        var profils=new (float y,float x,float z,float avant)[]{
            (-.491f,.005f,.006f,0),(-.481f,.041f,.043f,0),(-.459f,.066f,.069f,.003f),
            (-.432f,.079f,.081f,.007f),(-.405f,.084f,.091f,.008f),
            (-.385f,.084f,.09f,.009f),(-.363f,.081f,.085f,.006f),
            (-.32f,.083f,.089f,0),(-.263f,.09f,.095f,-.006f),
            (-.21f,.097f,.105f,-.008f),(-.136f,.104f,.117f,-.007f),
            (-.073f,.11f,.122f,-.003f),(-.019f,.108f,.117f,0),(.061f,.068f,.076f,0)
        };
        const int sousCoupes=4;
        f.Galbe(20,(profils.Length-1)*sousCoupes,(a,j)=>{
            int i=Min(j/sousCoupes,profils.Length-2);
            float u=(float)j/sousCoupes-i;
            var p=profils[i];var q=profils[i+1];
            float y=Lerp(p.y,q.y,u),x=Lerp(p.x,q.x,u),z=Lerp(p.z,q.z,u);
            float biais=Sin(a+.61f*s);
            float t=(y+.345f+.019f*biais+.008f*Sin(2*a))/.125f;
            float pli=(.006f*Sin(t*17)+.004f*Cos(t*27-2*a))*Exp(-4*t*t);
            return P((x+pli)*Sin(a),y,(z+pli)*Cos(a)+Lerp(p.avant,q.avant,u));
        },Denim,Toile);
    }

    static void Guetre(Forme f,int s){
        f.Loft(0x70422d,Peausserie,18,
            (-.39f,.058f,.062f,.003f),(-.348f,.06f,.064f,0),
            (-.33f,.061f,.067f,-.002f),(-.308f,.057f,.065f,-.005f),
            (-.274f,.06f,.071f,-.008f),(-.232f,.068f,.079f,-.011f),
            (-.187f,.079f,.089f,-.012f),(-.148f,.085f,.091f,-.008f),
            (-.117f,.082f,.088f,-.002f),(-.082f,.08f,.087f,0));
        // Revers de lin roulé sans anneau saillant. Le pli remonte sur le tibia.
        f.Galbe(24,12,(a,j)=>{
            float t=j/12f;
            float r=.079f+.016f*Pow(Max(0,Sin(t*PI)),.52f)+.005f*Sin(t*3*PI+.93f*Cos(a));
            return P(r*Sin(a),-.134f+.121f*t+.008f*Sin(a+1.12f*s)
                +.006f*Cos(2*a+4*t),(r+.006f)*Cos(a)-.002f);
        },0xd5ac7c,Toile);
        f.Galbe(24,5,(a,j)=>{
            float r=.089f+.014f*Sin(j*PI/5);
            return P(r*Sin(a),-.126f+.007f*j+.01f*Cos(a)+.009f*Sin(2*a+s),r*Cos(a));
        },0xeaca98,Toile);
        f.Box(P(s*.099f,-.114f,-.013f),P(.015f,.083f,.027f),Basane,Peausserie,R(0,0,-s*5));
        f.Ball(P(s*.108f,-.136f,-.013f),V.one*.009f,Fil,Or,8);
        for(int k=0;k<2;k++){
            float y=k==0?-.181f:-.322f,rayon=k==0?.087f:.067f;
            float z=k==0?-.011f:-.003f;
            V Bride(float a,float v){
                float r=rayon+.002f*(1-v*v)+.002f*v;
                return P(r*Sin(a),y+.015f*v+.006f*Sin(a+s),(r+.007f)*Cos(a)+z);
            }
            f.Galbe(18,4,(a,j)=>Bride(a,.5f*j-1),k==0?0x995533:0x583024,Peausserie);
            for(int j=-1;j<=1;j+=2){
                f.Galbe(18,1,(a,i)=>Bride(a,j+.19f*(i-.5f)),Tranche,Peausserie);
                V centre=Bride(s*PI*.5f,0)+P(s*.002f,0,.009f);
                f.Box(centre+V.forward*(.023f*j),P(.011f,.04f,.007f),Laiton,Or);
                f.Box(centre+V.up*(.017f*j),P(.011f,.007f,.046f),Fil,Or);
            }
            f.Box(Bride(s*PI*.5f,0)+P(.008f*s,0,.014f),P(.008f,.006f,.029f),Fil,Or);
        }
        V Lacet(int j,int cote){
            float t=j*.25f;
            return P(cote*.021f,-.184f-.031f*j,-.106f+.034f*t*t);
        }
        for(int j=0;j<4;j++)for(int k=-1;k<=1;k+=2){
            f.Bar(Lacet(j,k),Lacet(j+1,-k),.0044f,Tranche,Peausserie);
            f.Ball(Lacet(j,k),V.one*.004f,Laiton,Or,6);
        }
    }

    static void Botte(Forme f,int s){
        // Profil commun au cuir, au débord de la semelle et au dessous du pied.
        // Trois millimètres de remontée au bout, deux appuis à 98 mm sous la cheville.
        V Pied(float a,float y,float rayon,float devant,float arriere,float voute=0){
            float z=Cos(a),x=Sin(a);
            float bombement=1+.19f*z+.125f*Abs(z)-.056f*Cos(4*a);
            float bord=SmoothStep(0,1,(z-.72f)/.28f);
            return P(rayon*x*bombement+s*.008f*Max(z,0),
                y+voute*SmoothStep(0,1,-z*2)+.003f*bord,
                (devant-arriere)*.5f+z*(devant+arriere)*.5f);
        }
        var coupes=new (float y,float r,float avant,float talon)[]{
            (-.062f,.075f,.221f,.103f),(-.048f,.077f,.221f,.106f),
            (-.028f,.076f,.215f,.102f),(-.012f,.074f,.195f,.097f),
            (.002f,.069f,.16f,.092f),(.013f,.066f,.117f,.087f),
            (.026f,.064f,.094f,.079f),(.042f,.061f,.078f,.07f),
            (.057f,.057f,.065f,.063f),(.064f,.04f,.038f,.047f)
        };
        V Dessus(float a,int j){
            var q=coupes[j];
            return Pied(a,q.y,q.r,q.avant,q.talon);
        }
        f.Galbe(24,coupes.Length-1,Dessus,0x75432e,Peausserie);
        f.Galbe(24,4,(a,j)=>{
            float y=j==0?-.098f:j==1?-.091f:j==2?-.068f:j==3?-.061f:-.048f;
            float r=j==0?.96f:j==1?1.01f:j==4?.93f:1;
            return Pied(a,y,.08f*r,.229f*r,.109f*r,j<2?.015f:0);
        },0x39232a,Peausserie);
        f.Galbe(24,2,(a,j)=>Pied(a,-.065f+j*.004f,.081f,.231f,.11f),Tranche,Peausserie);
        f.Bloc(P(0,-.085f,-.054f),P(.12f,.026f,.099f),.012f,0x3e2624,Peausserie);
        for(int i=0;i<24;i++){
            V Semelle(int k)=>Pied(k*PI/12,-.098f,.08f*.96f,.229f*.96f,.109f*.96f,.015f);
            f.Tri(P(0,-.098f,.064f),Semelle(i+1),Semelle(i),0x38212a,Peausserie,V.down);
        }
        // La bride épouse le cou-de-pied, de la trépointe à la languette.
        V Laniere(int j,int signe){
            float a=Lerp(1.54f,.12f,j/7f);
            return Dessus(a*signe,j)+P(signe*.003f,.004f,.004f);
        }
        for(int cote=-1;cote<=1;cote+=2){
            for(int k=0;k<7;k++)f.Bar(Laniere(k,cote),Laniere(k+1,cote),.022f,Basane,Peausserie,.011f);
            f.Ball(Laniere(2,cote),V.one*.0085f,Laiton,Or,7);
        }
        f.Bar(Laniere(7,-1),Laniere(7,1),.02f,Basane,Peausserie,.012f);
    }
    static void Epauliere(Forme f){
        // Le dôme martelé est plus haut vers le cou. Une nervure en laiton clair
        // prend la lumière depuis le col jusqu'à la lame mobile.
        V Coque(float a,float t){
            float b=.012f+t*1.55f,r=Sin(b),x=r*Cos(a),z=r*Sin(a);
            return P(.018f+.125f*x,.011f+.115f*Cos(b)-.036f*x-.006f*r*Cos(4*a),.121f*z);
        }
        V Lame(float a,float t){
            V p=Coque(a,1);
            float k=.964f+.107f*t;
            return P(.018f+k*(p.x-.018f),p.y+.012f-t*(.05f+.02f*Cos(a)),k*p.z);
        }
        const int n=32;
        f.Galbe(n,12,(a,j)=>Coque(a,j/12f),0xc68a43,Or);
        f.Galbe(n,5,(a,j)=>Lame(a,j*.2f),0x985e2d,Or);
        f.Ball(P(.012f,-.011f,0),P(.115f,.073f,.113f),Basane,Peausserie,14,R(0,0,-21));
        for(int k=0;k<n;k++){
            float a=k*2*PI/n,b=(k+1)*2*PI/n;
            V p=Lame(a,1),q=Lame(b,1);
            f.Rod(Coque(a,1),Coque(b,1),.005f,.005f,0x865126,Or,6,false);
            f.Rod(Lame(a,.82f),Lame(b,.82f),.0024f,.0024f,0xf3c472,Or,5,false);
            f.Rod(p,q,.007f,.007f,k%7==1?Grelot:Laiton,Or,7,false);
            f.Face(p,q,q*.81f,p*.81f,Basane,Peausserie);
            if(k%4==0)f.Ball(Lame(a,.54f),V.one*.0074f,Grelot,Or,7);
        }
        // Renfort forgé. Les lèvres et la bande centrale suivent le même arc.
        V Pont(float t,float bord){
            float a=PI*t;
            return P(.018f+.13f*Cos(a),.016f+.118f*Sin(a)-.036f*Cos(a),bord*.016f);
        }
        for(int j=0;j<18;j++){
            float a=j/18f,b=(j+1)/18f;
            f.Face(Pont(a,1),Pont(b,1),Pont(b,-1),Pont(a,-1),
                j==4||j==12?0xf3cb81:0xd4974a,Or,P(Cos(a*PI),Sin(a*PI),0));
            for(int k=-1;k<=1;k+=2){
                V p=Pont(a,k),q=Pont(b,k);
                f.Rod(p,q,.0036f,.0036f,0xffda87,Or,6,false);
                f.Face(p,q,q*.874f,p*.874f,0x89562d,Or,V.forward*k);
            }
        }
        for(int s=-1;s<=1;s+=2){
            V d=V.forward*s,p=P(-.023f,.024f,.111f*s);
            f.Rod(p-d*.014f,p+d*.016f,.04f,.038f,Laiton,Or,14);
            f.Rod(p+d*.015f,p+d*.02f,.028f,.026f,0x844422,Or,12);
            f.Ball(p+d*.022f,V.one*.014f,Grelot,Or,10);
            for(int j=0;j<3;j++){
                float a=s*(.65f+j*.064f);
                V u=Coque(a,.44f+.074f*j),v=Coque(a+.09f*s,.56f+.071f*j);
                f.Rod(u,v,.0019f,.0006f,0xf5c780,Or,4,false);
            }
        }
    }
 }
}
