using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
#if PORT_ESSAI
    internal int poches,corollesQuai,fissuresFleuries;
    internal float hauteurPassage;
#endif
    // Quatre sections et une pointe unique par feuille. Le plantain s'étale,
    // les graminées se courbent plus haut et finissent par un fil très mince.
    static void FeuilleDuJoint(Forme f,V p,float a,float l,float h,bool brin,int c){
        V d=P(Cos(a),0,Sin(a)),tr=P(-d.z,0,d.x);
        float largeur=brin?Min(.0048f,l*.099f):Min(.019f,l*.236f);
        float chute=brin?.83f+.136f*Cos(4*a):.46f+.29f*Sin(a*3);
        V bout=p+d*l+V.up*(h*chute)+tr*(l*.093f*Sin(a));
        V gauche=p,droite=p;
        for(int i=1;i<=5;i++){
            float t=i/6f;
            float x=brin?t*t:t*(.57f+.43f*t);
            float y=Sin(t*PI)*(.934f-.46f*chute)+t*chute;
            V m=p+d*(l*x)+tr*(l*.093f*Sin(a)*t*t)+V.up*(h*y);
            float w=largeur*(i==1?.21f:i==2?.54f:i==3?.836f:i==4?1:.774f)*(brin?1.26f-t:1);
            V aile=tr*w+V.up*(Min(.0019f,w*.25f)*Cos(a+2*t));
            V n=(V.up+d*(t*1.36f-.85f)+tr*(.22f*Sin(a))).normalized;
            int ton=T(c,.46f+t*.643f);
            if(i==1)f.Tri(p,m+aile,m-aile,ton,39,n);
            else f.Face(droite,m+aile,m-aile,gauche,ton,39,n);
            gauche=m-aile;droite=m+aile;
        }
        f.Tri(droite,bout,gauche,T(c,1.03f),39,(V.up+d*.62f).normalized);
    }
    // Les trois folioles se plient légèrement le long de la nervure centrale.
    static void Trefle(Forme f,V p,float phase,float taille){
        for(int i=0;i<4;i++){
            float a=phase+2.4f*i;
            float l=taille*(.019f+.005f*Sin(a*2.718f));
            V d=P(Cos(a),0,Sin(a));
            V t=p+(d*(.016f+.011f*i)+V.up*(.013f+.009f*Cos(4*a)+.0041f*i))*taille;
            f.Rod(p,t,.0018f,.0011f,0x354e22,39,3,false);
            for(int k=0;k<3;k++){
                float b=a+k*2.0943951f;
                V e=P(Cos(b),.38f+.231f*Cos(a+b),Sin(b));
                V bord=P(-e.z,0,e.x);
                V cran=t+e*l;
                int ton=i%3==0?0x6a892e:k==0?0x84a538:0x497329;
                for(int s=-1;s<=1;s+=2){
                    V large=bord*(s*l);
                    V baseL=t+e*(.546f*l)+large*.458f+V.up*(.114f*l);
                    V pointe=cran+large*.236f+e*(.103f*l);
                    V cote=V.Lerp(pointe,baseL,.42f)+large*.088f;
                    V n=(V.up-e*.334f+bord*(s*.321f)).normalized;
                    int c=T(ton,s>0?1.07f:.84f);
                    f.Face(t,baseL,cote,cran,c,39,n);
                    f.Tri(cran,cote,pointe,T(c,1.148f),39,n);
                }
            }
        }
    }

    void FloraisonDuJoint(Forme f,V pied,float phase,float s,int nombre){
        for(int i=0;i<nombre;i++){
            float a=phase+2.4f*i;
            V d=P(Cos(a),0,Sin(a));
            V coeur=pied+(V.up*(.123f+.038f*Cos(a*2.31f))+d*(.036f+i*.015f))*s;
            V coude=V.Lerp(pied,coeur,.48f)-d*(.015f*s);
            f.Rod(pied,coude,.0025f,.0021f,0x56712a,Feuille,4,false);
            f.Rod(coude,coeur,.0021f,.0019f,0x86a338,Feuille,4,false);
            FeuilleDuJoint(f,coude,a+1.82f,.034f*s,.024f*s,false,0x79a42c);
            bool jaune=i%3==1;
            Fleurette(f,coeur,V.up+d*.52f+P(.23f,0,-.65f),(.031f+.006f*Sin(a))*s,a,
                jaune?0xffcf19:0xfffae3,jaune?6:9);
#if PORT_ESSAI
            corollesQuai++;
#endif
        }
    }

    // Deux demi-feuilles de tons distincts se rejoignent le long d'une nervure.
    static void Plantain(Forme f,V p,float a,float longueur,float h,float largeur,int vert){
        V d=P(Cos(a),0,Sin(a)),tr=P(-d.z,0,d.x);
        V baseTige=p-V.up*.025f;
        V pied=p+V.up*.015f;
        V centre=pied+d*(.57f*longueur)+V.up*h;
        V coude=pied+d*(.25f*longueur)+V.up*(h*.69f);
        V pointe=pied+d*longueur+V.up*(h*(.58f+.44f*Sin(a*3)));
        for(int s=-1;s<=1;s+=2){
            V cote=centre+tr*(s*largeur)-V.up*(largeur*.47f);
            V n=(V.up+tr*(.49f*s)-d*.35f).normalized;
            int ton=T(vert,s<0?.75f:1.05f);
            V bas=coude+tr*(s*largeur*.49f)-V.up*(largeur*.31f);
            V haut=V.Lerp(centre,pointe,.53f)+tr*(s*largeur*.61f)-V.up*(largeur*.23f);
            f.Tri(baseTige,bas,coude,T(ton,.52f),Feuille,n);
            f.Face(coude,bas,cote,centre,T(ton,.84f),Feuille,n);
            f.Face(centre,cote,haut,pointe,T(ton,1.09f),Feuille,(n+d*.52f).normalized);
        }
    }
    // Petites corolles au cœur en relief, aussi employées sur les balcons du fond.
    static void Fleurette(Forme f,V coeur,V normal,float rayon,float a,int ton,int nb){
        normal.Normalize();
        V u=V.Cross(normal,V.right).normalized,v=V.Cross(normal,u);
        for(int k=0;k<nb;k++){
            float angle=a+k*2*PI/nb;
            V d=u*Cos(angle)+v*Sin(angle);
            V largeur=V.Cross(d,normal)*rayon*(1.58f/nb);
            float ecart=.97f+.119f*Sin(angle*4+a);
            V bout=coeur+(d*ecart+normal*(.241f+.147f*Cos(3*angle)))*rayon;
            V milieu=coeur+(.63f*d+.09f*normal)*rayon;
            V cote=milieu+normal*(.093f*rayon);
            V n=(normal-d*.32f).normalized;
            f.Face(coeur,cote-largeur,bout-largeur*.52f,bout,ton,Feuille,n);
            f.Face(coeur,bout,bout+largeur*.52f,cote+largeur,T(ton,.893f),Feuille,n);
        }
        f.Ball(coeur+normal*(rayon*.082f),V.one*(rayon*.257f),0xf59b17,Feuille,5);
        f.Ball(coeur+normal*(rayon*.215f),V.one*(rayon*.166f),0xffdd47,Feuille,5);
    }
    void FleurettesDeRive(Forme f,V p,float taille,float graine,int nb){
        for(int i=0;i<nb;i++){
            float a=graine+2.39996f*i;
            V d=P(Cos(a),0,Sin(a));
            float l=(.071f+.029f*Sin(a*3.77f))*taille;
            V pied=p+d*.011f;
            V coeur=p+(d*(.023f+.018f*i)+V.up*(.124f+.053f*Cos(a*2.8f)))*taille;
            V coude=V.Lerp(pied,coeur,.57f)-d*(.015f*taille);
            f.Rod(pied-V.up*.024f,coude,.0033f,.0031f,0x59762d,Feuille,4,false);
            f.Rod(coude,coeur,.0031f,.0024f,0x87a035,Feuille,4,false);
            Plantain(f,p,a,l*1.34f,l*.7f,l*.266f,0xa7b638);
            Plantain(f,p,a+1.54f,l,l*.89f,l*.31f,0x6b902f);
            V n=V.up+d*.58f+P(.31f,0,-.32f);
            Fleurette(f,coeur,n,(.034f+.01f*Sin(a*3))*taille,a,
                Sin(graine*7+i*4)>.54f?0xffcb21:0xfff8e4,8);
#if PORT_ESSAI
            corollesQuai++;
#endif
        }
    }
 }
}
