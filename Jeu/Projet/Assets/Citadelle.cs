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

    // Les fenêtres se lisent depuis le quai. Leur encadrement et leur retrait sont en volume.
    static void BaieDuGuet(Forme f,V centre,float azimut,float largeur,float hauteur,bool doree){
        var q=R(0,azimut);
        V axe=q*V.forward,tr=q*V.right,haut=V.up;
        V B(float u,float v,float z=0)=>centre+tr*u+haut*v+axe*z;
        const int chaux=0xffe4bf;
        int nuit=doree?0x7b3c2c:0x33273a;
        float r=largeur*.5f,h=hauteur-r,e=.064f+largeur*.065f;
        f.Face(B(-r,0),B(r,0),B(r,h),B(-r,h),nuit,0,axe);
        for(int s=-1;s<=1;s+=2){
            f.Box(B((r+e*.45f)*s,h*.5f,-.012f),P(e,h,.147f),chaux,TailleHaute,q);
            f.Box(B((r+e*.45f)*s,h,.009f),P(e*1.54f,.073f,.203f),0xe2af7e,TailleHaute,q);
        }
        V A(int i,float rad,float z=0){
            float a=i*PI/6;
            return B(rad*Cos(a),h+rad*Sin(a),z);
        }
        for(int j=0;j<6;j++){
            float t=(j==2||j==3)?.11f:.072f;
            f.Tri(B(0,h),A(j,r),A(j+1,r),nuit,0,axe);
            f.Face(A(j,r,t),A(j,r+e,t),A(j+1,r+e,t),A(j+1,r,t),j%2==1?chaux:0xebc39a,TailleHaute,axe);
            f.Face(A(j,r),A(j,r,t),A(j+1,r,t),A(j+1,r),0x905444,0);
            f.Face(A(j,r+e,t),A(j,r+e,-.054f),A(j+1,r+e,-.054f),A(j+1,r+e,t),0xc4936f,TailleHaute);
        }
        f.Box(B(0,-.042f,.039f),P(largeur+.305f,.104f,.243f),0xf4c490,TailleHaute,q);
        f.Box(B(0,-.113f,.016f),P(largeur+.15f,.054f,.168f),0x875844,TailleHaute,q);
        if(doree){
            f.Box(B(0,.411f*h,.009f),P(largeur*.715f,h*.604f,.025f),0xe69c3c,Lumiere,q);
            f.Box(B(0,.466f*h,.026f),P(.042f,h*.933f,.051f),0x70422d,Bois,q);
        }
    }

    // Pointe en deux langues. La bande dorée suit les plis du drap.
    static void Oriflamme(Forme f,V sommet,int k,float taille){
        const int or=0xf2b447;
        V H=V.up*taille;
        f.Rod(sommet-H*.08f,sommet+H*.877f,.032f*taille,.023f*taille,0x5d352a,Bois,8);
        f.Ball(sommet+H*.059f,P(.107f,.125f,.107f)*taille,or,Or,8);
        f.Ball(sommet+H*.852f,V.one*.071f*taille,or,Or,8);
        f.Rod(sommet+H*.89f,sommet+H*1.047f,.039f*taille,.003f,or,Or,6);
        V Drap(float t,float v){
            float y=.781f+.102f*Sin(5.41f*t+.79f*k)-.062f*t-(.398f-.106f*t)*v;
            float x=1.369f*t-.372f*Pow(t,5)*(1-Abs(2*v-1));
            return sommet+P(x,y,.161f*Sin(6.2f*t+k)*t)*taille;
        }
        for(int j=0;j<8;j++){
            float u=j/8f,v=(j+1)/8f;
            int c=T(0xce2b33,.982f+.133f*Cos(j*1.67f+k));
            void Pli(float a,float b,int ton)=>f.Face(Drap(u,a),Drap(v,a),Drap(v,b),Drap(u,b),ton,Toile,V.back);
            Pli(0,.089f,0xf5a64a);Pli(.089f,.5f,c);Pli(.5f,1,T(c,.911f));
        }
    }

    static void BanniereDuGuet(Forme f,float r,float h,float a,float l){
        V axial=R(0,a)*V.forward,largeur=R(0,a)*V.right;
        V D(float x,float y,float z=0)=>axial*(r+.135f+z)+largeur*(x*l)+V.up*(h+y*l);
        f.Rod(D(-.644f,.02f),D(.644f,.02f),.041f,.041f,0x723e2c,Bois,8);
        for(int s=-1;s<=1;s+=2){
            f.Ball(D(s*.649f,.02f),V.one*.068f,Miel,Or,7);
            f.Bar(D(s*.446f,.031f,-.245f),D(s*.446f,.031f),.064f,0x744431);
        }
        void Fanion(float w,float y,float av,int ton){
            f.Face(D(-w,0,av),D(-w,y,av),D(w,y,av),D(w,0,av),ton,Toile,axial);
            f.Tri(D(w,y,av),D(-w,y,av),D(0,y-.366f,av),ton,Toile,axial);
        }
        Fanion(.526f,-1.391f,0,0xe6a144);
        Fanion(.458f,-1.285f,.019f,0xb5192e);
        Ecusson(f,(x,y)=>D(x*.707f,-.69f+y*.707f,.041f),0xffe299,axial,0);
    }

    // Le rayon se resserre au-dessus de l'égout. Le bord épaissi des rangs
    // donne des bandes d'ombre irrégulières, visibles même au-dessus du marché.
    void ToitureDuGuet(Forme f,int k,float niveau,float rayon,float fleche,int ton,int rangs){
        int n=k==3?24:20;
        float Rayon(float t)=>.042f+rayon*(.872f*Pow(1-t,1.18f)+.128f*Pow(1-t,7f));
        V Pente(float t,float a,float r,float dy=0)=>P(Sin(a)*r,niveau+fleche*t+dy,Cos(a)*r);
        f.Band(P(0,niveau-.061f,0),rayon*.959f,.162f,0x57362f,Bois,n);
        for(int j=0;j<rangs;j++){
            float u=j/(float)rangs,v=(j+1f)/rangs;
            float bas=Rayon(u),haut=Rayon(v);
            float ep=(.059f-.036f*u)*(j==0?1.56f:1f);
            float defaut=.017f*(1-u);
            float av=.036f*(1-u);
            if(k==3&&(j==2||j==13))
                f.Band(V.up*(niveau+fleche*u-.036f),bas+.03f,.063f,0xc4863b,Or,24);
            V Bord(int i,int s){
                float a=(i%n+.5f*(j&1))*2*PI/n;
                float dent=defaut*Sin(11*a+j*1.58f+k);
                if(s==0)return Pente(u,a,bas-.071f*(1-u),-ep+dent);
                if(s==1)return Pente(u,a,bas+dent,-ep*.62f+dent);
                if(s==2)return Pente(u,a,bas+dent,dent);
                return Pente(v,a,haut-av,.012f);
            }
            for(int i=0;i<n;i++){
                float d=1+.069f*Sin(i*6.97f+j*2.18f+k)+.056f*Cos(j*2.74f);
                int terre=T(ton,d);
                V a=Bord(i,0),b=Bord(i+1,0),c=Bord(i,1),e=Bord(i+1,1),p=Bord(i,2),q=Bord(i+1,2);
                f.Face(a,b,e,c,T(terre,.592f),Ecaille);
                f.Face(c,e,q,p,T(terre,j==0?.919f:.815f),Ecaille);
                f.Face(p,q,Bord(i+1,3),Bord(i,3),terre,Ecaille);
            }
#if PORT_ESSAI
            assises++;
#endif
        }
        // Petites lucarnes saillantes sous la flèche d'ardoise.
        if(k==3){
            for(int j=0;j<5;j++){
                float az=72*j+16;
                var q=R(0,az);
                V av=q*V.forward,lat=q*V.right;
                V pied=V.up*(niveau+.212f)+av*(Rayon(.106f)+.086f);
                f.Box(pied+V.up*.212f-av*.343f,P(.413f,.514f,.736f),0xe9c295,TailleHaute,q);
                f.Box(pied+V.up*.204f+av*.039f,P(.213f,.329f,.041f),0x55312b,0,q);
                f.Box(pied+V.up*.189f+av*.064f,P(.086f,.277f,.022f),0xffb757,Lumiere,q);
                f.Tri(pied-lat*.225f+V.up*.45f+av*.028f,pied+lat*.225f+V.up*.45f+av*.028f,
                      pied+V.up*.692f+av*.033f,0xf4cb93,TailleHaute,av);
                for(int d=-1;d<=1;d+=2)
                    f.Box(pied+V.up*.571f+lat*(.152f*d)-av*.327f,P(.438f,.072f,.948f),
                          0xb54128,Ecaille,q*R(0,0,-42*d));
            }
        }
        V sommet=V.up*(niveau+fleche);
        f.Rod(sommet-V.up*.274f,sommet+V.up*.052f,.126f,.048f,Miel,Or,10);
        f.Band(sommet-V.up*.212f,.129f,.047f,0x79472b,Or,10);
        if(k==3||k==4||k==1)Oriflamme(f,sommet,k,k==3?1.135f:.849f);
        else f.Ball(sommet+V.up*.081f,V.one*.093f,Miel,Or,8);
    }

    void TourDuPort(Forme f,int k,float h,float r,float fleche,int teinte){
        bool maitresse=k==3, guet=k==2;
        int pierre=k%2==0?0xf5daba:0xffe6c6;
        int ombre=0xb38673,oeil=maitresse?10:8,n=oeil*2;
        float corniche=h-(guet?.12f:.284f);
        float encorbellement=corniche-(maitresse?2.109f:guet?.372f:1.636f);
        float ventre=r*(maitresse?1.19f:1.138f);
        V H(float y)=>V.up*y;
        f.Rod(V.zero,H(encorbellement),r*1.169f,r,pierre,TailleHaute,n);
        f.Band(H(encorbellement-.617f),r+.067f,.114f,0xddad87,TailleHaute,n);
        f.Band(H(encorbellement-.46f),r+.051f,.103f,ombre,TailleHaute,n);
        f.Rod(H(encorbellement-.384f),H(encorbellement),r-.005f,ventre,0xe2b78e,TailleHaute,n);
        for(int j=0;j<n;j++){
            float a=j*360f/n;
            V u=R(0,a)*V.forward;
            f.Box(u*(r+.032f)+H(encorbellement-.328f),P(.16f,.542f,.194f),pierre,TailleHaute,R(0,a));
            f.Box(u*(ventre-.035f)+H(encorbellement-.148f),P(.21f,.206f,.241f),0xffdbab,TailleHaute,R(0,a));
        }
        f.Band(H(encorbellement+.006f),ventre+.076f,.159f,0xe9bb8e,TailleHaute,n);
        f.Band(H(encorbellement+.112f),ventre+.097f,.061f,0xffe5bf,TailleHaute,n);
        f.Band(H((encorbellement+corniche)*.5f),ventre,corniche-encorbellement,pierre,TailleHaute,n);
        f.Band(H(corniche-.096f),ventre+.074f,.138f,0xbc8664,TailleHaute,n);
        f.Band(H(corniche+.036f),ventre+.113f,.165f,0xffe2b3,TailleHaute,n);
        if(guet){
            for(int j=0;j<12;j++){
                float a=j*30f;
                V p=R(0,a)*V.forward*(ventre-.054f)+H(corniche+.301f);
                f.Box(p,P(.334f,.493f,.296f),pierre,TailleHaute,R(0,a));
                f.Box(p+H(.223f),P(.397f,.099f,.354f),0xfac998,TailleHaute,R(0,a));
            }
        }else{
            for(int j=0;j<oeil;j++){
                float a=(j+.18f)*360/oeil;
                var dir=R(0,a)*V.forward;
                BaieDuGuet(f,H(encorbellement+(maitresse?.459f:.38f))+dir*(ventre+.012f),a,
                    maitresse?.478f:r*.34f,maitresse?1.223f:.927f,(j+2*k)%5==1);
                f.Box(dir*(ventre+.019f)+H(corniche-.285f),P(.133f,.15f,.122f),0xb5886d,TailleHaute,R(0,a));
            }
            f.Band(H(h-.107f),ventre+.074f,.224f,0x6c3a26,Bois,n);
            ToitureDuGuet(f,k,h,ventre*(maitresse?1.211f:1.238f),fleche,teinte,maitresse?19:k==4?14:k==1?13:11);
        }
        for(int j=0;j<5;j++)Lancette(f,r+.051f,encorbellement-1.53f,18+72*j,0xe4b793);
        if(k==4||k==5){
            // Le parapet et son larmier marquent le changement d'étage.
            float y=encorbellement-.815f;
            f.Rod(H(y-.264f),H(y),r+.091f,ventre+.172f,0xd9a481,TailleHaute,n);
            f.Band(H(y+.041f),ventre+.189f,.137f,0xffdcb2,TailleHaute,n);
            for(int i=0;i<14;i++){
                float a=(i+.175f)*360/14;
                V po=R(0,a)*V.forward*(ventre+.034f)+H(y+.238f);
                f.Box(po,P(.254f,.284f,.234f),pierre,TailleHaute,R(0,a));
                f.Box(po+H(.136f),P(.288f,.044f,.266f),0xffdbb2,TailleHaute,R(0,a));
            }
        }
        if(k==1||k==4||k==3)BanniereDuGuet(f,r,encorbellement-(k==4?1.121f:.607f),k==3?-14f:-22f,maitresse?.879f:.608f);
#if PORT_ESSAI
        tours++;
#endif
    }

    // Le beffroi est en contrebas de la porte haute, sur la terrasse des arcades.
    void BeffroiDuPort(Forme f,float h){
        const int chaux=0xffe8cc,tenon=0x975134;
        float sol=h-2.415f;
        V Y(float x)=>V.up*x;
        f.Box(Y((h-.9f)*.5f),P(.805f,h-.9f,.805f),chaux,TailleHaute);
        f.Box(Y(h-1.103f),P(.898f,.178f,.898f),tenon,TailleHaute);
        f.Box(Y(h-.973f),P(1.02f,.124f,1.02f),0xf0bc8d,TailleHaute);
        for(int i=0;i<4;i++){
            float a=90*i;V n=R(0,a)*V.forward;
            BaieDuGuet(f,n*.421f+Y(h-2.12f),a,.248f,.612f,false);
            V q=Y(h-.49f)+n*.335f+(R(0,a)*V.right)*.335f;
            f.Box(q,P(.131f,.878f,.131f),chaux,TailleHaute);
            f.Box(q+Y(.322f),P(.22f,.094f,.22f),0xe1b990,TailleHaute);
        }
        f.Rod(Y(h-.661f),Y(h-.562f),.247f,.17f,Miel,Or,12);
        f.Rod(Y(h-.563f),Y(h-.21f),.168f,.091f,0xc67423,Or,12);
        f.Ball(Y(h-.698f),V.one*.083f,0x733522,Or,8);
        f.Box(Y(h-.105f),P(.967f,.137f,.967f),tenon,Bois);
        ToitureDuGuet(f,6,h,.703f,1.039f,0xd65b27,8);
        // Les deux ailes sont assez basses pour laisser voir la cloche à travers les baies.
        for(int s=-1;s<=1;s+=2){
            float w=s<0?1.876f:1.516f, x=s*(.361f+w*.5f);
            f.Box(P(x,sol*.5f,0),P(w,sol+.142f,.933f),chaux,TailleHaute);
            f.Box(P(x,sol-.122f,0),P(w+.082f,.186f,1.051f),0xd09468,TailleHaute);
            for(int j=0;j<3;j++){
                float xx=x+(j-1)*w/3;
                BaieDuGuet(f,P(xx,sol-1.092f,.472f),0,.278f,.728f,j==1);
            }
            for(int j=-1;j<=1;j+=2){
                f.Box(P(x,sol+.17f,j*.305f),P(w+.137f,.121f,.84f),s<0?0xd05128:0xde6822,Ecaille,R(j*32));
                f.Tri(P(x+s*w*.5f,sol,-.523f),P(x+s*w*.5f,sol,.523f),P(x+s*w*.5f,sol+.398f,0),chaux,TailleHaute,V.right*s);
            }
            f.Bar(P(x-w*.5f,sol+.384f,0),P(x+w*.5f,sol+.384f,0),.109f,0xb54b29,Ecaille);
        }
#if PORT_ESSAI
        tours++;
#endif
    }

    // Le donjon reste en retrait. La courtine de devant relie les deux tours de la porte.
    void Citadelle(Forme f){
        SalleHaute(f);
        SocleDuGuet(f);
        V[] p={
            P(-16.69f,10.14f,29.43f),P(-14.174f,11.381f,26.186f),P(-16.86f,10.06f,32.43f),
            P(-13.356f,14.57f,31.66f),P(-9.143f,12.427f,26.78f),P(-5.495f,12.467f,29.34f),
            P(-4.117f,7.515f,24.271f)};
        float[] r={.668f,.942f,.914f,1.281f,1.064f,.753f,.582f};
        float[] hauteur={2.317f,2.415f,0,3.565f,2.438f,1.873f,1.11f};
        int[] couleur={0x375679,0xab452d,0,0x2b5275,0xb94327,0xbd5428,0xdd5e20};
        for(int i=0;i<p.Length;i++){
            f.Repere(P(p[i].x,0,p[i].z),180);
            if(i==6)BeffroiDuPort(f,p[i].y);
            else TourDuPort(f,i,p[i].y,r[i],hauteur[i],couleur[i]);
        }
        int[] chemin={2,0,1,4,3,5,6};
        float[] altitude={8.775f,8.983f,9.974f,10.322f,9.78f,6.714f};
        for(int i=0;i<chemin.Length-1;i++){
            int x=chemin[i],y=chemin[i+1];
            V a=p[x],b=p[y];a.y=b.y=0;
            float h=altitude[i],largeur=V.Distance(a,b);
            V d=b-a;
            f.Repere((a+b)*.5f,Atan2(-d.z,d.x)*Rad2Deg);
            f.Box(P(0,h*.5f,0),P(largeur,h,.761f),0xf3d4b1,TailleHaute);
            f.Box(P(0,h-.181f,0),P(largeur,.169f,.932f),0xd49c69,TailleHaute);
            f.Box(P(0,h-.064f,0),P(largeur,.105f,1.024f),0xffe1b4,TailleHaute);
            float libre=largeur-r[x]-r[y];
            int n=Max(1,RoundToInt(libre/.58f));
            for(int k=0;k<n;k++){
                float u=-largeur*.5f+r[x]+(k+.5f)*libre/n;
                f.Box(P(u,h+.156f,0),P(.325f,.354f,.86f),0xf8d3a8,TailleHaute);
                f.Box(P(u,h+.333f,0),P(.398f,.077f,.937f),0xffe3bd,TailleHaute);
                f.Box(P(u,h-.331f,-.384f),P(.187f,.27f,.196f),0xe0a778,TailleHaute);
            }
            if(i==2||i==4){
                for(int k=-1;k<=1;k++){
                    BaieDuGuet(f,P(k*.626f,h-1.358f,-.397f),180,.312f,.746f,k==0);
                }
            }
#if PORT_ESSAI
            courtines++;
#endif
        }
        f.Repere(V.zero);
    }


    // Deux gradins de craie forment le soubassement de l'enceinte à l'est.
    // Les aplats du rocher restent bien plus grands que les baies du château.
    static void SocleDuGuet(Forme f){
        V haut=V.up;
        void Pin(V p,float taille,int cle,bool cyprès){
            f.Rod(p-haut*.218f,p+haut*(taille*.684f),taille*.082f,taille*.032f,0x604936,Bois,6);
            int vert=cle%3==0?0x476130:cle%3==1?0x536e31:0x355637;
            if(cyprès){
                f.Ball(p+haut*taille*.601f,P(.211f,.621f,.221f)*taille,T(vert,.77f),40,7);
                f.Ball(p+haut*taille*.889f,P(.143f,.469f,.155f)*taille,vert,40,6);
            }else{
                for(int j=0;j<4;j++){
                    float a=cle*1.34f+j*2.094f;
                    V q=j==3?P(0,.773f,0):P(.277f*Cos(a),.55f+.071f*Sin(2*a),.264f*Sin(a));
                    f.Ball(p+q*taille,P(.461f,.335f,.413f)*taille,T(vert,j==3?1.29f:.856f+.214f*Cos(a)),40,7);
                }
            }
        }
        void Pilier(float x,float z,float y,float largeur,float fond,int cle,int couleur,bool arbre=false){
            const int n=9;
            V Pli(int k,int rang){
                k%=n;
                float a=(k+.21f*cle)*2*PI/n;
                float irreg=Sin(8.25f*k+cle*1.65f);
                float dx=largeur*Sin(a)*(1+.072f*irreg);
                float dz=fond*Cos(a)*(1-.086f*irreg);
                float inclinaison=.14f*Sin(cle);
                if(rang==0)return P(x+dx*1.218f-.16f,-.631f,z+dz*1.136f);
                if(rang==1)return P(x+dx*1.071f+inclinaison,y-2.19f+.337f*irreg,z+dz*1.061f);
                if(rang==2)return P(x+dx,y-.262f+.138f*irreg,z+dz);
                return P(x+dx*.91f,y+.076f*irreg,z+dz*.939f);
            }
            for(int k=0;k<n;k++){
                V a=Pli(k,0),b=Pli(k+1,0),c=Pli(k,1),d=Pli(k+1,1),e=Pli(k,2),g=Pli(k+1,2),l=Pli(k,3),m=Pli(k+1,3);
                int ton=T(couleur,.962f+.106f*Sin(cle+k*4.51f));
                f.Face(a,b,d,c,T(ton,.917f),Falaise);
                V face=V.Cross(d-c,e-c).normalized;
                V eclat=V.Lerp(c,g,.548f)+face*.056f;
                f.Tri(c,d,eclat,T(ton,.784f),Falaise,face);
                f.Tri(c,eclat,e,ton,Falaise,face);
                f.Tri(e,eclat,g,T(ton,1.078f),Falaise);
                f.Tri(eclat,d,g,T(ton,1.021f),Falaise);
                f.Face(e,g,m,l,T(ton,1.081f),Falaise,(face+haut*.068f).normalized);
                // Veines claires et ressauts dans la paroi sous la terrasse.
                if((k+cle)%3==1&&face.z<.08f){
                    V hautVeine=V.Lerp(e,g,.462f)+face*.026f;
                    V eperon=V.Lerp(c,hautVeine,.236f)+face*.119f;
                    V front=V.Lerp(c,g,.43f)+face*.138f;
                    f.Tri(e+face*.013f,front,hautVeine,T(ton,1.132f),Falaise,face);
                    f.Tri(e+face*.013f,eperon,front,T(ton,.963f),Falaise,face);
                }
                f.Face(l,m,m-haut*.123f+face*.043f,l-haut*.169f+face*.028f,k%2==1?0x63783a:0x6a8835,40,face);
                f.Tri(P(x,y+.026f,z),l,m,0x769344,40,haut);
                if((k+cle)%3==0){
                    V p=V.Lerp(l,m,.626f);
                    f.Ball(p+haut*.048f,P(.245f,.153f,.261f),0x517331,40,6);
                    V t=p+face*.18f-haut*(.436f+.234f*Sin(cle+k));
                    f.Tri(p+V.right*.139f,t,p-V.right*.128f,0x658331,40,face);
                }
            }
            if(arbre)Pin(P(x,y,z),.61f+.157f*Sin(4.221f*cle),cle,cle%4==0);
        }
        const int craie=0xbab7b5,perle=0xaeaeb9,bleu=0x939db8;
        Pilier(-7.43f,28.94f,9.311f,2.116f,2.135f,2,perle,true);
        Pilier(-5.84f,29.30f,9.854f,1.951f,2.414f,4,craie);
        Pilier(-4.293f,29.55f,10.404f,1.313f,2.619f,7,bleu,true);
        Pilier(-2.936f,29.71f,11.104f,1.321f,2.09f,3,craie);
        Pilier(-1.899f,30.84f,11.743f,1.251f,2.517f,9,perle,true);
        Pilier(-.788f,30.21f,11.83f,.892f,2.18f,10,craie,true);
        Pilier(-.023f,30.811f,11.53f,.508f,1.57f,14,craie);
        Pilier(-6.319f,26.57f,8.362f,1.16f,1.12f,8,bleu,true);
        Pilier(-5.48f,26.228f,7.873f,1.31f,1.18f,11,perle);
        Pilier(-3.892f,26.966f,8.35f,1.271f,1.017f,6,craie,true);
        Pilier(-2.748f,26.733f,8.291f,1.173f,1.268f,12,bleu);
        Pilier(-1.622f,26.951f,8.09f,1.23f,1.36f,19,craie,true);
        Pilier(-.764f,27.656f,7.72f,1.071f,1.28f,13,perle);
        Pilier(.298f,28.70f,7.3f,.86f,1.889f,1,craie,true);
        Pilier(-1.15f,27.496f,10.523f,.622f,.638f,7,perle);
        Pilier(-.606f,27.235f,8.972f,.58f,.963f,13,craie,true);
        Pilier(-4.01f,24.56f,4.236f,2.46f,1.202f,5,craie);
        Pin(P(-1.918f,8.052f,26.393f),.628f,7,false);
        Pin(P(-2.56f,8.134f,26.35f),.846f,14,false);
        Pin(P(-3.19f,8.236f,26.63f),.437f,4,true);
        Pin(P(-4.611f,9.964f,28.276f),.541f,8,false);
        Pin(P(-.311f,11.651f,29.76f),.542f,9,false);
        Pin(P(-2.58f,11.08f,29.14f),.804f,5,false);
        Pin(P(-3.626f,10.98f,29.53f),.684f,1,false);
        Pin(P(-1.182f,11.73f,29.91f),.445f,7,false);
    }

    // Le grand logis donne de la profondeur à la cour entre donjon et rempart.
    static void SalleHaute(Forme f){
        f.Repere(P(-9.698f,0,30.86f),180);
        const int pierre=0xeed0b0;
        float h=11.045f;
        f.Box(P(0,h*.5f,0),P(5.26f,h,2.721f),pierre,TailleHaute);
        f.Box(P(0,h-.087f,0),P(5.419f,.236f,2.917f),0xd58b50,TailleHaute);
        f.Box(P(0,h-1.377f,0),P(5.358f,.144f,2.818f),0xe5af84,TailleHaute);
        for(int i=-3;i<=3;i++){
            float x=i*.712f;
            BaieDuGuet(f,P(x,h-1.135f,1.374f),0,.339f,.842f,i%3==0);
        }
        for(int s=-1;s<=1;s+=2){
            f.Tri(P(s*2.627f,h,-1.36f),P(s*2.627f,h,1.36f),P(s*2.627f,h+1.143f,0),pierre,TailleHaute,V.right*s);
            for(int j=0;j<6;j++){
                float t=(j+.5f)/6;
                f.Box(P(0,h+1.247f-1.277f*t,s*1.587f*t),P(5.755f,.116f,.411f),T(0xb64d27,1+.086f*Cos(4*j)),Ecaille,R(s*32));
            }
        }
        f.Rod(P(-2.95f,h+1.26f,0),P(2.95f,h+1.26f,0),.106f,.116f,0xb3592e,Ecaille,8);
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
