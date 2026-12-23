using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    const int TailleHaute=35,Ecaille=36,Falaise=37,Recif=38;
    // Blocs de la laisse de mer. L'emprise centrale suit le profil de ressac,
    // le chapeau s'aplatit et déborde sur plusieurs faces brisées.
    static void Enrochement(Forme f,V p,float h,float profondeur,int ton){
        const int n=9;
        V Point(int j,int etage){
            j%=n;
            float a=j*(2*PI/n)+.113f*Sin(p.z*36);
            float variation=Sin(5.34f*j+19.8f*p.z);
            float r=1+.141f*variation;
            float y=etage==0?-1.27f:etage==1?.171f+variation*.231f:.87f+.113f*Cos(j*6.7f+p.z*7);
            r*=etage==0?1.14f:etage==1?1:.724f+.069f*variation;
            return p+P(.49f*Sin(a)*r,h*y,profondeur*Cos(a)*r);
        }
        for(int j=0;j<n;j++){
            V a=Point(j,0),b=Point(j+1,0),c=Point(j+1,1),d=Point(j,1);
            V e=Point(j,2),g=Point(j+1,2);
            f.Face(a,b,c,d,T(ton,.736f),Recif);
            f.Tri(d,c,g,ton,Recif);
            f.Tri(g,e,d,T(ton,1.073f),Recif);
            f.Tri(p+V.up*h,e,g,T(ton,1.28f),Recif);
        }
    }
#if PORT_ESSAI
    internal int tours,assises,courtines,maisonsHautes;
