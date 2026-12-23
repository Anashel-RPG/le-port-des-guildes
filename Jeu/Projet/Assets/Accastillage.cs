using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    void Accastillage(Transform root){
        var f=new Forme();
        const int Chanvre=0x643824, Corde=0xcc8543, Fer=0x342536;
        // Même bord supérieur que dans Navire, de la poupe au beaupré.
        V Bord(float x,int cote){
            float u=.5f+x/9.6f;
            return P(x,1.27f+.93f*Pow(Abs(x/4.8f),3),cote*(.31f+1.23f*Sin(Pow(u,1.39f)*PI)));
        }
        void Fil(V a,V b,float r,int couleur){
            f.Rod(a,b,r,r,couleur,Toile,5,false);
        }
        void Poulie(V p,int cote){
            V axe=V.forward*cote;
            f.Rod(p-axe*.041f,p+axe*.04f,.079f,.079f,Chanvre,Bois,8);
            f.Rod(p+axe*.04f,p+axe*.058f,.041f,.035f,Miel,Or,6);
        }
        void Haubans(float x,float sommet,int cote,int nombre){
            V dehors=V.forward*cote;
            V baseMat=Bord(x,cote);
            // Déborder le porte-haubans pour passer devant le plat-bord.
            V centre=baseMat+dehors*.28f+V.up*.03f;
            f.Box(centre-dehors*.18f,P(1.14f,.1f,.54f),Acajou,Bois);
            f.Box(centre+dehors*.09f,P(1.16f,.052f,.05f),Miel,Or);
            V gauche=centre-V.right*.46f;
            V droite=centre+V.right*.46f;
            V tete=P(x,sommet,cote*.08f);
            for(int j=-1;j<=1;j++){
                V pied=centre+V.right*(.46f*j);
                V cap=V.Lerp(pied,tete,.15f);
                f.Bar(Bord(pied.x,cote)-V.up*.41f-V.right*(pied.x*.037f),pied,.068f,Fer);
                Fil(pied,cap,.038f,Corde);
                Poulie(cap,cote);
                Fil(cap,tete,.026f,Chanvre);
            }
            for(int j=0;j<nombre;j++){
                float t=.27f+.56f*j/nombre;
                V a=V.Lerp(gauche,tete,t),b=V.Lerp(droite,tete,t);
                Fil(a-V.right*.036f,b+V.right*.036f,.021f,Corde);
            }
        }
        for(int i=0;i<3;i++){
            float x=(i-1)*2.78f;
            float h=i==1?7.4f:i==0?6.28f:5.31f;
            float largeur=i==1?2.99f:2.29f;
            float haut=h+(i==1?1.53f:1.28f);
            float hune=h-(i==1?4.38f:3.07f);
            V pomme=P(x,haut,0),vergue=P(x,h+.61f,-.07f);
            f.Rod(P(x,h+.38f,0),pomme,.066f,.036f,Chene,Bois,8);
            f.Band(pomme,.068f,.105f,Miel,Or,8);
            f.Band(vergue+V.forward*.07f,.11f,.16f,Chanvre,Bois,8);
            for(int cote=-1;cote<=1;cote+=2){
                V bras=V.right*cote;
                V bout=vergue+bras*(largeur*.29f);
                f.Rod(vergue,bout,.079f,.038f,Chene,Bois,8);
                f.Rod(bout-bras*.14f,bout-bras*.065f,.056f,.052f,Miel,Or,8);
                Fil(pomme-V.up*.14f,bout-bras*.105f,.016f,Chanvre);
                V boutBas=P(x+cote*largeur*.56f,h-.52f,-.1f);
                f.Rod(boutBas-bras*.1f,boutBas,.081f,.073f,Miel,Or,8);
            }
            // Côté mer les haubans montent derrière la toile. Côté quai
            // ils s'arrêtent sous la bordure de la voile entièrement déployée.
            Haubans(x,h-.21f,1,8);
            if(i!=2){
                f.Rod(P(x,hune-.17f,0),P(x,hune,0),.11f,.35f,Acajou,Bois,10);
                f.Band(P(x,hune,0),.36f,.065f,Miel,Or,10);
                Haubans(x,hune-.062f,-1,5);
            }
            f.Band(P(x,1.75f,0),.14f,.09f,Fer,Or,8);
        }
        for(int cote=-1;cote<=1;cote+=2){
            for(int i=0;i<=24;i++){
                float x=(i-12)*.4f;
                V p=Bord(x,cote);
                if(i>0){
                    V a=Bord(x-.4f,cote);
                    f.Bar(a+V.up*.30f,p+V.up*.30f,.068f,Acajou);
                }
                if(i%3!=0)continue;
                f.Box(p+V.up*.23f,P(.122f,.49f,.128f),Acajou,Bois);
                f.Box(p+V.up*.46f,P(.145f,.073f,.145f),Miel,Or);
                f.Band(p+V.up*.53f,.052f,.088f,Chene,Bois,6);
            }
            // Joues du beaupré et sous-barbe.
            V etrave=Bord(4.8f,cote);
            V nez=P(6.49f,3.48f,0);
            V axe=(nez-P(3.2f,1.61f,0)).normalized;
            f.Bar(etrave-V.up*.08f,P(5.26f,2.78f,0),.103f,Chene);
            f.Rope(Bord(3.6f,cote)+V.up*.36f,nez-axe*.44f,.086f,.021f,Chanvre,6);
            if(cote==1){
                f.Rope(P(4.53f,1.22f,0),nez,.065f,.03f,Chanvre,6);
                for(int j=0;j<3;j++){
                    V a=nez-axe*(j*.57f);
                    f.Rod(a-axe*.12f,a,.107f,.102f,j==1?Fer:Miel,Or,8);
                }
            }
            V bout=Bord(-4.8f,cote);
            f.Bar(bout,bout+V.up*.6f,.1f,Chene);
            V lampe=bout+V.up*.73f;
            f.Band(lampe,.10f,.23f,0xffba48,Lumiere,6);
            f.Band(lampe-V.up*.125f,.123f,.06f,Fer,Or,6);
            f.Rod(lampe+V.up*.11f,lampe+V.up*.24f,.164f,.03f,Fer,Or,6);
            f.Band(lampe+V.up*.24f,.043f,.07f,Miel,Or,6);
            Fil(bout+V.up*.42f,P(-2.78f,6.51f,0),.022f,Chanvre);
        }
        // Fermer les tableaux entre les deux bords. Le bas suit la quille.
        for(int sens=-1;sens<=1;sens+=2){
            V a=Bord(sens*4.8f,-1),b=Bord(sens*4.8f,1);
            V pied=P(sens*4.032f,-.27f,0);
            V c=pied-V.forward*.214f,d=pied+V.forward*.214f;
            if(sens==1)f.Face(a,b,d,c,Acajou,Bois,V.right);
            else f.Face(b,a,c,d,Acajou,Bois,V.left);
            f.Bar(a,b,.14f,Chene);
            f.Bar(a+V.up*.36f,b+V.up*.36f,.08f,Miel);
            f.Bar(c,a,.098f,Chene);
            f.Bar(d,b,.098f,Chene);
        }
        f.Finish("Haubans, vergues et fanaux",root,pigment);
    }
 }
}
