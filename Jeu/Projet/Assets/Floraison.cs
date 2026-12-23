using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    void Floraison(){
        // Une graine locale laisse intacts les tirages des étals et des navires.
        var graines=new System.Random(537);
        float Entre(float a,float b)=>a+(b-a)*(float)graines.NextDouble();
        V Rayon(float a)=>P(Sin(a),0,Cos(a));
        V haut=V.up;
        var f=new Forme();
        int[] verts={0x25634b,0x39924b,0x80b434,0x569542,0x94bc40};
        int Vert()=>verts[graines.Next(verts.Length)];

        // Deux pans repliés autour de la nervure, puis une pointe recourbée.
        void Limbe(V pied,V bout,float largeur,float arc,int c){
            V axe=bout-pied;
            V aile=V.Cross(haut,axe).normalized;
            V milieu=pied+axe*.54f+haut*arc;
            V pli=milieu-haut*(largeur*.31f);
            V n=(haut*.82f-axe.normalized*axe.normalized.y*.58f).normalized;
            for(int s=-1;s<=1;s+=2){
                V bord=pli+aile*(s*largeur);
                V epaule=V.Lerp(bord,bout,.48f)+aile*(s*largeur*.21f)+haut*(arc*.23f);
                int teinte=s<0?c:T(c,.87f);
                V normale=(n+aile*(s*.31f)).normalized;
                f.Tri(pied,milieu,bord,T(teinte,.79f),Feuille,normale);
                f.Face(milieu,bout,epaule,bord,teinte,Feuille,normale);
            }
        }
        void Tige(V p,V q,float r=.008f){
            f.Rod(p,q,r,r*.67f,0x609439,Feuille,4,false);
        }
        void Corolle(V coeur,V n,float r,int c,bool blanche){
            int count=blanche?10:5;
            V u=V.Cross(n,V.right).normalized,v=V.Cross(n,u);
            float phase=Entre(0,6);
            for(int i=0;i<count;i++){
                float a=phase+i*(2*PI/count);
                V d=Cos(a)*u+Sin(a)*v;
                V pan=V.Cross(n,d)*(r*(blanche?.153f:.385f));
                V basePetale=coeur+d*(r*.08f);
                V m=coeur+(d*.68f+n*.14f)*r;
                V pointe=coeur+(d*Entre(.92f,1.07f)+n*Entre(.07f,.36f))*r;
                V normale=(n-d*.15f).normalized;
                int couleur=T(c,Entre(.89f,1.1f));
                f.Tri(basePetale,m-pan,m+pan,T(couleur,.83f),Feuille,normale);
                f.Face(m-pan,pointe-pan*.58f,pointe+pan*.58f,m+pan,couleur,Feuille,n);
            }
            f.Ball(coeur+n*(r*.14f),V.one*(r*(blanche?.273f:.207f)),blanche?0xffae13:0xffc96c,Feuille,6);
        }
        void TerreCuite(V sol,float s,int engobe){
            f.Repere(sol);
            (float,float,float,float) Cercle(float y,float r)=>(y*s,r*s,r*s,0);
            f.Loft(0xcb5c39,Pierre,22,Cercle(0,.211f),Cercle(.045f,.237f),Cercle(.09f,.221f),
                Cercle(.19f,.272f),Cercle(.36f,.326f),Cercle(.434f,.32f),Cercle(.45f,.30f));
            f.Loft(engobe,Pierre,22,Cercle(.392f,.315f),Cercle(.414f,.362f),Cercle(.485f,.362f),
                Cercle(.501f,.343f),Cercle(.501f,.31f),Cercle(.464f,.29f));
            f.Band(haut*(.461f*s),.302f*s,.014f*s,0x513121,Pierre,22);
            for(int i=0;i<2;i++)f.Band(haut*((.42f+i*.054f)*s),.365f*s,.009f*s,0xffc371,Pierre,22);
            for(int j=0;j<22;j++){
                V d=Rayon((j+.5f)*PI/11);
                V centre=(d*.363f+haut*.447f)*s;
                V cote=V.Cross(haut,d)*(.029f*s);
                f.Face(centre-cote,centre+haut*(.019f*s),centre+cote,centre-haut*(.019f*s),0xffe0a0,Pierre,d);
            }
            f.Repere(V.zero);
        }

        V terre=P(-4.49f,0,-1.47f);
        TerreCuite(terre,1,0x178583);
        terre+=haut*.467f;
        for(int j=0;j<63;j++){
            V d=Rayon(j*2.39996f);
            float h=Entre(.01f,.31f);
            V pied=terre+d*Entre(.03f,.14f);
            V bout=terre+d*(.485f-h*.62f)+haut*h;
            Limbe(pied,bout,Entre(.057f,.104f),Entre(.072f,.143f),Vert());
        }
        // Les rameaux franchissent la lèvre avant de retomber contre la panse.
        for(int i=0;i<7;i++){
            float a=i*.89f;
            V p=terre+Rayon(a)*.17f;
            int longueur=graines.Next(4,8);
            for(int j=0;j<longueur;j++){
                a+=Entre(-.13f,.13f);
                V d=Rayon(a);
                V q=terre+d*(.406f-.013f*j)+haut*(.097f-.056f*j);
                Tige(p,q);
                V bout=q+d*.062f+V.Cross(haut,d)*(j%2==0?.088f:-.088f)-haut*.087f;
                Limbe(q,bout,.051f,.021f,Vert());
                p=q;
            }
        }

        int[] rouges={0xe71840,0xff4836,0xff6581,0xcc143b};
        for(int i=0;i<9;i++){
            V d=Rayon(i*2.39996f);
            float r=.325f*Sqrt(i/9f);
            V c=terre+d*r+haut*(Entre(.42f,.53f)-r*.48f);
            Tige(terre+d*.1f,c,.012f);
            V axe=(d*(.45f+r)+haut).normalized;
            V lateral=V.Cross(axe,haut).normalized;
            V tangent=V.Cross(axe,lateral);
            for(int k=0;k<9;k++){
                float a=k*2.4f;
                V n=(axe*(1.25f-.134f*k)+(lateral*Cos(a)+tangent*Sin(a))*Sqrt(k/8f)).normalized;
                V bouton=c+n*.077f;
                Tige(c,bouton,.005f);
                Corolle(bouton,n,Entre(.048f,.069f),rouges[i%4],false);
            }
        }
        V lavande=P(-4.32f,0,-2.16f);
        TerreCuite(lavande,.62f,0xa94536);
        lavande+=haut*.29f;
        for(int i=0;i<39;i++){
            V d=Rayon(i*2.4f);
            Limbe(lavande+d*.056f,lavande+d*Entre(.18f,.31f)+haut*Entre(.024f,.215f),
                .031f,.04f,i%2==0?0x72af84:0x448668);
            if(i>=18)continue;
            V p=lavande+d*Entre(.02f,.115f);
            V sommet=lavande+haut*Entre(.345f,.56f)+d*Entre(.055f,.299f);
            Tige(p,sommet,.006f);
            V axe=(sommet-p).normalized;
            for(int k=0;k<5;k++){
                V centre=sommet-axe*(.028f*k)+Rayon(i+k*2.4f)*.008f;
                float r=.017f+.003f*k;
                f.Ball(centre,P(r,.028f,r),k==0?0xe1b7ff:k<3?0xae75fc:0x7244c9,Feuille,6);
            }
        }
        f.Finish("Poteries du marché",port,pigment);

        f=new Forme();
        // Éviter les empreintes des fûts et des casiers contre la rive.
        float[] joints={-3.14f,-1.93f,-3.72f,-4.86f,-5.31f,.94f,1.06f,1.55f,5.86f,6.01f,6.75f};
        foreach(float z in joints){
            V p=P(Entre(4.32f,4.4f),.003f,z);
            V racine=p-haut*.044f;
            float s=Entre(.48f,1.14f);
            for(int k=0;k<22;k++){
                V d=Rayon(k*2.4f);
                V bout=p+(haut*Entre(.038f,.223f)+d*Entre(.042f,.17f))*s;
                Limbe(racine+d*.022f,bout,.018f*s,.024f*s,Vert());
            }
            if(s<.79f&&z!=-3.72f)continue;
            for(int k=0;k<4;k++){
                V d=Rayon(k*2.4f+z);
                V coeur=p+(d*Entre(.048f,.168f)+haut*Entre(.18f,.344f))*s;
                coeur.x=Min(coeur.x,4.509f);
                Tige(racine,coeur,.005f);
                Corolle(coeur,(haut+d*.63f+V.back*.46f).normalized,Entre(.047f,.071f)*s,0xfffadb,true);
            }
        }
        // Massifs aux pieds des amarres, au-dessus des joints du calcaire.
        foreach(float z in new[]{-6.54f,-6.09f,-4.27f,-2.54f,-2.13f,1.34f,3.66f,6.78f}){
            V pied=P(4.29f,-.013f,z);
            for(int i=0;i<36;i++){
                V d=Rayon(i*2.4f);
                V bas=pied+d*Entre(.02f,.164f);
                V bout=bas+d*Entre(.06f,.19f)+haut*Entre(.045f,.214f);
                bout.x=Min(bout.x,4.57f);
                if(z==3.66f)bout.z=Clamp(bout.z,3.534f,3.814f);
                Limbe(bas-haut*.028f,bout,Entre(.017f,.054f),.044f,Vert());
            }
            for(int i=0;i<10;i++){
                V d=Rayon(i*2.4f);
                V tete=pied+d*Entre(.052f,.32f)+haut*Entre(.143f,.285f);
                tete.x=Min(tete.x,4.508f);
                if(z==3.66f)tete.z=Clamp(tete.z,3.572f,3.782f);
                Tige(pied+d*.096f-haut*.028f,tete,.006f);
                Corolle(tete,(haut+d*.58f+P(.75f,0,-.54f)).normalized,
                    Entre(.047f,.074f),i%4==0?0xffcb1c:0xfffae2,true);
            }
        }
        f.Finish("Marguerites du parapet",port,pigment);
    }
 }
}
