using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    void Etendard(Forme f,V p,float w){
        f.Rod(p+V.forward*.157f,p-V.forward*.055f,.052f,.048f,0x6b4131,Or,8);
        f.Ball(p-V.forward*.049f,V.one*.035f,Miel,Or,9);
        f.Bar(p+P(-.59f*w,0,0),p+P(.59f*w,0,0),.07f,Acajou);
        for(int j=-1;j<=1;j+=2){
            V noeud=p+V.right*(j*.351f*w);
            f.Rod(noeud+P(-.025f,0,0),noeud+P(.025f,0,0),.053f,.053f,Miel,Toile,10);
            f.Ball(p+P(j*.62f*w,0,0),V.one*.066f,Miel,Or);
            f.Box(p+P(j*.48f*w,-w*.746f,0),P(.04f*w,w*1.48f,.045f),Miel,Toile);
            f.Bar(p+P(j*.49f*w,-w*1.45f,0),p+P(0,-w*1.78f,0),.056f,Miel,Toile);
        }
        f.Box(p+P(0,-w*.746f,0),P(.952f*w,1.45f*w,.026f),Rouge,Toile);
        f.Tri(p+P(.46f*w,-w*1.44f,0),p+P(-.46f*w,-w*1.44f,0),p+P(0,-w*1.76f,0),Rouge,Toile,V.back);
        Embleme(f,p+P(0,-w*.82f,-.022f),w*.74f,Blanc,false);
    }
    void Arcades(Forme f,int n){
        float z=n*Travee+2.04f;
        f.Repere(P(-6.65f,0,z),90);
        Porche(f);
        // Conserver la répartition des fleurs et des accessoires du quai.
        for(int j=0;j<25;j++)rng.NextDouble();
        f.Repere(P(-6.65f,0,n*Travee),90);
        for(int q=-1;q<=1;q+=2){
            f.Box(P(q*1.01f,3.42f,.934f),P(1.25f,.29f,.338f),Chene,Bois);
            for(int j=0;j<34;j++){
                V p=P(q*1.01f+A(-.61f,.61f),3.52f+A(-.05f,.26f),A(.79f,1.1f));
                int vert=Pick(0x256543,0x9db833,0x648b2c,0x477937);
                FeuillageDuBac(f,p,q*1.01f,vert);
                // Consommer huit tirages par fleur pour garder la suite du décor stable.
                for(int i=0;i<8;i++)rng.NextDouble();
            }
            JardiniereFormee(f,n,q);
        }
        f.Repere(V.zero);
        if(n==1)Banniere(f,z,5.04f,1.56f,24);
        if(n==3)Banniere(f,z,4.94f,1.245f,19);
        if(n==-2)Banniere(f,z,5.02f,1.41f,32);
    }
    void Chantier(){
        var marche=new Forme();
        for(int i=-3;i<=3;i++)if(i!=0&&i!=-1)Arcades(marche,i);
        Fut(P(-4.32f,-.014f,1.61f),1.075f,139);
        Fut(P(4.23f,-.014f,-1.18f),1.08f,-151);
        Fut(P(4.33f,-.014f,4.29f),.815f,107);
        for(int i=0;i<5;i++){
            float z=3.63f+i*2.4f;
            if(i==0)Fut(P(-4.32f,-.014f,z),.912f,89);
            else if(i%2==0)Tonneau(marche,P(-4.32f,0,z),1);
            else Caisse(marche,P(-4.399f,.35f,i==1?4.409f:9.64f),.7f);
            if(i>1){
                Tonneau(marche,P(4.19f,0,z),.91f);
                Caisse(marche,P(3.7f,.29f,z+.59f),.58f);
            }
        }
        for(int k=0;k<24;k++){
            float x=A(-4.75f,4.65f);float z=.4f*rng.Next(30,36);
            if(k%3==0)marche.Ball(P(x,.002f,z),P(.12f,.007f,.025f),0x879344,Feuille,6);
            for(int q=0;q<7;q++){
                V p=P(x+A(-.12f,.12f),.004f,z+A(-.02f,.02f));
                V b=p+P(A(-.044f,.044f),A(.02f,.087f),A(-.045f,.045f));
                marche.Tri(p-V.right*.009f,p+V.right*.012f,b,Pick(0x7b9a32,0xb4cb4b,0x9fa742,0x578230),Feuille,V.up);
            }
        }
        marche.Finish("Arcades de la halle",port,pigment);
        var jetee=new Forme();
        for(int k=0;k<46;k++){
            float x=.094f+k*.312f;
            jetee.Box(P(x,.009f,15.9f),P(.302f,.22f,4.96f),T(Chene,A(.78f,1.06f)),Bois);
        }
        for(int s=-1;s<2;s+=2){
            float z=15.9f+s*2.38f;
            jetee.Box(P(7,-.26f,z),P(14.1f,.25f,.21f),Acajou,Bois);
            jetee.Box(P(7,.85f,z),P(14.3f,.11f,.11f),Chene,Bois);
            for(int k=0;k<10;k++){
                V p=P(.5f+1.46f*k,0,z);
                jetee.Band(p,.104f,2.16f,Acajou,Bois,9);
                jetee.Band(p+V.up,.116f,.059f,Miel,Or,9);
                if(k%2==0){
                    jetee.Bar(p+V.down*.72f,p+P(1.43f,.12f,0),.11f,Chene);
                    jetee.Bar(p+V.down*.72f,p+P(-1.43f,.12f,0),.11f,Chene);
                }
                if(s<0&&k%3==1)Etendard(jetee,p+P(0,1,-.15f),.69f);
            }
        }
        for(int j=0;j<3;j++){
            V a=P(1.4f+j*.74f,0,17.52f);
            jetee.Box(a+V.up*.32f,P(.211f,1.14f,.15f),Chene,Bois);
            jetee.Bar(a+V.up*.1f,a+P(.1f,1.23f,1.65f),.182f,Acajou);
        }
        for(int i=0;i<12;i++)jetee.Box(P(2.2f,.2f+.087f*i,17.5f+.145f*i),P(1.62f,.102f,.16f),Chene,Bois);
        jetee.Finish("Estacade et passerelle",port,pigment);
        var grue=new Forme();grue.Repere(P(10.65f,.12f,15.36f),-14);
        for(int j=-1;j<2;j+=2){
            for(int i=-1;i<2;i+=2){
                V bas=P(i*.78f,.06f,j*.65f),haut=P(i*.39f,5.56f,j*.35f);
                grue.Bloc(bas,P(.73f,.59f,.73f),.06f,0xc0a38f);
                grue.Bar(bas,haut,.238f,Acajou);
                grue.Bar(P(i*1.43f,0,j*1.31f),V.Lerp(bas,haut,.51f),.16f,Chene);
                grue.Bar(bas,P(-.57f*i,2.43f,j*.53f),.12f,Chene);
                grue.Bar(V.Lerp(bas,haut,.43f),P(-.44f*i,4.88f,.41f*j),.112f,Chene);
                grue.Bar(P(.51f*i,4.16f,.38f*j),P(1.06f*i,4.91f,1.04f*j),.17f,Acajou);
            }
            for(int k=0;k<4;k++){
                grue.Bar(P(-.92f,.42f+1.48f*k,j*(.64f-.096f*k)),P(.91f,.42f+1.48f*k,j*(.64f-.096f*k)),.132f,Chene);
            }
            float z=.16f*j;
            grue.Bar(P(1.08f,5.59f,z),P(-5.19f,8.32f,z),.286f,Chene);
            grue.Bar(P(-.2f,4.89f,z),P(-3.33f,7.46f,z),.155f,Acajou);
            grue.Bar(P(-.69f,5.43f,z),P(-.92f,6.85f,z),.127f,Chene);
            grue.Rope(P(.59f,6.36f,z),P(-5.12f,8.51f,z),.13f,.042f,0xd3a26c);
        }
        for(int k=0;k<7;k++){
            V p=V.Lerp(P(.82f,5.63f,0),P(-5.17f,8.34f,0),k/6f);
            grue.Box(p,P(.095f,.42f,.74f),k%2==1?Miel:0x55414b,Or,R(0,0,-24));
            grue.Box(P(-.99f+.33f*k,4.94f,0),P(.307f,.19f,2),Acajou,Bois);
        }
        for(int k=0;k<12;k++)grue.Box(P(.06f,.51f+.368f*k,-.747f),P(.52f,.07f,.11f),Chene,Bois);
        grue.Rod(P(.22f,5.89f,-.95f),P(.22f,5.89f,1),.47f,.47f,Acajou,Bois);
        for(int k=0;k<8;k++){
            V p=P(.22f,5.89f,-1.04f);
            grue.Bar(p,p+P(.45f*Cos(k*PI/4),.45f*Sin(k*PI/4),0),.08f,Miel);
        }
        // Le réa est suspendu sous la flèche. Les joues enserrent le câble.
        V axe=P(-4.914f,7.968f,0);
        for(int i=-1;i<=1;i+=2){
            grue.Bar(axe+P(0,0,.137f*i),P(-4.914f,8.235f,.16f*i),.112f,Acajou);
            grue.Rod(axe+P(0,0,.041f*i),axe+P(0,0,.091f*i),.193f,.193f,Chene,Bois,16);
            grue.Rod(axe+P(0,0,.168f*i),axe+P(0,0,.224f*i),.064f,.054f,Miel,Or,10);
        }
        grue.Rod(axe-V.forward*.207f,axe+V.forward*.207f,.042f,.042f,0x55342b,Or);
        grue.Rod(axe-V.forward*.063f,axe+V.forward*.063f,.14f,.14f,0x804327,Bois,14);
        V Tour(float angle)=>axe+P(Cos(angle),Sin(angle),0)*.166f;
        for(int j=0;j<7;j++)grue.Rod(Tour(PI-.17f*j),Tour(PI-.17f*(j+1)),.029f,.029f,0x8c512d,Toile,7,false);
        grue.Rod(Tour(PI-1.19f),P(.22f,6.375f,0),.029f,.029f,0x8c512d,Toile,7);
        grue.Rod(Tour(PI),P(-5.08f,5.23f,0),.029f,.029f,0x55342b,Toile,7);
        grue.Ball(P(-5.08f,5.25f,0),V.one*.17f,Miel,Or);
        V tronc=P(-5.08f,3.82f,0);
        for(int i=-1;i<=1;i+=2){
            grue.Rope(P(-5.08f,5.21f,0),tronc+P(i*1.12f,.15f,0),.055f,.046f,0x55342b);
            grue.Rod(tronc+V.right*(i*1.0f),tronc+V.right*(i*1.18f),.27f,.27f,0x392b34,Or);
        }
        grue.Rod(tronc-V.right*1.88f,tronc+V.right*1.88f,.221f,.232f,0xb26b38,Bois,12);
        grue.Finish("Grue du port",port,pigment).localScale=P(1,.88f,1);
    }
 }
}
