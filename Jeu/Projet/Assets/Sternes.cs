using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    // Trois ellipses disjointes. Le grand axe du premier vol longe le marché,
    // le deuxième survole la mer, le dernier passe au-dessus des mâts.
    internal readonly struct Vol {
        public readonly V centre,rayons;
        public readonly float vitesse,depart,courbure;
        public Vol(V c,V r,float omega,float phase){
            centre=c;rayons=r;vitesse=omega;depart=phase;
            courbure=r.x*r.z*omega*omega*omega;
        }
        public V Point(float a,float phase)=>Point(a,phase,Sin(a),Cos(a));
        public V Point(float a,float phase,float sin,float cos){
            return centre+P(rayons.x*sin,rayons.y*(.71f*Sin(2*a+phase)+.29f*Cos(3*a-phase)),rayons.z*cos);
        }
        public V Tangente(float a,float phase,float sin,float cos){
            return P(rayons.x*cos,rayons.y*(1.42f*Cos(2*a+phase)-.87f*Sin(3*a-phase)),-rayons.z*sin)*vitesse;
        }
    }
    static readonly Vol[] trajets={
        new Vol(P(5.45f,4.97f,2.78f),P(6.86f,1.07f,7.67f),.554f,1.84f),
        new Vol(P(20.11f,4.64f,8.85f),P(4.59f,1.27f,12.18f),-.454f,2.21f),
        new Vol(P(6.64f,12.86f,17.6f),P(7.93f,.94f,6.81f),.504f,3.77f)
    };
    static int Groupe(int i)=>i/3;
    static float Phase(int i)=>i%3==0?0f:i%3==1?.489f:1.146f;
    static float Cap(int i,float t){
        var vol=trajets[Groupe(i)];
        return vol.depart+Phase(i)+vol.vitesse*t;
    }
    internal static V PositionSterne(int i,float t)=>trajets[Groupe(i)].Point(Cap(i,t),i*.76f);
    readonly Transform[] pointes=new Transform[16];
    void CreerSternes(){
        for(int i=0;i<oiseaux.Length;i++){
            var o=Node("Sterne",port,PositionSterne(i,0));oiseaux[i]=o;
            var corps=new Forme();
            const int lin=0xfff9e9,cendre=0xb9c7d8,encre=0x2d3443;
            corps.Ball(P(0,0,-.013f),P(.056f,.054f,.154f),lin,0,12);
            corps.Ball(P(0,.028f,-.036f),P(.051f,.034f,.113f),cendre,0,12);
            corps.Ball(P(0,.027f,.112f),P(.045f,.044f,.059f),lin,0,12);
            corps.Ball(P(0,.048f,.114f),P(.044f,.026f,.056f),encre,0,12);
            corps.Rod(P(0,.03f,.151f),P(0,.019f,.228f),.016f,.001f,0xed782c,0,8);
            for(int k=0;k<2;k++){
                int s=k*2-1;
                corps.Ball(P(s*.041f,.033f,.126f),V.one*.006f,0x251f21,0,6);
                corps.Ball(P(s*.046f,.035f,.127f),V.one*.0018f,0xffedca,0,6);
                corps.Tri(P(0,0,-.116f),P(s*.041f,.021f,-.088f),P(s*.078f,.022f,-.244f),lin,0,V.up);
                corps.Tri(P(0,0,-.116f),P(s*.078f,.022f,-.244f),P(0,.004f,-.17f),cendre,0,V.up);
                var bras=new Forme();
                V epaule=P(.026f*s,.014f,.017f),coude=P(.195f*s,.052f,.023f);
                V avant=P(0,.01f,.057f),arriere=P(0,0,-.099f);
                // Les deux sommets communs restent sur l'axe de battement de la main.
                V a=P(0,0,.043f),b=P(0,0,-.078f);
                bras.Face(avant,coude+a,coude,coude*0.05f,cendre,0,V.up);
                bras.Face(coude*.05f,coude,coude+b,arriere,lin,0,V.up);
                bras.Tri(arriere,coude+b,P(s*.108f,.003f,-.107f),lin,0,V.up);
                var aile=bras.Finish("Aile",o,pigment,epaule);
                var plume=new Forme();
                V bord=P(s*.128f,-.011f,-.018f),pointe=P(s*.255f,-.073f,-.124f);
                V creux=P(s*.102f,-.031f,-.073f);
                plume.Face(a,bord,creux,b,cendre,0,V.up);
                plume.Tri(bord,pointe,creux,lin,0,V.up);
                for(int j=0;j<7;j++){
                    V Ligne(int n)=>n<=3?V.Lerp(b,creux,n/3f):V.Lerp(creux,pointe,(n-3)/4f);
                    V basePlume=Ligne(j),suivante=Ligne(j+1);
                    V bout=V.Lerp(basePlume,suivante,.84f)+P(.008f*s,-.009f,-.035f)*Sin((j+.5f)*PI/7);
                    plume.Tri(basePlume,suivante,bout,j>4?encre:j%2==0?cendre:lin,0,V.up);
                }
                ailes[i*2+k]=aile;
                pointes[i*2+k]=plume.Finish("Rémiges",aile,pigment,coude);
            }
            corps.Finish("Corps",o,pigment);
        }
    }
    void Voler(float t){
        for(int i=0;i<oiseaux.Length;i++){
            var v=trajets[Groupe(i)];
            float a=Cap(i,t),sin=Sin(a),cos=Cos(a);
            V tangente=v.Tangente(a,i*.76f,sin,cos);
            float virage=v.courbure/tangente.magnitude;
            float roulis=-Atan(virage/9.81f)*Rad2Deg;
            oiseaux[i].SetLocalPositionAndRotation(v.Point(a,i*.76f,sin,cos),
                Q.LookRotation(tangente,V.up)*Q.AngleAxis(roulis,V.forward));
            float battement=t*(19.7f+i*.37f)+2*i;
            float puissance=SmoothStep(0,1,InverseLerp(-.44f,.36f,Sin(a*3+i*.67f)));
            // Les deux ailes pivotent en sens opposé autour du seul axe Z local.
            Q aile=Q.AngleAxis(-3+Sin(battement)*32*puissance,V.forward);
            Q plume=Q.AngleAxis(3+Sin(battement-.98f)*23*puissance,V.forward);
            int j=2*i;
            ailes[j+1].localRotation=aile;
            pointes[j+1].localRotation=plume;
            aile.z=-aile.z;plume.z=-plume.z;
            ailes[j].localRotation=aile;
            pointes[j].localRotation=plume;
        }
    }
 }
}
