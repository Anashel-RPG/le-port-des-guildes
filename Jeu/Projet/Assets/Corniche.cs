using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    // Les crêtes s'abaissent en gradins autour d'une épine plus claire.
    static void Massif(Forme f,V centre,V taille,int roche,int graine){
        const int n=17;
        float angle=graine*.641f;
        V sommet=centre+P(.127f*taille.x*Cos(angle),taille.y,.171f*taille.z*Sin(angle));
        V Arete(int k,int j){
            float a=angle+2*PI*(k%n)/n;
            float creux=Sin(5*a+.74f)*.099f+.073f*Cos(8*a)+.041f*Sin(7*a);
            float r=(1+creux)*(j==0?1.12f:j==1?.862f:j==2?.556f:.23f);
            float pente=j==0?-.163f:j==1?.291f:j==2?.531f:.748f;
            float h=pente+creux*.751f+.083f*Cos(a*3+1.71f*j);
            return V.Lerp(centre,sommet,h)+P(r*taille.x*Sin(a),0,r*taille.z*Cos(a))-V.up*.87f*(1-h);
        }
        for(int i=0;i<n;i++){
            int ton=T(roche,.961f+.118f*Sin(3.91f*i+angle));
            for(int j=0;j<3;j++){
                V a=Arete(i,j),b=Arete(i+1,j),c=Arete(i+1,j+1),d=Arete(i,j+1);
                f.Tri(a,b,d,ton);
                f.Tri(d,b,c,T(ton,1.082f));
            }
            int pic=taille.y>12&&Cos(5*i+angle)>.29f?0xc3c9dc:0x89a7bb;
            f.Tri(Arete(i,3),Arete(i+1,3),sommet,pic);
        }
    }
    // Deux ressauts de falaise sous la citadelle. Les plantes suivent le bord des strates.
    void Corniche(Forme f) {
        var hasard=new System.Random(682);
        float Entre(float a,float b)=>a+(float)hasard.NextDouble()*(b-a);
        int[] roche={0xa99a8c,0x9e9595,0xbcb1a1,0xa49d96,0xbfb7b4,0x858797};
        int[] verts={0x456420,0x668236,0x215844,0x8c982a,0x7e993b,0x335a28};
        int Vert()=>verts[hasard.Next(verts.Length)];
        void Cime(V p,float rayon,float phase){
            V centre=p+V.up*(rayon*.146f);
            f.Ball(centre,P(.936f,.572f,.835f)*rayon,0x42642a,40,7);
            for(int i=0;i<7;i++){
                float a=phase+i*2.4f;
                V q=centre+P(.613f*Cos(a),.21f+.42f*Sin(a*3.78f),.579f*Sin(a))*rayon;
                float m=rayon*(.514f+.129f*Cos(3.31f*a));
                int teinte=T(Vert(),1f+.35f*(q.y-centre.y)/rayon);
                f.Ball(q,P(m,m*.772f,m*.837f),teinte,40,6);
                for(int j=0;j<6;j++){
                    float b=a*3.284f+j*1.046f;
                    V d=P(Cos(b),.38f+.396f*Sin(7.8f*b),Sin(b));
                    V biais=P(-d.z,0,d.x);
                    V baseFeuille=q+d*(m*.537f);
                    V bout=q+d*(m*1.139f)+V.up*(m*.38f);
                    V l=biais*(m*.36f);
                    f.Tri(baseFeuille-l,bout,baseFeuille+l,T(teinte,1.139f),40,(d+V.up).normalized);
                }
            }
        }
        void TigeSurParoi(V p,V n,float chute,float phase){
            V tangent=V.Cross(n,V.up).normalized;
            V a=p;
            for(int i=0;i<6;i++){
                V b=a-V.up*(chute*.16f)+n*(.013f+chute*.037f)+tangent*(.035f*Cos(i+phase));
                float m=(1-i*.129f)*chute*.078f;
                f.Rod(a,b,m*.62f,m*.39f,0x4d6125,40,4,false);
                for(int s=-1;s<=1;s+=2){
                    V d=tangent*(s*m*1.51f)+n*m*.79f-V.up*(m*1.59f);
                    f.Tri(a,b+tangent*(m*s*1.39f),b+d,Vert(),40,n);
                }
                a=b;
            }
        }
        void Pic(V centre,float r,float h,bool couvert){
            const int n=9;
            var contour=new V[n];var pied=new V[n];
            float phase=Entre(-.34f,.34f);
            int pierre=roche[hasard.Next(roche.Length)];
            for(int j=0;j<n;j++){
                float a=phase+2*PI*j/n;
                var radial=P(Sin(a),0,Cos(a))*r*Entre(.78f,1.14f);
                pied[j]=centre+radial*1.32f;
                contour[j]=centre+radial+P(.15f,h+Entre(-.27f,.29f)*r,.23f);
            }
            for(int j=0;j<n;j++){
                int k=(j+1)%n;
                V a=pied[j],b=pied[k],c=contour[k],d=contour[j];
                int teinte=T(pierre,Entre(.78f,1.17f));
                V normal=V.Cross(b-a,d-a).normalized;
                var p=V.Lerp(a,d,.66f)+normal*r*.066f;
                f.Tri(a,b,p,T(teinte,.76f),Falaise,normal);
                f.Tri(p,b,c,teinte,Falaise);
                f.Tri(p,c,d,T(teinte,1.08f),Falaise,normal);
                f.Tri(centre+P(.15f,h,.23f),d,c,couvert?0x607c36:teinte,couvert?40:Pierre,V.up);
                if(!couvert)continue;
                V rebord=V.Lerp(c,d,.43f);
                f.Face(d,c,c-V.up*.12f+normal*.027f,d-V.up*.19f+normal*.02f,Vert(),40,normal);
                if(normal.z<.35f&&hasard.Next(4)!=0){
                    Cime(rebord,Entre(.116f,.316f)*r,phase+j);
                    if(j%2==1)TigeSurParoi(rebord,normal,Entre(.36f,1.44f),phase);
                }
            }
            if(couvert&&hasard.Next(3)==0){
                float taille=Entre(.6f,1.68f);
                V p=centre+P(.15f,h-.231f,.23f);
                f.Rod(p,p+V.up*taille,.087f,.042f,Acajou,Bois,6);
                if(hasard.Next(3)!=0)Cime(p+V.up*taille,taille*.431f,phase);
                else for(int j=0;j<4;j++){
                    V u=p+V.up*(.37f+j*.227f)*taille;
                    float m=(.34f-.053f*j)*taille;
                    V haut=u+V.up*.593f*taille;
                    int ton=T(0x244736,1f+j*.146f);
                    f.Rod(u,haut,m*.679f,.012f,ton,40,8);
                    for(int k=0;k<10;k++){
                        float a=phase+j*1.413f+k*PI*.2f;
                        V axe=P(Sin(a),0,Cos(a)),lat=P(Cos(a),0,-Sin(a));
                        V pointe=u+axe*(m*(.91f+.126f*Cos(3*a)))-V.up*(m*.205f);
                        V gauche=u+axe*m*.581f-lat*(m*.285f);
                        V droit=u+axe*m*.581f+lat*(m*.285f);
                        V normal=(axe+V.up*.59f).normalized;
                        f.Tri(gauche,pointe,haut,ton,40,normal);
                        f.Tri(pointe,droit,haut,T(ton,1.154f),40,normal);
                    }
                }
            }
        }
        for(int j=0;j<2;j++)for(int i=0;i<22;i++){
            float x=-21+.91f*i,z=24.67f+j*2.51f+Entre(-.39f,.51f);
            float cote=1-Clamp01(Abs(x+10.34f)/11.45f);
            float h=2.82f+cote*4.93f+j*2.23f+Entre(-.75f,.72f);
            Pic(P(x,-1,z),Entre(.79f,1.39f),h+1,true);
            if(j==0){
                Pic(P(x-.15f,-1,z-.31f),Entre(.52f,.96f),h*.91f,false);
                if(i==6||i==12||i==15||i==18||i==20){
                    float coteau=h*.684f;
                    V p=P(x-.17f,-1,z-1.729f);
                    Pic(p,1.143f,coteau+1f,false);
                    Surplomb(f,p+P(.15f,coteau+1f,.23f),.773f+.089f*(i%3),i);
                }
            }
        }
        // L'arche côté large garde le ciel visible à travers la roche.
        f.Repere(P(37,-1.58f,54),35);
        for(int s=-1;s<=1;s+=2){
            Pic(P(s*6.75f,-.8f,0),2.86f,6.72f,true);
            Pic(P(s*9.26f,-1,0),2.79f,4.48f,true);
        }
        for(int j=0;j<13;j++){
            float a=(j-6)*.195f;
            V dir=P(Sin(a),Cos(a),0),p=dir*4.85f+P(0,1,0);
            f.Box(p,P(1.68f,2.18f+Entre(-.2f,.55f),Entre(2.8f,3.84f)),roche[hasard.Next(roche.Length)],Pierre,R(0,0,-a*Rad2Deg));
            f.Ball(p+dir*1.07f,P(.98f,.25f,1.61f),Vert(),40,8);
        }
        f.Repere(V.zero);
    }
 }
}
