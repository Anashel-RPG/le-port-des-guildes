using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    // Tout le détroit rejoint le maillage de Lointain. Les phases fixes évitent
    // de modifier les tirages qui déterminent les façades du port.
    void RecifsDuLarge(Forme f){
        f.Repere(V.zero);
        const int Taille=35,Tuile=36,Falaise=37,Humide=38,Verdure=40;
        const float mer=-.815f;

        // Les dalles affleurantes ont un côté raide et une queue immergée.
        void Ecueil(float x,float z,float r,float hauteur,float cap){
            var rotation=R(0,cap);
            V p=P(x,mer,z);
            V Pointe(int i,int rang){
                float a=(i%7)*2*PI/7;
                float m=1+.18f*Sin(3*a+x)+.12f*Cos(2*a+z);
                float k=rang==0?1.19f:rang==1?1:.54f;
                float h=rang==0?-.45f:rang==1?.048f:hauteur*(.68f+.28f*Sin(a)+.1f*Cos(3*a));
                return p+rotation*P(r*(m*k*Sin(a)*.65f+.12f*rang),h,r*m*k*Cos(a));
            }
            for(int i=0;i<7;i++){
                V a=Pointe(i,0),b=Pointe(i+1,0),c=Pointe(i+1,1),d=Pointe(i,1);
                V e=Pointe(i+1,2),g=Pointe(i,2);
                f.Face(a,b,c,d,0x587476,Humide);
                f.Face(d,c,e,g,0x837975,Humide);
                f.Tri(g,e,p+P(.12f*r,hauteur,0),0xb1a395,Falaise);
                // L'eau blanche se brise par endroits, sur le flanc exposé.
                if(a.x<x&&Sin(z+i*2.84f)>.03f){
                    V dehors=((c+d)*.5f-p).normalized;
                    V dos=V.Lerp(c,d,.4f)+dehors*(r*.24f)+V.up*.065f;
                    f.Tri(c,d,dos,0xc6f4ed,Lumiere,V.up);
                    f.Tri(dos,d,dos+dehors*(r*.56f)-V.up*.18f,0x76d5db,Lumiere,V.up);
                }
            }
        }

        // Les strates obliques partagent leur découpe, avec un retrait au-dessus
        // de la laisse de mer puis un second sous le tapis d'herbe.
        void Banc(float x,float z,float rx,float rz,float haut,float cap,int teinte,bool herbe=true){
            var rotation=R(0,cap);
            float phase=x*.771f+z*.329f;
            int n=rx+rz>10?19:13;
            var colonnes=new V[n,7];
            float hauteur=haut-mer;
            for(int i=0;i<n;i++){
                float a=i*(2*PI/n);
                float s=Sin(a),c=Cos(a);
                float faille=.13f*Cos(5*a+phase)+.088f*Sin(8*a-phase)+.087f*Cos(3*a);
                float pente=.112f*s+.154f*Cos(2*a-phase)+.182f*Cos(a+phase);
                float criniere=hauteur*(1+pente+faille*.74f);
                float joint=criniere*(.474f+.068f*Cos(a*2+phase));
                V Coupe(float r,float y){
                    float largeur=r*(1+faille)+.023f*Sin(7*a+y);
                    float biais=y/hauteur;
                    return P(x,mer,z)+rotation*P(rx*(s*largeur+.13f*biais),y,rz*(c*largeur-.11f*biais));
                }
                colonnes[i,0]=Coupe(1.12f,-.66f);
                colonnes[i,1]=Coupe(1.07f,.103f+.041f*Cos(a*6));
                colonnes[i,2]=Coupe(.892f+.081f*c,joint);
                colonnes[i,3]=Coupe(.813f+.071f*c,joint+criniere*.052f);
                colonnes[i,4]=Coupe(.68f+.115f*Sin(3*a),criniere*.896f);
                colonnes[i,5]=Coupe(.636f+.113f*Sin(3*a),criniere*.951f);
                colonnes[i,6]=Coupe(.436f,hauteur*(1+pente*.32f));
            }
            for(int i=0;i<n;i++){
                int suivant=(i+1)%n;
                float veine=.92f+.106f*Cos(i*2.177f+phase);
                int lande=T(0x9fab39,veine+.119f*Sin(i*3));
                for(int j=0;j<6;j++){
                    V a=colonnes[i,j],b=colonnes[suivant,j],c=colonnes[suivant,j+1],d=colonnes[i,j+1];
                    bool gazon=herbe&&j==5;
                    int modele=gazon?Verdure:j==0?Humide:Falaise;
                    float valeur=j==0?.64f:j==1?.795f:j==2?1.11f:j==3?1:.94f;
                    int ton=gazon?lande:T(teinte,veine*valeur);
                    f.Tri(a,b,d,ton,modele);
                    f.Tri(d,b,c,T(ton,1.062f),modele);
                    if(herbe&&j==4&&Cos(phase+i*2.31f)>-.15f){
                        V racine=V.Lerp(c,d,.41f);
                        float longueur=Min(.4f,hauteur*.152f);
                        V vent=P(-.17f,.01f,.08f);
                        f.Ball(racine+vent*.34f,P(.83f,.46f,1.23f)*longueur,0x668935,Verdure,6);
                        f.Ball(racine+vent-V.up*(longueur*.54f),P(.62f,.94f,.84f)*longueur,0x497223,Verdure,6);
                    }
                }
                f.Tri(colonnes[i,6],colonnes[suivant,6],P(x,haut,z),herbe?lande:teinte,herbe?Verdure:Falaise);
            }
        }

        // Les houppiers sont couchés dans le même sens par le vent du large.
        void Pin(float x,float y,float z,float taille){
            V p=P(x,y,z),fourche=p+P(.09f,.58f,.074f)*taille;
            f.Rod(p-V.up*(taille*.45f),fourche,.089f*taille,.05f*taille,0x483541,Bois,6);
            for(int i=0;i<4;i++){
                float a=i*2.4f+x;
                V tete=fourche+P(.34f*Cos(a),.43f-.088f*i,.47f*Sin(a)+.143f)*taille;
                f.Rod(fourche-V.up*(i*.042f*taille),tete,.056f*taille,.021f*taille,0x503436,Bois,5,false);
                f.Ball(tete,P(.407f,.247f,.433f)*taille,i==0?0x719232:0x286340,Verdure,7);
                f.Ball(tete+P(-.093f,.112f,.052f)*taille,P(.328f,.19f,.376f)*taille,
                    i==0?0xa7b934:i==1?0x86a331:0x4a842f,Verdure,6);
            }
        }

        // Côté sud, deux promontoires en retrait et un chenal derrière la gabare.
        Banc(28,-62,11,6,7.7f,-16,0x65869c,false);
        Banc(35,-58,7,5,5.6f,-33,0x778699);
        Banc(51,-51,8,11,6.7f,28,0x81909a);
        Banc(54,-43,4,5,3.6f,8,0x998f8a);
        Banc(61,-46,7,9,8.2f,-26,0x787ea0,false);
        Banc(44,-36,2.6f,3.9f,2.2f,-28,0xb6a592);
        Pin(44,2.2f,-36,1.77f);
        Pin(45,2.11f,-35,1.15f);
        Ecueil(41,-34,1.48f,1.19f,41);
        Ecueil(40,-32,1.07f,.61f,29);
        Ecueil(39,-31,.87f,.46f,18);

        // Laisser libre la diagonale vers l'arche au nord. Les deux petits
        // récifs de ce bord restent devant une ligne de côte bleutée.
        Banc(83,16,6,8,4.26f,14,0x7a96b5,false);
        Banc(78,12,7,4.7f,3.23f,43,0x728aa5,false);
        Banc(55,10,3.5f,5.06f,2.08f,21,0xc2b699);
        Banc(54,13,2.7f,2.34f,3.26f,-8,0xb6a385);
        Pin(54,3.26f,13,1.78f);
        Pin(53.9f,3.16f,12.17f,1.3f);
        Pin(54.7f,2.08f,9.44f,1.59f);
        Ecueil(51,10,1.31f,.72f,28);
        Ecueil(50,8,1.55f,.91f,8);
        Ecueil(48,6,.94f,.36f,25);

        // Une pointe rocheuse en contrebas du phare, des pins à l'abri de la tour.
        Banc(48,-10,4.85f,6.36f,2.11f,-17,0xc4b199);
        Banc(50,-14.85f,3.58f,3.42f,1.83f,32,0xac9985);
        Banc(47,-5.24f,2.54f,2.99f,.84f,8,0xbeb5a7);
        Pin(50,1.83f,-14.85f,2.42f);
        Pin(49,1.8f,-15.23f,1.89f);
        Pin(50.11f,1.72f,-15.86f,1.26f);
        Pin(46.9f,.84f,-5.19f,1.25f);
        for(int i=0;i<9;i++){
            float a=.12f+i*.346f;
            Ecueil(48-5.25f*Sin(a),-10+6.57f*Cos(a),
                .72f+.71f*Abs(Sin(3.6f*i)),.47f+.29f*Cos(4.94f*i),i*61);
        }
        Ecueil(43.5f,-3.24f,1.44f,.68f,-52);
        Ecueil(42.2f,-2.6f,.84f,.27f,62);

        // Tour maçonnée, encorbellement, garde-corps, lanterne et girouette.
        V O(float y)=>P(48,y,-10);
        const int chaux=0xffedbf,rouille=0xb53722,fer=0x322636;
        f.Rod(O(1.41f),O(2.58f),1.58f,1.37f,0xb59d86,Taille,12);
        f.Band(O(2.55f),1.43f,.16f,0xe2c898,Taille,12);
        f.Rod(O(2.6f),O(5.84f),1.197f,.866f,chaux,Taille,16,false);
        f.Rod(O(4.46f),O(4.97f),1.029f,.971f,rouille,Taille,16,false);
        f.Band(O(5.73f),.97f,.164f,0xe7c994,Taille,16);
        f.Rod(O(5.75f),O(6.01f),.941f,1.293f,0xbf9671,Taille,16,false);
        f.Band(O(6.03f),1.349f,.116f,fer,Or,16);
        f.Band(O(6.19f),.764f,.29f,rouille,Taille,12);
        f.Band(O(6.71f),.648f,.866f,0xffb92a,Lumiere,12);
        f.Band(O(6.72f),.659f,.41f,0xffdf76,Lumiere,12);
        for(int j=0;j<12;j++){
            V D(int k)=>P(Cos(k*PI/6),0,Sin(k*PI/6));
            V d=D(j);
            V pied=O(6.07f)+1.247f*d;
            f.Bar(pied,pied+V.up*.443f,.047f,fer,Or);
            f.Bar(O(6.501f)+1.247f*d,O(6.501f)+1.247f*D(j+1),.061f,fer,Or);
            if(j%2!=0)continue;
            f.Bar(O(6.24f)+.656f*d,O(7.16f)+.656f*d,.083f,fer,Or);
            f.Bar(O(5.52f)+.844f*d,O(6.01f)+1.217f*d,.143f,chaux,Taille);
            V fenetre=O(3.77f)+d*1.07f;
            f.Box(fenetre,P(.121f,.52f,.286f),fer,Bois,R(0,-30*j));
            f.Ball(fenetre+V.up*.252f,P(.109f,.147f,.149f),fer,Bois,8);
        }
        f.Band(O(7.137f),.968f,.105f,fer,Or,16);
        f.Rod(O(7.17f),O(7.59f),1.012f,.403f,0xe04122,Tuile,16);
        f.Rod(O(7.588f),O(7.93f),.409f,.08f,rouille,Tuile,16,false);
        f.Band(O(8.11f),.034f,.57f,fer,Or,8);
        f.Ball(O(7.969f),V.one*.112f,Miel,Or,8);
        f.Tri(O(8.402f),O(8.144f),O(8.336f)+V.forward*.762f,Rouge,Toile,V.left);
    }
 }
}
