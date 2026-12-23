using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    // Les façades donnent sur le quai. Le sol dépasse de trois mètres devant elles.
    void Logis(Forme f,float h,int k){
        bool mer=k==1;
        const int noyer=0x643229, creux=0x442637, verre=0xffae45;
        int chaux=mer?0x56b3b1:0xffdb9c, tuiles=mer?0xd55028:0xdb6527;
        float plancher=.5f*h, pic=h+1.72f;
        void Piece(float x,float y,float z,float w,float a,float d,int couleur,int mat=Bois){
            f.Box(P(x,y,z),P(w,a,d),couleur,mat);
        }
        // La galerie et le pignon débordent sur deux rangées de corbeaux.
        Piece(0,plancher*.5f,.13f,3.49f,plancher,.34f,0xe2b581,Pierre);
        Piece(0,.75f*h,.28f,3.50f,plancher,.60f,chaux,Pierre);
        f.Tri(P(-1.75f,h,.58f),P(1.75f,h,.58f),P(0,pic,.58f),T(chaux,.94f),Pierre);
        Piece(0,plancher-.14f,.34f,3.54f,.23f,.16f,creux);
        Piece(0,plancher,.53f,3.61f,.19f,.51f,noyer);
        Piece(0,plancher+.09f,.59f,3.63f,.045f,.46f,Chene);
        Piece(0,h-.02f,.62f,3.59f,.19f,.19f,noyer);
        Piece(0,h-.12f,.59f,3.45f,.09f,.038f,T(chaux,.59f),Pierre);
        for(int s=-1;s<=1;s+=2){
            Piece(s*1.66f,.5f*plancher,.35f,.18f,plancher,.17f,noyer);
            f.Bloc(P(s*1.66f,.18f,.37f),P(.30f,.36f,.32f),.044f,0xb58968);
            Piece(s*1.65f,.75f*h,.61f,.16f,plancher,.17f,noyer);
            f.Bar(P(s*1.18f,h-.08f,.64f),P(s*1.65f,h-.62f,.64f),.106f,Acajou);
            f.Bar(P(s*.41f,h,.637f),P(s*1.03f,h+.68f,.637f),.128f,noyer);
            f.Bar(P(s*1.49f,plancher-.52f,.31f),P(s*1.49f,plancher-.07f,.85f),.136f,Acajou);
            Piece(s*1.49f,plancher-.11f,.57f,.18f,.16f,.68f,noyer);
            // Rives en saillie et rangs de tuiles à recouvrement.
            f.Bar(P(0,pic,.90f),P(s*1.94f,h-.18f,.90f),.21f,noyer);
            f.Bar(P(0,pic+.05f,1.01f),P(s*1.97f,h-.16f,1.01f),.085f,Chene);
            for(int i=0;i<3;i++){
                float x=.59f+i*.49f;
                Piece(s*x,pic-.98f*x-.164f,.707f,.109f,.15f,.36f,Acajou);
            }
        }
        Couverture(f,P(0,pic+.115f,.47f),true,1.95f,.98f,1.31f,10,4,tuiles,7+k);
        Piece(0,.75f*h,.63f,.13f,plancher,.18f,noyer);
        Piece(0,h+.8f,.616f,.111f,1.52f,.12f,noyer);

        // Lucarne ronde de la maison ocre et baie cintrée du côté de la mer.
        void Oeil(float x,float y,float z,float r,int teinte,int mat){
            f.Rod(P(x,y,z-.068f),P(x,y,z),r,r,teinte,mat,14);
        }
        Oeil(0,h+.71f,.768f,.454f,noyer,Bois);
        Oeil(0,h+.71f,.789f,.338f,verre,Lumiere);
        if(mer){
            Piece(0,h+.51f,.713f,.90f,.46f,.117f,noyer);
            Piece(0,h+.51f,.764f,.668f,.48f,.056f,verre,Lumiere);
            Piece(0,h+.24f,.74f,1.07f,.105f,.28f,Chene);
        }
        Piece(0,h+.685f,.813f,.069f,.85f,.07f,Acajou);
        Piece(0,h+.674f,.818f,.824f,.065f,.074f,Acajou);

        float etage=.75f*h;
        for(int s=-1;s<=1;s+=2){
            float x=.81f*s;
            Piece(x,etage,.609f,.84f,1.12f,.102f,noyer);
            Piece(x,etage,.662f,.655f,.93f,.035f,creux);
            for(int i=-1;i<=1;i+=2){
                Piece(x+.167f*i,etage+.18f,.685f,.257f,.474f,.026f,verre,Lumiere);
                Piece(x+.548f*i,etage,.684f,.231f,.958f,.119f,mer?Acajou:Bleu);
                for(int r=-1;r<=1;r+=2)
                    Piece(x+.548f*i,etage+.319f*r,.753f,.24f,.066f,.048f,noyer);
            }
            Piece(x,etage,.706f,.046f,.96f,.048f,Chene);
            Piece(x,etage+.151f,.712f,.67f,.055f,.044f,Chene);
            Piece(x,etage+.539f,.664f,.952f,.106f,.238f,Acajou);
        }

        float balcon=plancher+.16f;
        float largeur=mer?2.92f:1.39f,centre=mer?0:-.81f;
        Piece(centre,balcon,.889f,largeur,.127f,.69f,Acajou);
        Piece(centre,balcon+.358f,1.167f,largeur,.079f,.115f,Chene);
        int trav=mer?8:4;
        for(int i=0;i<=trav;i++){
            float x=centre+(largeur-.12f)*(i/(float)trav-.5f);
            Piece(x,balcon+.227f,1.161f,.067f,.347f,.075f,noyer);
            if(i==0||i==trav){
                Piece(x,balcon+.365f,.873f,.098f,.086f,.653f,noyer);
                f.Bar(P(x,balcon-.46f,.394f),P(x,balcon-.054f,1.167f),.111f,noyer);
            }
        }
        // Une planche, la lèvre du bac et deux ferrures le tiennent à la rambarde.
        void Jardiniere(float x,float y,float z,int n,float graine){
            float w=.143f*n+.093f;
            Piece(x,y-.088f,z,w,.176f,.235f,Acajou);
            Piece(x,y-.021f,z+.108f,w+.02f,.047f,.05f,Chene);
            Piece(x,y,z,w-.047f,.009f,.198f,0x573825);
            for(int s=-1;s<=1;s+=2){
                Piece(x+s*w*.355f,y-.083f,z+.123f,.042f,.189f,.023f,0x4c3734,Or);
                Piece(x+s*w*.355f,y-.175f,z-.019f,.042f,.024f,.305f,0x4c3734,Or);
            }
            for(int i=0;i<n;i++){
                float a=i*2.38f+graine;
                V terre=P(x+.143f*(i-.5f*(n-1)),y,z+.046f);
                V tige=terre+P(.027f*Cos(a),.089f+.039f*Sin(a),.055f);
                f.Rod(terre,tige,.012f,.009f,0x526524,Feuille,4,false);
                for(int j=0;j<6;j++){
                    float b=a+2.37f*j;
                    V tip=tige+P(.112f*Cos(b),.077f*Sin(b*3),.122f*Sin(b));
                    Brin(f,tige,tip,.052f,j%2==0?0x94ac2a:0x49702c);
                }
                for(int j=0;j<3;j++){
                    float b=a+j*2.11f;
                    V face=P(.27f*Cos(b),.51f+.32f*Sin(b),1);
                    V centreFleur=tige+P(.072f*Cos(b),.037f+.064f*Sin(b),.093f+.042f*Sin(b+.82f));
                    f.Rod(tige,centreFleur,.007f,.004f,0x869437,Feuille,3,false);
                    int ton=(i+j)%5==1?0xfff8e1:i%3==1?0xef688c:mer?0xa779e7:0xf68934;
                    Fleurette(f,centreFleur,face,.06f+.011f*Cos(2*b),b,ton,6);
                }
                if(y>2&&i%3==1){
                    V bord=terre+P(0,.018f,.104f);
                    f.Rod(terre,bord,.006f,.004f,0x668832,Feuille,4,false);
                    Liane(f,bord,a,3+i%4,.859f);
                }
            }
        }
        for(int s=-1;s<=1;s+=2)Jardiniere(s*.81f,balcon+.295f,mer||s<0?1.272f:.816f,7,s);
        if(mer)Jardiniere(0,h+.381f,.879f,5,3.176f);
        // Échoppe sous la galerie. La porte change de côté d'une maison à l'autre.
        int sens=mer?1:-1;
        float porte=-sens*.95f,vitrine=.525f*sens;
        Oeil(porte,.871f,.397f,.533f,creux,Bois);
        Oeil(porte,.871f,.419f,.401f,verre,Lumiere);
        Piece(porte,.44f,.369f,1.07f,.88f,.115f,creux);
        for(int i=-2;i<=2;i++)
            Piece(porte+i*.16f,.479f,.437f,.151f,.946f,.062f,i%2==0?noyer:Acajou);
        Piece(porte,.921f,.477f,.85f,.082f,.067f,Chene);
        Piece(porte,1.096f,.428f,.06f,.35f,.063f,noyer);
        f.Bloc(P(porte,.064f,.586f),P(1.13f,.133f,.49f),.037f,0xbc9576);
        Piece(vitrine,.755f,.344f,1.67f,.96f,.137f,creux);
        Piece(vitrine,.338f,.489f,1.72f,.145f,.458f,Chene);
        for(int j=-2;j<=2;j++)
            Piece(vitrine+j*.299f,.827f,.419f,.245f,.562f,.036f,j%2==0?0xdb772b:0xee9b4c,Lumiere);
        Jardiniere(vitrine,.521f,.654f,10,.68f+sens);
        for(int j=-4;j<=4;j++){
            int tissu=j%2==0?(mer?Rouge:0xda881e):Blanc;
            float x=vitrine+.218f*j,y=plancher-.287f;
            f.Box(P(x,y,.82f),P(.218f,.058f,1.111f),tissu,Toile,R(16));
            Piece(x,y-.208f,1.349f,.216f,.129f,.052f,tissu,Toile);
        }
        Lanterne(f,P(-.227f*sens,.752f,.634f),.812f);
        Piece(-.227f*sens,1.229f,.484f,.097f,.093f,.48f,noyer);
        if(mer){
            Piece(1.482f,h-.184f,1.236f,.104f,.124f,1.432f,noyer);
            f.Bar(P(1.48f,h-.735f,.682f),P(1.48f,h-.167f,1.492f),.084f,Acajou);
            Piece(1.482f,h-.745f,1.813f,.639f,1.015f,.042f,Rouge,Toile);
            f.Tri(P(1.162f,h-1.252f,1.813f),P(1.482f,h-1.48f,1.813f),P(1.802f,h-1.252f,1.813f),Rouge,Toile);
            Piece(1.482f,h-.247f,1.816f,.813f,.054f,.09f,Miel,Or);
            Embleme(f,P(1.482f,h-.773f,1.846f),.58f,Blanc);
        }
    }
 }
}