#endif
    // Les assises de la tour dégagent l'embrasure, le glacis et le seuil.
    static void Lancette(Forme f,float r,float y,float a,int pierre){
        float th=a*Deg2Rad;
        V ax=P(Sin(th),0,Cos(th)),tr=P(Cos(th),0,-Sin(th)),haut=V.up;
        V p=ax*(r+.012f)+haut*y;
        V q=p+haut*.267f;
        f.Box(p,P(.194f,.542f,.044f),0x2a2333,0,R(0,a));
        f.Tri(q-tr*.097f,q+tr*.097f,q+haut*.15f,0x312434,0,ax);
        for(int s=-1;s<=1;s+=2){
            f.Bar(q+tr*(.116f*s),q+haut*.165f,.054f,pierre,TailleHaute);
            f.Box(p+tr*(.115f*s),P(.045f,.558f,.081f),pierre,TailleHaute,R(0,a));
        }
        f.Box(p-haut*.288f,P(.328f,.069f,.141f),0xddad7e,TailleHaute,R(0,a));
        f.Box(p-haut*.205f+ax*.023f,P(.118f,.094f,.012f),0x965025,0,R(0,a));
    }

    void TourDuPort(Forme f,int k,float h,float r,float fleche,int teinte){
        int chaux=k%3==0?0xffe4c4:k%2==0?0xf8d7b4:0xf2ca9e;
        f.Band(P(0,h*.5f,0),r,h,chaux,TailleHaute,20);
        f.Band(P(0,h-.248f,0),r+.092f,.36f,0xdfb08b,TailleHaute,20);
        f.Band(P(0,h-.43f,0),r+.141f,.088f,0x995131,TailleHaute,20);
        f.Band(P(0,h-.067f,0),r+.19f,.135f,0xf4d1a2,TailleHaute,20);
        f.Band(P(0,h-1.744f,0),r+.062f,.092f,0xdcb68b,TailleHaute,20);
        for(int j=0;j<20;j++){
            float a=PI*j*.1f;
            V cote=P(Sin(a),0,Cos(a));
            f.Box(cote*(r+.053f)+V.up*(h-.506f),P(.119f,.279f,.136f),chaux,TailleHaute,R(0,18*j));
            if(j%2==1)f.Box(cote*(r+.095f)+V.up*(h-.245f),P(.118f,.203f,.026f),0x613d39,0,R(0,18*j));
        }
        for(int j=0;j<8;j++){
            float a=j*45f;
            Lancette(f,r,h-1.113f,a,0xeec79e);
            if(j%2==0)Lancette(f,r,h-2.55f,a+22.5f,0xcba686);
        }
        // Les petites jupes des rangs recouvrent le haut du rang inférieur.
        float large=r+.247f;
        int rangs=RoundToInt(fleche/.209f);
        float Rayon(float u)=>.033f+large*(1-u)*(.964f+.054f*Exp(-u*15f));
        for(int j=0;j<rangs;j++){
            float u=j/(float)rangs,v=(j+1)/(float)rangs;
            float rr=Rayon(u);
            float bas=h+fleche*u;
            int argile=T(teinte,.97f+.06f*Sin(j*3.58f+k));
            f.Band(P(0,bas-.012f,0),rr,.028f,T(argile,.744f),Ecaille,20);
            f.Rod(P(0,bas,0),P(0,h+fleche*v+.021f,0),rr,Max(.027f,Rayon(v)-.033f),argile,Ecaille,20,false);
#if PORT_ESSAI
            assises++;
#endif
        }
        V sommet=P(0,h+fleche,0);
        f.Band(sommet+V.up*.349f,.026f,.78f,0x572824,Bois,7);
        f.Ball(sommet+V.up*.721f,V.one*.061f,Miel,Or,7);
        f.Ball(sommet+V.up*.036f,V.one*.087f,Miel,Or,7);
        V Debut(float t)=>sommet+P(1.23f*t,.652f-.176f*t+.056f*Sin(t*6+k),.14f*Sin(6*t+k)*t);
        V Fin(float t)=>Debut(t)-V.up*(.386f*(1-t)+.031f);
        for(int j=0;j<6;j++){
            float t=j/6f,v=(j+1)/6f;
            f.Face(Debut(t),Debut(v),Fin(v),Fin(t),T(0xda3038,1+.108f*Cos(8*t+k)),Toile,V.back);
        }
#if PORT_ESSAI
        tours++;
#endif
    }

    // Des courtines joignent les tours à leur vraie position, y compris en vue oblique.
    void Citadelle(Forme f){
        V[] toits={
            P(-15.82f,9.66f,29.04f),P(-13.62f,11.03f,27.07f),P(-11.94f,9.95f,29.147f),
            P(-11.93f,12.91f,31.91f),P(-7.81f,11.48f,27.73f),P(-5.72f,11.64f,30.12f),
            P(-3.78f,9.33f,28.42f)};
        float[] r={.714f,.914f,.802f,1.085f,.949f,.827f,.79f};
        float[] hauteur={2.39f,2.43f,1.96f,3.073f,2.94f,2.48f,2.17f};
        for(int i=0;i<toits.Length;i++){
            V p=toits[i];
            f.Repere(P(p.x,0,p.z),180);
            TourDuPort(f,i,p.y,r[i],hauteur[i],
                i==0||i==3||i==5?0x315677:i==2?0xab4629:0xb13839);
            f.Repere(V.zero);
            if(i==0)continue;
            V a=toits[i-1],b=toits[i];
            float h=Min(a.y,b.y)-1.75f;
            a.y=b.y=h;
            V d=b-a;float l=d.magnitude;
            var sens=R(0,Atan2(-d.z,d.x)*Rad2Deg);
            V milieu=(a+b)*.5f;
            f.Box(milieu-V.up*(h*.5f),P(l,h,.618f),0xe7bd9a,TailleHaute,sens);
            f.Box(milieu-V.up*.179f,P(l,.117f,.775f),0xc07946,TailleHaute,sens);
            int merlons=CeilToInt(l/.47f);
            for(int j=0;j<merlons;j++){
                var q=a+d*((j+.5f)/merlons)+V.up*.134f;
                if(V.Distance(a,q)<r[i-1]||V.Distance(b,q)<r[i])continue;
                f.Box(q,P(.263f,.289f,.616f),0xfbe0bf,TailleHaute,sens);
            }
#if PORT_ESSAI
            courtines++;
#endif
        }
        f.Repere(V.zero);
    }

    // Maisons des vignerons, ajustées au socle réel de chaque ressaut.
    void Surplomb(Forme f,V p,float s,int k){
        V sol=p-V.up*.18f;
        V rive=sol+V.up*(1.091f*s),sommet=rive+V.up*(.637f*s);
        f.Box(sol+V.up*(.521f*s),P(1.099f,1.135f,1.27f)*s,0xffdfb6,TailleHaute);
        for(int cote=-1;cote<=1;cote+=2){
            V z=V.forward*(s*.637f*cote);
            f.Tri(rive+V.right*(.55f*s)+z,rive-V.right*(.55f*s)+z,sommet+z,
                0xe6c2a8,TailleHaute,V.forward*cote);
            f.Box(rive+P(cote*.309f,.295f,0)*s,P(.98f,.119f,1.57f)*s,k%2==0?0xda4724:0xbd5933,34,R(0,0,-cote*46));
            f.Box(sol+P(cote*.239f,.575f,-.642f)*s,P(.179f,.318f,.052f)*s,0x37232c,Bois);
        }
        f.Box(sol+P(.308f,1.463f,.188f)*s,P(.142f,.562f,.168f)*s,0xe2bc93,TailleHaute);
#if PORT_ESSAI
        maisonsHautes++;
#endif
    }
 }
}
