using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    // Rue au sud. Les cotes sont locales, la façade regarde le quai (+Z).
    void ContreQuai(Forme f,int j,float h,int teinte){
        // Maison : une couleur de toiture, huit couleurs de volets.
        // La rue n'influe pas sur les enrochements ni les accessoires qui suivent.
        for(int tirage=0;tirage<9;tirage++)rng.NextDouble();

        const int verre=29,menuiserie=30,chaux=31,tuile=34;
        const int creux=0x42283a,bois=0x844327,miel=0xc5783c,fer=0x403347;
        const float sol=.30f,demi=1.899f,fond=-3.84f;
        int n=j+3;
        bool haut=h>=4.23f;
        bool pignon=j==0||j==1||j==-2||j==3||j==6;
        bool vente=j==0||j==-2||j==2||j==5;
        bool balcon=haut&&(j==-1||j==2||j==4);
        int sens=n%3==1||j==0?-1:1;
        int mur=j==1?0x69bfb9:j==0?0xffd692:j==-1?0xffe0ac:
                j==-2?0xef9f64:j==2?0xf5a951:j==3?0xfce6c2:teinte;
        int enduit=mur==0x69bfb9||mur==0x90cbc5?14:chaux;
        int terre=n%4==1?0xb63f24:n%4==2?0xe4652e:n%4==0?0xc54b24:0xd34c2a;
        int volet=n%3==2?0x2b7282:n%3==1?0x953f2b:0x477460;
        float bande=haut?2.72f+.11f*Sin(n*17):h;
        float avant=haut?.276f:0;
        float fleche=pignon?1.51f+.196f*Cos(n*3.48f):1.28f+.156f*Sin(j*7.88f);
        float faite=h+fleche;

        void Planche(float x,float y,float z,float l,float a,float d,int c,int m=menuiserie){
            f.Box(P(x,y,z),P(l,a,d),c,m);
        }
        void Disque(float x,float y,float z,float r,int c,int m){
            f.Rod(P(x,y,z-.063f),P(x,y,z),r,r,c,m,12);
        }
        void Fleurs(float x,float y,float z,float l,int motif){
            Planche(x,y,z,l,.165f,.273f,bois);
            Planche(x,y+.076f,z+.128f,l+.044f,.048f,.061f,miel);
            for(int a=0;a<6;a++){
                float u=x+l*((a+.5f)/6-.5f);
                float v=y+.123f+.039f*Sin(7.4f*a+motif);
                f.Ball(P(u,v,z+.049f),P(l*.154f,.124f,.139f),
                       a%2==0?0x538339:0x87a932,Feuille,6);
                int c=(a+motif)%3==0?0xffdc8d:motif%2==0?0xe83b51:0xa453cc;
                f.Ball(P(u,v+.059f,z+.15f),P(.061f,.072f,.055f),c,Feuille,5);
                if((a+motif)%4==0){
                    f.Bar(P(u,v,z+.147f),P(u+.034f,y-.184f,z+.191f),.034f,0x466429,Feuille);
                    f.Ball(P(u+.04f,y-.132f,z+.19f),P(.063f,.112f,.042f),0x709037,Feuille,5);
                }
            }
        }
        void Baie(float x,float y,float z,float largeur,float hauteur,int style,bool battants){
            float r=largeur*.5f;
            bool eclat=style%4!=0;
            int fondVerre=eclat?0xffb249:0x31445a;
            Planche(x,y,z+.054f,largeur+.136f,hauteur+.139f,.144f,creux);
            Planche(x,y,z+.134f,largeur,hauteur,.032f,fondVerre,eclat?verre:0);
            Planche(x,y,z+.166f,.054f,hauteur+.03f,.059f,bois);
            Planche(x,y+.128f*hauteur,z+.17f,largeur+.04f,.054f,.057f,bois);
            if(style%3==1){
                Disque(x,y+.5f*hauteur,z+.111f,r+.073f,bois,menuiserie);
                Disque(x,y+.5f*hauteur,z+.133f,r,fondVerre,eclat?verre:0);
                Planche(x,y+.5f*hauteur+.5f*r,z+.156f,.049f,r+.054f,.059f,bois);
            }
            for(int a=-1;a<=1;a+=2){
                if(style%3==2)
                    f.Bar(P(x+a*r,y-.47f*hauteur,z+.166f),P(x,y+.116f*hauteur,z+.166f),.031f,bois);
                Planche(x+a*(r+.027f),y,z+.126f,.063f,hauteur+.078f,.123f,bois);
                if(!battants)continue;
                float u=x+a*(r+.183f);
                Planche(u,y,z+.065f,.211f,hauteur,.138f,volet);
                for(int b=-1;b<=1;b+=2)
                    Planche(u-a*.011f,y+b*.322f*hauteur,z+.143f,.227f,.048f,.04f,fer,Or);
            }
            Planche(x,y+.5f*hauteur+.032f,z+.129f,largeur+.209f,.093f,.177f,bois);
            Planche(x,y-.5f*hauteur-.054f,z+.121f,largeur+.245f,.117f,.312f,miel);
        }

        // Murs continus sous les colombages, avec soubassement et étage en saillie.
        Planche(0,bande*.5f,fond*.5f,2*demi,bande,-fond,haut?0xeac292:mur,haut?chaux:enduit);
        Planche(0,.44f,.037f,3.81f,.329f,.156f,0xb39c83,Pierre);
        if(haut)Planche(0,(h+bande)*.5f,(fond+avant)*.5f,3.815f,h-bande,
                        avant-fond,mur,enduit);
        Planche(0,bande,.087f+avant*.48f,3.897f,.183f,avant+.211f,bois);
        if(haut){
            Planche(0,bande+.09f,avant+.113f,3.909f,.036f,.127f,miel);
            Planche(0,h-.054f,avant+.046f,3.862f,.15f,.147f,bois);
        }
        for(int a=-1;a<=1;a+=2){
            Planche(a*1.811f,(bande+sol)*.5f,.042f,.148f,bande-sol,.146f,bois);
            for(int b=0;b<3;b++)
                Planche(a*1.779f,.45f+b*.279f,.102f,.267f,.267f,.236f,
                        b==1?0xd7bd9b:0xc8a780,Pierre);
            if(haut){
                Planche(a*1.802f,(bande+h)*.5f,avant+.066f,.156f,h-bande,.18f,bois);
                f.Bar(P(a*1.788f,bande-.448f,.054f),P(a*1.788f,bande-.067f,.432f),.111f,bois);
                f.Bar(P(a*1.773f,h-.618f,avant+.036f),P(a*1.25f,h-.085f,avant+.036f),.093f,bois);
            }
        }

        // La porte et sa petite imposte sont indépendantes de la devanture.
        float porte=sens*1.092f,linteau=1.854f;
        Planche(porte,1.078f,.075f,1.073f,1.563f,.164f,creux);
        Disque(porte,linteau,.148f,.461f,0xffae51,verre);
        Cintre(f,P(porte,linteau,.005f),.45f,.156f,.247f,true);
        for(int a=-1;a<=1;a+=2){
            for(int b=0;b<5;b++)
                Planche(porte+a*.529f,.456f+b*.31f,.13f,.167f,.303f,.272f,
                        (b+n)%3==0?0xe9cdab:0xd6ae8b,Pierre);
            f.Bar(P(porte,linteau,.165f),P(porte+a*.314f,linteau+.321f,.165f),.044f,bois);
        }
        for(int b=-2;b<=2;b++)
            Planche(porte+.175f*b,1.097f,.157f,.17f,1.53f,.082f,
                    T(n%3==0?0x285662:0x99522d,.97f+.111f*Sin(b*8+n)),20);
        Planche(porte,linteau,.196f,.942f,.109f,.133f,bois);
        Planche(porte,linteau+.228f,.171f,.036f,.446f,.055f,bois);
        for(int b=0;b<2;b++)Planche(porte,.632f+.855f*b,.211f,.879f,.067f,.038f,fer,Or);
        f.Ball(P(porte-.26f*sens,1.11f,.232f),V.one*.061f,Miel,Or,7);
        f.Bloc(P(porte,.362f,.357f),P(1.14f,.136f,.641f),.042f,0xcdaf8a);

        float vitrine=-.65f*sens;
        if(vente){
            Planche(vitrine,1.517f,.042f,1.944f,1.404f,.119f,creux);
            for(int b=-2;b<=2;b++){
                float x=vitrine+b*.334f;
                Planche(x,1.536f,.109f,.293f,.903f,.042f,
                        (n+b)%3==0?0xdf792e:0xffbe5d,verre);
                Planche(x,1.067f,.353f,.322f,.177f,.28f,b%2==0?0xdd761e:0x88a33d,Feuille);
            }
            Planche(vitrine,.625f,.25f,1.831f,.652f,.526f,bois);
            Planche(vitrine,.944f,.275f,1.951f,.092f,.605f,miel);
            for(int b=0;b<9;b++){
                float x=vitrine+(b-4)*.233f;
                int toile=b%2==0?(n==1?0xd59026:n==5?0x227d84:Rouge):Blanc;
                f.Box(P(x,2.299f,.518f),P(.233f,.047f,1.182f),toile,Toile,R(17));
                Planche(x,2.067f,1.075f,.232f,.159f,.045f,toile,Toile);
                f.Tri(P(x-.116f,1.995f,1.075f),P(x+.116f,1.995f,1.075f),
                      P(x,1.922f,1.094f),toile,Toile,V.forward);
            }
            for(int a=-1;a<=1;a+=2)
                f.Bar(P(vitrine+a*.952f,1.64f,.071f),P(vitrine+a*.952f,2.105f,1.056f),.065f,bois);
        }else{
            Baie(vitrine,1.603f,0,1.106f,1.114f,n%2==0?1:2,true);
            Fleurs(vitrine,.947f,.247f,1.263f,n);
        }
        if(haut){
            int nombre=h>5.16f&&n%2==0?3:2;
            float taille=Min(1.333f,(h-bande)*.599f);
            float milieu=(bande+h)*.5f-.053f;
            for(int b=0;b<nombre;b++){
                float x=(b-(nombre-1)*.5f)*(nombre==2?1.76f:1.061f);
                int style=n+b;
                if(style%3==1&&h-milieu-taille*.5f<.516f)style++;
                Baie(x,milieu,avant,nombre==3?.608f:.773f,taille,style,nombre==2);
                if(!balcon&&(n+b)%3!=0)
                    Fleurs(x,milieu-taille*.5f-.142f,avant+.288f,.958f,n+b);
            }
            if(nombre==2)Planche(0,(h+bande)*.5f,avant+.032f,.128f,h-bande,.148f,bois);
            if(balcon){
                Planche(0,bande+.025f,.611f,3.15f,.102f,.708f,miel);
                Planche(0,bande+.513f,.909f,3.121f,.078f,.094f,bois);
                for(int a=-4;a<=4;a++)Planche(.378f*a,bande+.264f,.905f,.05f,.493f,.064f,bois);
                for(int a=-1;a<=1;a+=2){
                    Planche(a*1.512f,bande+.517f,.637f,.066f,.076f,.606f,bois);
                    f.Bar(P(a*1.443f,bande-.46f,.046f),P(a*1.443f,bande,.894f),.103f,bois);
                    Fleurs(a*.737f,bande+.491f,1.006f,.948f,a+n);
                }
            }
        }

        // Les deux joues sont fermées, y compris sur les toits parallèles à la rue.
        float centreZ=(fond+avant)*.5f;
        float demiBase=pignon?demi:(avant-fond)*.5f;
        float pente=fleche/demiBase;
        V axe=pignon?V.forward:V.right;
        V travers=pignon?V.right:V.forward;
        V ligne=P(0,h,centreZ);
        float moitie=pignon?(avant-fond)*.5f:demi;
        for(int a=-1;a<=1;a+=2){
            V pied=ligne+axe*(moitie*a);
            f.Tri(pied-travers*demiBase,pied+travers*demiBase,pied+V.up*fleche,mur,enduit,axe*a);
            if(pignon){
                f.Bar(P(0,faite,.314f+avant),P(a*2.017f,h-.096f,.314f+avant),.161f,bois);
                f.Bar(P(a*.375f,h+.008f,.045f+avant),P(a*1.077f,h+.456f,.045f+avant),.116f,bois);
            }
            float longueur=demiBase+(pignon?.131f:.392f);
            float pas=longueur/8;
            V descente=travers*a-V.up*pente;
            V crete=ligne+V.up*(fleche+.054f);
            float largeur=moitie*2+(pignon?.867f:.157f);
            var rotation=pignon?R(0,0,-a*Atan(pente)*Rad2Deg):R(a*Atan(pente)*Rad2Deg);
            V taille=pignon?P(longueur,.112f,largeur):P(largeur,.112f,longueur);
            if(pignon)taille.x*=Sqrt(1+pente*pente);
            else taille.z*=Sqrt(1+pente*pente);
            f.Box(crete+descente*(longueur*.5f),taille,0x712e23,Bois,rotation);
            for(int rang=0;rang<8;rang++){
                V bord=crete+descente*(pas*(rang+.5f))+V.up*.094f;
                float l=pas*Sqrt(1+pente*pente)+.071f;
                f.Box(bord,pignon?P(l,.078f,largeur+.028f):P(largeur+.028f,.078f,l),
                      T(terre,1+.124f*Sin(rang*4.3f+n*1.72f)),tuile,
                      pignon?R(0,0,-a*(Atan(pente)*Rad2Deg-8)):R(a*(Atan(pente)*Rad2Deg-8)));
            }
        }
        V sommet=ligne+V.up*(fleche+.204f);
        f.Rod(sommet-axe*(moitie+(pignon?.457f:.093f)),sommet+axe*(moitie+(pignon?.457f:.093f)),.121f,.132f,terre,tuile,8);
        if(pignon){
            float centre=h+fleche*.345f;
            Planche(0,h+.023f,avant+.092f,3.781f,.149f,.209f,bois);
            Planche(0,h+fleche*.518f,avant+.038f,.126f,fleche,.125f,bois);
            Disque(0,centre,avant+.136f,.409f,bois,menuiserie);
            Disque(0,centre,avant+.178f,.299f,0xffbe54,verre);
            Planche(0,centre,avant+.217f,.602f,.043f,.064f,bois);
            Planche(0,centre,avant+.215f,.044f,.617f,.064f,bois);
        }
        if(!haut&&pignon){
            // Les sablières portent une galerie fleurie ou un petit pennon de guilde.
            for(int a=-1;a<=1;a+=2){
                f.Bar(P(a*1.785f,h-.86f,.068f),P(a*1.131f,h-.081f,.068f),.099f,bois);
                Fleurs(a*1.117f,h-.207f,.171f,.989f,n+a+2);
                for(int k=0;k<3;k++){
                    float x=a*(.84f+k*.29f);
                    Liane(f,P(x,h-.11f,.313f),n*2.39f+k,4+(n+2*k)%5,1.67f);
                }
            }
            if(h>3.61f){
                Planche(0,h-.16f,.195f,1.021f,.07f,.077f,miel);
                int tissu=j==1?Rouge:j==0?Bleu:0x8b2347;
                float bas=h-.903f;
                Planche(0,h-.536f,.193f,.784f,.751f,.041f,tissu,Toile);
                f.Tri(P(-.392f,bas,.204f),P(.392f,bas,.204f),P(0,bas-.223f,.236f),tissu,Toile,V.forward);
                for(int a=-1;a<=1;a+=2)Planche(a*.353f,h-.539f,.22f,.019f,.751f,.016f,Miel,Or);
                Embleme(f,P(0,h-.587f,.235f),.556f,Blanc);
            }
        }
        if(n%4!=0){
            float x=n%2==0?1.145f:-1.035f;
            float z=pignon?-1.914f:-2.852f;
            Planche(x,faite-.439f,z,.431f,1.755f,.503f,0xe4bb88,chaux);
            Planche(x,faite+.403f,z,.592f,.169f,.612f,terre,tuile);
            Planche(x,faite+.498f,z,.37f,.044f,.414f,creux,Pierre);
        }
    }
 }
}
