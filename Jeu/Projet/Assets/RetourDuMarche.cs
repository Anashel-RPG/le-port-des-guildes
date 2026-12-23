using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    void RetourDuMarche(Forme f){
        f.Repere(V.zero);
        f.Box(P(0,-.76f,-22),P(53,1.8f,9.9f),0x776257,Pierre);
        f.Face(P(-26.5f,.143f,-27),P(-26.5f,.143f,-17.05f),P(26.5f,.143f,-17.05f),P(26.5f,.143f,-27),0xffffff,12,V.up);
        // Deux niveaux de pierre relient l'allée au terre-plein, l'eau continue sur les côtés.
        f.Box(P(-1.45f,-.58f,-16.07f),P(12.66f,1.19f,2.17f),0x635651,Pierre);
        for(int i=0;i<18;i++)for(int k=0;k<5;k++){
            float y=.032f+k*.023f;
            f.Bloc(P(-7.43f+i*.703f,y-.083f,-15.205f-k*.41f),P(.69f,.166f,.401f),
                .026f,T(0xb8a498,1+.094f*Sin(i*4.32f+k*1.45f)),Pierre);
        }
        for(int i=-26;i<=26;i++){
            if(i>-8&&i<5)continue;
            int pierre=T(0xad9280,1+.115f*Cos(i*4.2f));
            f.Bloc(P(i,-.34f,-17.056f),P(.995f,.77f,.27f),.034f,T(pierre,.79f),37);
            f.Bloc(P(i,.113f,-17.078f),P(.977f,.26f,.413f),.035f,pierre,35);
            if(i%4==0){
                f.Bloc(P(i,.467f,-17.255f),P(.526f,.74f,.526f),.031f,pierre,35);
                f.Bloc(P(i,.86f,-17.255f),P(.641f,.14f,.64f),.043f,0xdac092,35);
            }
        }
        for(int s=-1;s<=1;s+=2){
            float x=s>0?4.31f:-5.01f;
            f.Bloc(P(x,.332f,-15.88f),P(.54f,.68f,.54f),.047f,0xb79876,35);
            f.Bloc(P(x,.689f,-15.88f),P(.668f,.156f,.66f),.042f,0xf7d299,35);
            f.Band(P(x,1.416f,-15.88f),.104f,1.32f,Acajou,Bois);
            f.Band(P(x,2.076f,-15.88f),.169f,.083f,Miel,Or);
            Lanterne(f,P(x,2.116f,-15.88f),1.32f);
            Tonneau(f,P(x-s*.668f,.061f,-15.61f),1.12f);
            if(s<0)Tonneau(f,P(x-s*1.281f,.09f,-16.14f),.93f);
        }
        // Petits arbres dans des bacs, entre les devantures.
        for(int i=-2;i<=5;i++){
            if(i==0||i==3)continue;
            float x=i*4+1.82f,z=-17.83f+.108f*Sin(i);
            V baseArbre=P(x,.14f,z);
            const float r=.48f;
            f.Rod(baseArbre,baseArbre+V.up*.53f,r*.79f,r,0xaf583b,31,10);
            f.Band(baseArbre+V.up*.49f,r*1.09f,.144f,0xeaaa6a,31,10);
            f.Band(baseArbre+V.up*.569f,r*.86f,.036f,0x502e26,Pierre,10);
            V pied=baseArbre+V.up*.55f;
            float h=1.02f+.37f*Cos(3.75f*i);
            V branche=pied+P(.15f,h,0);
            f.Rod(pied,branche,.125f,.077f,0x5c3630,Bois,7);
            for(int k=0;k<8;k++){
                float a=k*2.4f+i,rayon=.591f-.038f*k;
                V bout=branche+P(rayon*Cos(a),.11f+.144f*k,rayon*Sin(a));
                f.Rod(branche-V.up*.21f,bout,.064f,.035f,0x77423a,Bois,6);
                f.Ball(bout,P(.538f,.49f,.5f),k<3?0x336452:0x669636,40,7);
                f.Ball(bout+P(.022f,.279f,.086f),P(.433f,.34f,.412f),k<4?0x87a63e:0xaabc44,40,6);
                // Rupture du contour rond de chaque couronne.
                for(int j=0;j<13;j++){
                    float phase=a+2.41f*j;
                    V normale=P(Sin(phase),.46f*Sin(j*4.51f)+.34f,Cos(phase)).normalized;
                    V ancrage=bout+.415f*normale;
                    V sommet=ancrage+.192f*normale+P(.05f,.114f*Sin(phase*2.4f),0);
                    Brin(f,ancrage,sommet,.081f,j%2==0?0x97b745:0x76a93a);
                    if(j%4==2&&i%2==0)f.Ball(ancrage+normale*.124f,V.one*.064f,0xf2973e,Feuille,5);
                }
            }
        }
    }
 }
}
