using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    const int noyerMarche=0x673628,ferMarche=0x413445;

    // Les voussoirs sont des prismes évasés, joints au nu des piédroits.
    void Cintre(Forme f,V pied,float r,float e,float d,bool pierre){
        int n=pierre?13:9;
        int couleur=pierre?0xe4c3a2:0x884423;
        for(int i=0;i<n;i++){
            float a=PI*(i+.014f)/n,b=PI*(i+.986f)/n;
            float grain=pierre?Sin(f.origin.z+7*i):0;
            float rayon=r+e+(i==n/2?.069f:0)+grain*.023f;
            float z=d+(i==n/2?.039f:0)+grain*.024f;
            V Point(float t,float l)=>pied+P(l*Cos(t),l*Sin(t),z);
            V A=Point(a,r),B=Point(a,rayon),C=Point(b,rayon),D=Point(b,r);
            V v=V.back*z;
            int c=T(couleur,.922f+.037f*((i*7)%5)),m=pierre?Calcaire:Bois;
            if(pierre){
                float usure=.012f+.005f*Sin(f.origin.z-i*3);
                float aa=a+usure/r,bb=b-usure/r;
                V bord=V.forward*(usure*1.14f);
                V p=Point(aa,r+usure)+bord,q=Point(aa,rayon-usure)+bord;
                V s=Point(bb,r+usure)+bord,u=Point(bb,rayon-usure)+bord;
                c=T(c,1+.096f*grain);
                f.Face(p,q,u,s,c,m);
                f.Face(q,p,A,B,c,m);
                if(i%4==2)JointVivant(f,V.Lerp(A,B,.82f)+V.forward*.005f,f.origin.z+i,.022f);
                f.Face(u,q,B,C,T(c,1.09f),m);
                f.Face(s,u,C,D,c,m);
                f.Face(p,s,D,A,T(c,.82f),m);
            }else f.Face(A,B,C,D,c,m);
            f.Face(A,D,D+v,A+v,T(c,.73f),m);
            f.Face(C,B,B+v,C+v,c,m);
            f.Face(B,A,A+v,B+v,T(c,.82f),m);
            f.Face(D,C,C+v,D+v,T(c,.82f),m);
        }
    }
    void Porche(Forme f){
        const float r=.521f,y=1.732f;
        f.Box(P(0,y*.5f,.073f),P(1.24f,y,.15f),0x382132,Bois);
        f.Rod(P(0,y,.06f),P(0,y,.135f),r+.02f,r+.02f,0xff9a31,Imposte,26);
        Cintre(f,P(0,y,.01f),r,.255f,.414f,true);
        // Moellons entre les deux étals sous la sablière.
        for(int rang=0;rang<6;rang++){
            float niveau=1.804f+.176f*rang;
            float x=-.731f;
            for(int j=0;j<6&&x<.95f;j++){
                float fin=Min(.95f,x+.408f+.073f*Sin(rang*3+j*4+f.origin.z));
                if(j==0&&rang%2==1)fin-=.145f;
                if(fin-x>.057f){
                    float cote=x<0?-fin:x;
                    if(cote>.07f||niveau>2.392f)
                        f.Bloc(P((x+fin)*.5f,niveau,.016f),P(fin-x-.006f,.172f,.082f+.029f*Sin(j+rang*7)),.018f,
                               T(0xd7b498,1+.108f*Sin(j*3-rang+f.origin.z)),Calcaire);
                }
                x=fin;
            }
        }
        for(int j=-2;j<=2;j++){
            float angle=j*PI/6;
            f.Bar(P(0,y,.163f),P(Sin(angle)*r,y+r*Cos(angle),.163f),.044f,noyerMarche);
        }
        float phase=f.origin.z;
        int teinte=0xa4572a;
        for(int i=-3;i<=3;i++){
            float x=i*.146f;
            int c=T(teinte,1+.142f*Sin(i*13+phase));
            // Chaque lame a son propre fil, avec un biseau qui accroche la lumière.
            f.Bloc(P(x,.937f,.174f),P(.143f,1.468f,.086f+.004f*Sin(i*9)),.009f,c,ChenePorte);
            f.Bar(P(x-.063f,.233f,.215f),P(x-.063f,1.651f,.215f),.004f,T(c,1.21f),ChenePorte);
            if(i%2!=0){
                float face=.217f+.002f*Sin(i*9);
                float h=.91f+.17f*Cos(phase+5*i);
                f.Ball(P(x,h,face+.001f),P(.019f,.043f,.003f),T(c,.77f),ChenePorte,10);
                f.Ball(P(x,h,face+.005f),P(.008f,.018f,.003f),T(c,.55f),ChenePorte,9);
            }
        }
        f.Bloc(P(0,y-.024f,.218f),P(1.153f,.132f,.113f),.009f,0x864727,28);
        f.Bloc(P(0,.28f,.239f),P(1.021f,.12f,.069f),.006f,0x814125,28);
        f.Box(P(0,1.761f,.281f),P(1.006f,.028f,.034f),Chene,Bois);
        for(int j=0;j<2;j++){
            float h=.526f+j*.918f;
            // Pentures à fleurons et gonds de fer bruni.
            f.Bloc(P(-.136f,h,.235f),P(.754f,.092f,.059f),.012f,ferMarche,Or);
            f.Band(P(-.465f,h,.271f),.034f,.203f,ferMarche,Or,12);
            f.Box(P(-.514f,h,.272f),P(.072f,.065f,.046f),ferMarche,Or);
            for(int b=-1;b<=1;b+=2){
                f.Band(P(-.465f,h+b*.082f,.271f),.04f,.027f,0xbd8656,Or,8);
                f.Bar(P(.085f,h,.249f),P(.232f,h+.091f*b,.248f),.032f,ferMarche,Or);
                f.Ball(P(.23f,h+.092f*b,.254f),V.one*.029f,ferMarche,Or,7);
            }
            f.Box(P(.266f,h,.246f),P(.101f,.101f,.043f),ferMarche,Or,R(0,0,45));
            for(int b=-2;b<=2;b++)
                f.Ball(P(.159f*b-.061f,h,.269f),V.one*.023f,0xfeb54d,Or,9);
        }
        for(int i=-1;i<=1;i+=2){
            f.Bloc(P(i*.516f,.937f,.183f),P(.038f,1.484f,.16f),.008f,0x64391f,ChenePorte);
            f.Box(P(i*.625f,.927f,.193f),P(.205f,1.446f,.366f),0x8b765f,Calcaire);
            float bas=0;
            for(int j=0;j<6;j++){
                float haut=j==5?1.62f:(j+1)*.269f+.036f*Sin(j*4+phase+i);
                float a=.141f+.013f*Cos(phase+4.4f*j-i);
                float d=.439f+.023f*Sin(2.3f*j-phase+i);
                PierreUse(f,P(i*(.507f+a),(haut+bas)*.5f,d*.5f-.011f),P(a*2,haut-bas-.007f,d),
                      .028f,T(0xe3c5a1,.936f+.091f*Sin(j*4+i+phase)),phase+i*7+j*3);
                if((j==1||j==3||j==5)&&!(j==1&&i==1))
                    JointVivant(f,P(i*(.656f+.071f*Cos(j)),bas,d-.015f),phase+j,.041f);
                bas=haut;
            }
            PierreUse(f,P(i*.649f,y-.049f,.21f),P(.344f,.129f,.511f),.021f,0xefd8bb,phase+i);
            PierreUse(f,P(i*.651f,.133f,.237f),P(.342f,.262f,.538f),.026f,0xb19b87,phase-i);
            for(int j=0;j<3;j++){
                V pied=P(i*(.523f+j*.052f),0,.551f+.137f*j);
                f.Ball(pied,P(.097f,.024f,.121f),0x576028,Feuille,6);
                for(int k=0;k<13;k++){
                    float a=k*2.4f;
                    V bout=pied+P(.092f*Cos(a),.113f+.043f*Sin(k*.94f+j),.106f*Sin(a));
                    V milieu=V.Lerp(pied,bout,.58f)+V.up*.039f;
                    V aile=P(-.012f*Sin(a),0,.012f*Cos(a));
                    V n=P(-Cos(a),.82f,-Sin(a)).normalized;
                    f.Face(pied-aile*.45f,pied+aile*.45f,milieu+aile,milieu-aile,0x486928,Feuille,n);
                    f.Tri(milieu-aile,milieu+aile,bout,k%3==0?0xa2b832:0x52742a,Feuille,V.up);
                }
            }
        }
        PierreUse(f,P(0,.048f,.58f),P(1.196f,.134f,1.146f),.033f,0xc6ab90,phase*.82f);
        PierreUse(f,P(0,.164f,.423f),P(.963f,.118f,.726f),.033f,0xd8b891,phase*.91f);
        Jardinet(f,P(.473f,.218f,.339f),.765f,.835f);
        Jardinet(f,P(-.493f,.113f,.722f),1.032f,2.7f);
        Jardinet(f,P(.537f,.112f,.819f),.654f,1.24f);
        Jardinet(f,P(-.142f,.114f,.788f),.433f,.421f);
        Jardinet(f,P(.438f,.114f,.782f),.366f,1.11f);
        Jardinet(f,P(-.534f,.003f,1.139f),.863f,3.01f);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<3;j++){
                float angle=.32f+j*.384f;
                V moellon=P(s*.729f*Cos(angle),y+.729f*Sin(angle),.394f);
                LierreHalle(f,moellon,4,.527f);
            }
            for(int j=0;j<4;j++){
                V pied=P(.561f*s+.019f*Sin(j*6),.09f,.761f+.038f*j);
                V fleur=pied+P(.057f*Cos(j*13),.112f+.041f*Sin(j*5+s),.056f*Sin(j));
                f.Rod(pied,fleur,.004f,.002f,0x647722,Feuille,4,false);
                for(int k=0;k<5;k++){
                    V bout=fleur+P(.009f*Cos(k*1.257f),.009f*Sin(k*1.257f),0);
                    f.Ball(bout,V.one*.007f,0xfff3c7,Feuille,5);
                }
            }
        }
        // Rosace de laiton et anneau du heurtoir.
        f.Rod(P(.246f,.994f,.209f),P(.246f,.994f,.245f),.104f,.089f,ferMarche,Or,8);
        f.Rod(P(.246f,.994f,.241f),P(.246f,.994f,.268f),.079f,.044f,0xb87b37,Or,8);
        V centre=P(.246f,.891f,.312f);
        f.Ball(centre+P(0,.101f,-.024f),V.one*.052f,Miel,Or,22);
        f.Marteau(centre,.103f,.0175f,0xffbb43);
        f.Marteau(P(.246f,.994f,.244f),.079f,.0057f,0xa47038);
        for(int s=-1;s<=1;s+=2)
            f.Rod(centre+P(.017f*s,-.103f,0),centre+P(.024f*s,-.102f,0),.022f,.022f,0xcf9143,Or,16);
        f.Rod(centre+P(-.017f,-.103f,0),centre+P(.017f,-.103f,0),.025f,.025f,0xfec05b,Or,16);
        f.Bar(P(0,3.057f,.237f),P(0,3.057f,1.326f),.134f,noyerMarche);
        f.Bar(P(0,2.62f,.073f),P(0,3.063f,.783f),.108f,Acajou);
        Lanterne(f,P(0,2.337f,1.221f),1.14f);
        f.Band(P(0,2.972f,1.221f),.023f,.063f,ferMarche,Or,10);
        f.Band(P(0,2.985f,1.221f),.048f,.023f,ferMarche,Or,12);
        f.Band(P(0,2.956f,1.221f),.034f,.016f,Miel,Or,12);
    }

    const int Ceramique=17,Piment=18,Ail=19,ChenePorte=20,Calcaire=21,Imposte=22;
    void Cruche(Forme f,V p,int genre){
        bool azur=genre==0||genre==3,ocre=genre==1||genre==5;
        int terre=azur?0x147988:ocre?0xe6bb88:genre==4?0x285690:0xbd5332;
        int creme=ocre?0x304c78:0xfdd69f;
        float h=genre==0?.409f:genre==1?.264f:genre==2?.348f:genre==3?.391f:genre==4?.236f:genre==5?.201f:.298f;
        float r=genre==0?.119f:genre==4||genre==5?.094f:.112f;
        float col=genre==3?.344f:genre==1?.64f:.482f;
        V origine=f.origin;
        f.origin+=f.axes*p;
        (float,float,float,float) Section(float t,float l)=>(h*t,r*l,r*l,0f);
        int n=Abs(origine.z)<10?36:16;
        f.Loft(terre,Ceramique,n,Section(.022f,.642f),Section(.047f,.675f),Section(.089f,.719f),
            Section(.23f,.883f),Section(.354f,.972f),Section(.46f,1),Section(.602f,1),
            Section(.694f,.936f),Section(.755f,.824f),Section(.833f,col+.054f),
            Section(.867f,col),Section(.955f,col));
        // Le pied fermé repose sur le bois. Le bouchon entre dans la bague du col.
        f.Rod(V.zero,V.up*(.041f*h),r*.619f,r*.664f,T(terre,.75f),Ceramique,n);
        f.Rod(V.up*(.951f*h),V.up*(.966f*h),r*col,r*(col+.103f),terre,Ceramique,n);
        f.Rod(V.up*(.966f*h),V.up*h,r*(col+.103f),r*(col+.087f),T(terre,.91f),Ceramique,n);
        f.Rod(V.up*(h-.004f),V.up*(h+.029f),r*(col-.043f),r*(col+.047f),0xc58548,Bois,20);
        f.Rod(V.up*(h+.029f),V.up*(h+.031f),r*(col+.047f),r*(col+.024f),0xe4ad69,Bois,20);

        // Bandes d'engobe et chevrons épousent le ventre cylindrique.
        for(int a=-1;a<=1;a+=2)
            f.Band(V.up*((.531f+a*.064f)*h),r+.0019f,.007f,creme,Ceramique,n);
        if(genre==3||genre==4)f.Band(V.up*(.53f*h),r+.0014f,.085f*h,creme,Ceramique,n);
        else for(int i=0;i<n;i++){
            V Motif(int j,float y){
                float a=2*PI*j/n;
                return P((r+.002f)*Sin(a),(.53f+y)*h,(r+.002f)*Cos(a));
            }
            float b=i%2==0?.046f:-.046f;
            f.Face(Motif(i,b-.012f),Motif(i+1,-b-.012f),Motif(i+1,-b+.012f),Motif(i,b+.012f),creme,Ceramique);
        }
        if(genre==0||genre==2||genre==5){
            for(int a=-1;a<=1;a+=2){
                if(genre==2&&a==1)continue;
                // Les deux extrémités sont noyées dans le col et l'épaule.
                V Anse(float t){
                    float u=1-t;
                    float x=.364f*u*u*u+3.21f*t*u*u+3.41f*t*t*u+.788f*t*t*t;
                    float y=.892f*u*u*u+2.84f*t*u*u+2.614f*t*t*u+.718f*t*t*t;
                    return P(a*x*r,y*h,.018f*Sin(t*PI));
                }
                f.TubeMarche(Anse,V.forward,24,10,Min(.0118f,.103f*r),terre,Ceramique);
            }
        }
        f.origin=origine;
    }

    void Tresse(Forme f,V q,bool rouge){
        // L'étal extérieur a une courte patte vissée sur sa traverse.
        bool exterieur=q.y<2;
        V baseFer=P(q.x,q.y,exterieur?.485f:.314f);
        float diametre=exterieur?.022f:.041f;
        f.Rod(baseFer-.007f*V.forward,baseFer+.016f*V.forward,diametre,diametre,ferMarche,Or,12);
        f.Rod(baseFer,q+V.forward*.018f,exterieur?.016f:.026f,.018f,ferMarche,Or,12);
        V Oeil(float t)=>q+P(.029f*Sin(t*2*PI),.039f*Cos(t*2*PI)-.028f,.021f);
        f.TubeMarche(Oeil,V.forward,24,8,.008f,ferMarche,Or,true);
        q+=P(0,-.066f,.021f);
        f.Band(q-V.up*.011f,.015f,.024f,0xa87832,Toile,10);
        f.Rod(q,q-V.up*.425f,.011f,.007f,0xb78839,Toile,6);
        for(int j=0;j<10;j++){
            float angle=j*2.37f+q.x;
            V d=P(Cos(angle),0,Sin(angle));
            V a=q-V.up*(.077f+.036f*j);
            V b=a+d*.047f-V.up*.028f;
            f.Rod(a,b,.007f,.009f,rouge?0x73812f:0xd6af61,Feuille,6);
            if(rouge){
                int c=T(0xb71612,1+.147f*Sin(j*1.83f));
                f.PimentCourbe(b,d,angle,c,Piment);
            }else{
                f.Ball(b,P(.037f,.044f,.037f),0xeac192,Ail,13);
                for(int k=0;k<5;k++){
                    V cote=P(.023f*Sin(k*1.257f),-.006f,.023f*Cos(k*1.257f));
                    f.Ball(b+cote,P(.017f,.032f,.017f),0xf3dbac,Ail,11);
                }
                f.Ball(b-V.up*.043f,P(.013f,.007f,.013f),0xba8947,Bois,6);
            }
        }
    }
    void LierreHalle(Forme f,V q,int n,float echelle){
        for(int i=0;i<n;i++){
            V b=q+echelle*P(.018f*Sin(i*1.78f),-.045f,i<2?.042f:.003f);
            f.Rod(q,b,.005f*echelle,.004f*echelle,0x486020,Feuille,4,false);
            for(int s=-1;s<=1;s+=2){
                V d=echelle*P(s*(.029f+.011f*Sin(i+s)),-.019f,.024f+.011f*Cos(i*5));
                V a=echelle*P(s*.012f,.024f,-.008f);
                V coeur=q+d;
                f.Face(q,coeur-a,coeur+d,coeur+a,Sin(i*7+s)>.2f?0x98ad30:0x48802b,Feuille,P(.15f*s,.46f,.88f));
            }
            q=b;
        }
    }

    void Devanture(Forme f,int i){
        // Nombre de tirages fixe par façade, pour garder la ville au loin stable.
        int tirages=184+(4.74f+1.04f*Sin(-8*i)>=3.81f?404:0);
        for(int j=0;j<tirages;j++)rng.NextDouble();
        int cle=Abs(i);
        const int Verre=29,Menuiserie=30,Crepi=31,Terre=32;
        bool bleu=i==-2||i==4;
        bool halle=i==1;
        bool pignon=bleu||halle||i==-1||i==3;
        float h=bleu||halle?5.39f:i==2?5.62f:5.21f;
        int chaux=bleu?0x4db3b2:halle?0xffdfac:i==2?0xffda94:0xf8d39c;
        int mur=bleu?14:Crepi;
        const int chevron=0xa75c32, coeur=0x764024, rive=0xd3864d;
        int brique=i==1?0xdb572a:cle%2==0?0xd85826:0xc24728;
        const int bois=noyerMarche,fer=ferMarche;
        const float sol=3.13f;
        void B(float x,float y,float z,float l,float a,float d,int c,int m=Bois){
            f.Box(P(x,y,z),P(l,a,d),c,m);
        }
        B(0,sol*.5f,-1.72f,Travee,sol,3.44f,0xe5c093,14);
        B(0,(h+sol)*.5f,-1.45f,4.346f,h-sol,3.924f,chaux,mur);
        B(0,sol-.016f,.29f,4.34f,.194f,.701f,bois);
        B(0,sol+.078f,.585f,4.332f,.045f,.143f,Chene);
        B(0,h-.11f,.536f,4.336f,.157f,.173f,chevron,Menuiserie);
        B(0,h-.194f,.559f,4.329f,.032f,.136f,coeur,Menuiserie);
        B(0,1.198f,.051f,2.688f,1.973f,.115f,0x462326);
        for(int k=-6;k<=6;k++)B(k*.198f,1.31f,.117f,.188f,2.29f,.069f,T(0x884729,1+.126f*Sin(k*4.7f)));
        B(0,2.353f,.191f,2.79f,.162f,.247f,bois);
        for(int j=0;j<2;j++){
            float niveau=1.105f+.538f*j;
            f.Bloc(P(0,niveau,.299f),P(2.41f,.071f,.341f),.011f,Chene,Bois);
            f.Bloc(P(0,niveau+.018f,.472f),P(2.42f,.032f,.013f),.004f,0xb97942,28);
            for(int k=-4;k<=4;k++){
                int genre=(i*7+j*19+k*13+132)%7;
                if(j==1&&i==1)genre=k==-3?0:k==-2?5:k==-1?1:k==0?2:genre;
                if(j==1&&i==2)genre=k==2?1:k==3?0:k==4?2:genre;
                if(j==0&&i==2)genre=k==3?3:k==4?4:genre;
                if(j==0&&i==1)genre=k==-3?2:k==-2?3:k==-1?4:genre;
                V q=P(.264f*k,niveau+.0355f,.313f+.015f*Cos(i-k));
                Cruche(f,q,genre);
            }
            for(int a=-1;a<=1;a+=2){
                f.Bar(P(a*1.105f,niveau-.228f,.119f),P(a*1.105f,niveau-.039f,.407f),.056f,bois);
                f.Ball(P(a*1.105f,niveau,.472f),V.one*.019f,fer,Or,7);
            }
        }
        for(int cote=-1;cote<=1;cote+=2){
            float x=.66f*cote;
            V terre=P(x,1.6785f,.444f);
            f.Rod(terre,terre+V.up*.059f,.024f,.039f,0x9f5034,Ceramique,14);
            f.Band(terre+V.up*.057f,.041f,.014f,0xc47643,Ceramique,14);
            f.Ball(terre+V.up*.064f,P(.036f,.015f,.036f),0x566226,Feuille,10);
            for(int j=0;j<2;j++){
                V racine=terre+P(j==0?-.011f:.014f,.067f,0);
                V coude=racine+P(0,.027f,.026f);
                V depart=coude+P(0,-.008f,.024f);
                f.Rod(racine,coude,.004f,.004f,0x49501e,Feuille,6);
                f.Rod(coude,depart,.004f,.004f,0x49501e,Feuille,6);
                Liane(f,depart,x*(j==0?3:7),j==0?10:8,j==0?.754f:.643f);
            }
        }
        B(0,2.886f,.092f,4.342f,.268f,.162f,0x724637);
        for(int j=-2;j<=2;j++){
            float x=.946f*j;
            B(x,sol-.027f,.421f,.187f,.214f,.784f,Acajou);
            B(x,sol-.022f,.831f,.141f,.158f,.061f,Chene);
            // Conserver le plan d'appui de la ferrure à 0,651 m.
            if(Abs(j)!=1){
                f.Bloc(P(x,(sol+h)*.5f,.553f),P(.169f,h-sol,.196f),.006f,chevron,Menuiserie);
                for(int a=-1;a<=1;a+=2)
                    f.Bloc(P(x+a*.076f,(sol+h)*.5f,.588f),P(.031f,h-sol-.064f,.072f),.007f,0xc67b44,Menuiserie);
                f.Bloc(P(x,sol+.159f,.568f),P(.214f,.086f,.207f),.012f,coeur,Menuiserie);
            }
            f.Ball(P(x,sol-.027f,.87f),V.one*.041f,fer,Or,6);
        }
        for(int s=-1;s<=1;s+=2){
            B(s*1.34f,1.456f,.211f,.147f,2.912f,.279f,bois);
            // Bottes de piments et d'ail suspendues au linteau.
            Tresse(f,P(s*(s<0?1.229f:1.047f),2.34f,.541f),s>0);
            if(i==1&&s==1)Tresse(f,P(.667f,2.34f,.541f),true);
            f.Bar(P(1.34f*s,2.38f,.206f),P(1.34f*s,3.1f,.793f),.145f,bois);
            if(cle==1&&s==i||i==4&&s==-1||i==-3&&s==1){
                for(int j=0;j<9;j++)f.Bloc(P(s*1.61f,j*.323f+.162f,.113f),P(.361f,.319f,.26f),.029f,T(0xd6ae8c,1+.087f*Cos(j*4.4f)),Calcaire);
            }
            float x=s*1.008f,y=h-.96f;
            // L'arrière des bacs est à 0,765 m. Le seuil s'arrête juste avant.
            f.Bloc(P(x,y-.926f,.622f),P(1.017f,.128f,.261f),.009f,coeur,Menuiserie);
            f.Bloc(P(x,y-.876f,.634f),P(1.07f,.044f,.251f),.01f,rive,Menuiserie);
            {
                for(int l=0;l<2;l++)
                    B(x,3.346f+l*.133f,1.113f,1.276f,.121f,.054f,l==1?0xc97643:0xa7572d);
                for(int a=-1;a<=1;a+=2){
                    B(x+a*.526f,3.408f,1.154f,.056f,.291f,.034f,fer,Or);
                    f.Ball(P(x+a*.526f,3.44f,1.181f),V.one*.021f,Miel,Or,6);
                    f.Bar(P(x+a*.483f,3.211f,.627f),P(x+a*.483f,3.318f,1.045f),.077f,bois);
                }
            }
            // Jambages et traverse. La croisée s'appuie sur la feuillure de chaque côté.
            B(x,y-.432f,.543f,.861f,.891f,.086f,0x502d21,Menuiserie);
            f.Bloc(P(x,y,.665f),P(.918f,.067f,.154f),.011f,coeur,Menuiserie);
            B(x,y+.029f,.731f,.92f,.012f,.03f,0xbd753d,Menuiserie);
            f.Bloc(P(x,y-.261f,.689f),P(.061f,1.223f,.123f),.008f,coeur,Menuiserie);
            B(x-.023f,y-.261f,.749f,.009f,1.194f,.008f,0xb56935,Menuiserie);

            // Les petits carreaux se rejoignent sous les croisillons.
            V Vitrage(float u,float v)=>P(x+u,y+v,.636f);
            for(int a=-1;a<=1;a+=2){
                float cote=a*.354f;
                V bas=Vitrage(0,-.877f),coin=Vitrage(cote,-.877f),haut=Vitrage(0,0);
                V bord=Vitrage(cote,0),milieu=Vitrage(cote*.5f,-.4385f);
                f.Tri(bas,coin,milieu,0xffb448,Verre,V.forward);
                f.Tri(coin,bord,milieu,0xffb540,Verre,V.forward);
                f.Tri(bord,haut,milieu,0xffcd62,Verre,V.forward);
                f.Tri(haut,bas,milieu,0xffc353,Verre,V.forward);
                for(int b=-1;b<=1;b+=2){
                    float u=x+a*.177f,z=.659f+.008f*b;
                    f.Bar(P(u-b*.173f,y-.872f,z),P(u+b*.173f,y,z),.022f,coeur,Menuiserie,.026f);
                }
                f.Bar(P(x,y,.672f),P(x+a*.255f,y+.255f,.672f),.038f,coeur,Menuiserie,.041f);
                float montant=x+a*.396f;
                f.Bloc(P(montant,y-.441f,.61f),P(.103f,.865f,.212f),.013f,chevron,Menuiserie);
                B(x+a*.354f,y-.441f,.71f,.026f,.848f,.021f,coeur,Menuiserie);
                f.Bloc(P(montant,y-.017f,.618f),P(.148f,.097f,.229f),.012f,chevron,Menuiserie);
                f.Bloc(P(montant,y+.037f,.636f),P(.161f,.023f,.209f),.009f,rive,Menuiserie);
                f.Bloc(P(montant,y-.067f,.63f),P(.134f,.022f,.208f),.005f,coeur,Menuiserie);
                B(x+a*.535f,3.34f,.823f,.108f,.371f,.644f,chevron,Menuiserie);

                // La baie contre la potence découvre l'enduit et le retour en pierre.
                if(halle&&s<0&&a<0)continue;
                int panneau=i==-1||i==3?0x39677a:0xab6033;
                float u0=x+.47f*a;
                B(u0+.14f*a,y-.411f,.535f,.279f,.977f,.057f,0x59301f,Menuiserie);
                for(int lame=0;lame<4;lame++){
                    float u=u0+a*(lame+.5f)*.07f;
                    float d=.082f+.004f*Sin(3*lame+a+i);
                    int teinte=T(panneau,.95f+.13f*Cos(5*lame+i));
                    f.Bloc(P(u,y-.411f,.58f),P(.068f,.983f,d),.006f,teinte,Menuiserie);
                }
                for(int b=-1;b<=1;b+=2){
                    float v=y-.4f+b*.337f;
                    // Penture forgée, axe et deux têtes de clou.
                    f.Bloc(P(u0+a*.117f,v,.627f),P(.303f,.062f,.025f),.006f,0x4d4043,Or);
                    f.Band(P(u0-a*.005f,v,.639f),.019f,.098f,0x42333b,Or,10);
                    for(int rep=0;rep<2;rep++){
                        V vis=P(u0+a*(.049f+.175f*rep),v,.641f);
                        f.Ball(vis,P(.012f,.012f,.008f),0xaf8258,Or,8);
                    }
                }
            }
            // Imposte en quatre quartiers, bordée d'un arc de chêne à deux chanfreins.
            V Arc(float a,float r,float z)=>P(x+r*Cos(a),y+r*Sin(a),z);
            for(int j=0;j<32;j++){
                float a=PI*j/32,b=PI*(j+1)/32;
                int ton=j<8?0xffac3c:j<16?0xffc556:j<24?0xffcf69:0xffba41;
                f.Tri(Vitrage(0,0),Arc(a,.353f,.636f),Arc(b,.353f,.636f),ton,Verre,V.forward);
                f.Face(Arc(a,.351f,.618f),Arc(a,.445f,.618f),Arc(b,.445f,.618f),
                       Arc(b,.351f,.618f),0x573022,Menuiserie,V.forward);
            }
            for(int j=0;j<9;j++){
                bool clef=j==4;
                float rayon=clef?.533f:.454f;
                float face=clef?.761f:.713f+.005f*Sin(j*4.71f+i);
                int ton=T(0xb46635,1+.095f*Cos(j*7.73f));
                for(int k=0;k<4;k++){
                    float a=PI*(j+.005f+.2475f*k)/9,b=a+PI*.2475f/9;
                    void Profil(float r1,float z1,float r2,float z2,int c){
                        f.Face(Arc(a,r1,z1),Arc(a,r2,z2),Arc(b,r2,z2),Arc(b,r1,z1),c,Menuiserie);
                    }
                    Profil(.346f,.509f,.346f,face-.014f,coeur);
                    Profil(.346f,face-.014f,.36f,face,T(ton,.88f));
                    Profil(.36f,face,rayon-.015f,face,ton);
                    Profil(rayon-.015f,face,rayon,face-.014f,T(ton,1.21f));
                    Profil(rayon,face-.014f,rayon,.51f,T(ton,.91f));
                }
                for(int a=0;a<2;a++){
                    float t=PI*(j+.005f+.99f*a)/9;
                    f.Face(Arc(t,.346f,.51f),Arc(t,rayon,.51f),Arc(t,rayon,face-.014f),
                           Arc(t,.346f,face-.014f),coeur,Menuiserie);
                }
            }
            // Petites zones d'enduit écaillé aux angles et au pied des colombages.
            void Maconnerie(float u,float v,float taille,int rangs){
                for(int rang=0;rang<rangs;rang++){
                    float t=taille*(1-.23f*rang);
                    float largeur=.16f*t;
                    int nombre=rang==0?2:1;
                    for(int m=0;m<nombre;m++){
                        float centre=u+(m-(nombre-1)*.5f)*largeur;
                        float baseY=v+rang*.066f*taille;
                        float teinte=Sin(21*centre+8*v);
                        int c=T(rang==1?0xe1b280:0xd59767,1+.071f*teinte);
                        f.Bloc(P(centre,baseY,.509f),P(largeur-.006f,.061f*t,.024f+.007f*teinte),.009f,c,Terre);
                    }
                }
            }
            Maconnerie(x-s*.63f,h-.401f,.88f,2);
            Maconnerie(x+s*.63f,3.447f,.835f,2);
            if(halle&&s<0){
                Maconnerie(x-.638f,y-.406f,.89f,2);
                Maconnerie(x-.589f,y+.112f,.61f,1);
                f.Bloc(P(x-.563f,y,.552f),P(.233f,.073f,.095f),.008f,chevron,Menuiserie);
            }
            f.Bar(P(x+s*.322f,h-.156f,.588f),P(x+s*.864f,h-.743f,.588f),.138f,chevron,Menuiserie);
            // Les deux maisons à l'écart des porches possèdent leurs propres consoles.
            if(i==4||i==-1){
                B(x,3.42f,.934f,1.25f,.29f,.338f,Chene);
                for(int j=0;j<24;j++){
                    float a=3.27f*i+s*2.864f+j*2.4f;
                    FeuillageDuBac(f,P(x+.461f*Sin(a),3.612f+.087f*Cos(a*3.51f),1.016f),x,
                        j%3==0?0x30733a:0x749d2f);
                }
                JardiniereFormee(f,i,s);
            }
        }
        if(pignon)Couverture(f,P(0,h+2.106f,-1.278f),true,2.244f,.9f,4.926f,11,15,brique,i);
        else Couverture(f,P(0,h+1.742f,-1.13f),false,2.52f,.686f,4.338f,12,14,brique,i);
        if(pignon){
            f.Tri(P(-2.17f,h,.512f),P(2.17f,h,.512f),P(0,h+1.95f,.512f),chaux,mur,V.forward);
            f.Tri(P(-2.17f,h,-3.41f),P(2.17f,h,-3.41f),P(0,h+1.95f,-3.41f),chaux,mur,V.back);
            B(0,h+.849f,.568f,.143f,1.964f,.193f,bois);
            B(0,h+.106f,.588f,3.984f,.131f,.171f,Acajou);
            B(0,h+.598f,.681f,.912f,.84f,.104f,bois);
            B(0,h+.611f,.739f,.709f,.638f,.061f,0xffb051,Verre);
            B(0,h+.604f,.792f,.058f,.755f,.057f,bois);
            B(0,h+.562f,.799f,.788f,.047f,.049f,bois);
            for(int s=-1;s<=1;s+=2){
                f.Bar(P(s*.559f,h+.065f,.574f),P(s*1.284f,h+.796f,.574f),.119f,bois);
                f.Bar(P(0,h+1.95f,.931f),P(s*2.249f,h-.075f,.931f),.247f,bois);
                f.Bar(P(0,h+1.966f,1.067f),P(s*2.24f,h-.053f,1.067f),.114f,Chene);
                for(int j=0;j<11;j++){
                    float x=s*(j+.5f)*.204f,y=h+2.106f-.9f*Abs(x);
                    if(j%2==0)B(x,y-.368f,.715f,.134f,.176f,.426f,bois);
                }
            }

        }else{
            for(int s=-1;s<=1;s+=2){
                f.Tri(P(s*2.159f,h,1.39f),P(s*2.159f,h,-3.65f),P(s*2.159f,h+1.728f,-1.13f),chaux,mur,V.right*s);
            }
            B(0,h-.029f,1.266f,4.34f,.202f,.153f,bois);
            for(int j=-4;j<=4;j++)
                f.Bar(P(j*.47f,h+.342f,.531f),P(j*.47f,h-.082f,1.316f),.136f,bois);
        }
        B(1.328f,h+1.31f,-2.11f,.526f,1.986f,.593f,0xe6bc93,14);
        B(1.328f,h+2.29f,-2.11f,.689f,.181f,.721f,brique,34);
    }

    // Tous les rangs prennent leur cote sur le même plan de volige.
    // La portée est mesurée en projection horizontale, du faîtage à l'égout.
    void Couverture(Forme f,V sommet,bool pignon,float portee,float pente,float largeur,
                    int rangs,int colonnes,int terre,int cle){
        const int terreCuite=34;
        V axe=pignon?V.forward:V.right;
        V sens=pignon?V.right:V.forward;
        float pas=portee/rangs,angle=Atan(pente)*Rad2Deg;
        float rampant=portee*Sqrt(1+pente*pente);
        float module=largeur/colonnes;
        float demi=largeur*.5f;
        for(int s=-1;s<=1;s+=2){
            V chute=sens*s-V.up*pente;
            V travers=axe*(pignon?s:-s);
            // La volige ferme les joints. Elle s'arrête avant le nez des tuiles.
            float longueur=largeur-(pignon?.137f:.027f);
            V centre=sommet+chute*(portee*.5f)-V.up*.029f;
            f.Box(centre,pignon?P(rampant,.102f,longueur):P(longueur,.102f,rampant),
                 0x6d3826,Bois,pignon?R(0,0,-s*angle):R(s*angle));
            for(int j=0;j<rangs;j++){
                float debut=j*pas;
                int decalage=j%2;
                float gauche=-demi;
                for(int k=0;k<colonnes+decalage;k++){
                    float droite=Min(demi,(k+1-decalage*.5f)*module-demi);
                    bool rive=k==0||k==colonnes+decalage-1;
                    float phase=17.173f*k+23.71f*j+cle*4.77f+s*3.93f;
                    float grain=Sin(phase)+.44f*Cos(phase*2.17f);
                    float saillie=.035f+.008f*Sin(phase*3.07f);
                    float longueurTuile=pas+saillie;
                    float usure=.008f+.003f*Sin(phase*2.7f);
                    float sommetNez=.11f+.006f*grain;
                    float fleche=.011f+.004f*Sin(phase);
                    int ton=T(terre,1.022f+.107f*grain+.073f*Sin(j*2.1f+cle));
                    if(Cos(phase*.57f)>.86f)ton=T(0xff8738,.93f+.078f*grain);
                    if(Sin(phase*1.44f)<-.826f)ton=T(0xc04b29,.94f+.086f*grain);
                    // Deux pans pour le bombé. Le chant en retrait ombre la tuile du dessous.
                    V Point(float u,float x,float h,float retrait=0){
                        float t=Lerp(gauche+.003f+retrait,droite-.003f-retrait,u);
                        return sommet+travers*t+chute*(debut+x)+V.up*h;
                    }
                    V Tete(float u)=>Point(u,0,.028f);
                    V Bord(float u)=>Point(u,longueurTuile-.011f,sommetNez+(u==.5f?fleche:0),usure*.33f);
                    V Nez(float u)=>Point(u,longueurTuile,sommetNez-.009f+(u==.5f?fleche:0),usure);
                    V Pied(float u)=>Point(u,longueurTuile,sommetNez-.085f,usure);
                    for(int m=0;m<2;m++){
                        float u=m*.5f,v=u+.5f;
                        int c=T(ton,m==0?.977f:1.014f);
                        f.Face(Tete(u),Tete(v),Bord(v),Bord(u),c,terreCuite,default,.624f);
                        f.Face(Bord(u),Bord(v),Nez(v),Nez(u),T(c,1.146f),terreCuite);
                        f.Face(Nez(u),Nez(v),Pied(v),Pied(u),T(c,.718f),terreCuite);
                    }
                    // Les retours latéraux descendent jusqu'à la volige.
                    int tranche=T(ton,.648f);
                    f.Face(Tete(0),Bord(0),Pied(0),Point(0,0,-.012f),tranche,terreCuite);
                    f.Face(Bord(1),Tete(1),Point(1,0,-.012f),Pied(1),tranche,terreCuite);
                    if(rive||j==rangs-1){
                        f.Tri(Bord(0),Nez(0),Pied(0),tranche,terreCuite);
                        f.Tri(Pied(1),Nez(1),Bord(1),tranche,terreCuite);
                        f.Face(Point(0,0,-.012f),Pied(0),Pied(1),Point(1,0,-.012f),T(ton,.49f),terreCuite);
                    }
                    gauche=droite;
                }
            }
        }

        // Faîtières demi-rondes emboîtées. La dernière montre l'épaisseur de la terre.
        int nombre=Max(3,RoundToInt(largeur/.381f));
        float pasFaitage=largeur/nombre;
        V flanc=pignon?V.right:V.back;
        for(int j=0;j<nombre;j++){
            int teinte=T(terre,1.035f+.111f*Sin(j*11.27f+cle));
            float depart=-demi+j*pasFaitage;
            V Arc(int n,float avance,float rayon){
                float a=PI*n/8;
                return sommet+axe*(depart+avance)+flanc*(Cos(a)*rayon)+V.up*(.026f+rayon*Sin(a));
            }
            // Les jupes rabattues sur chaque versant ferment le jour sous la faîtière.
            for(int c=0;c<=8;c+=8){
                V a=Arc(c,0,.147f),b=Arc(c,pasFaitage-.019f,.176f);
                V u=a-V.up*(.142f*pente),v=b-V.up*(.171f*pente);
                V normale=c==0?flanc:-flanc;
                f.Face(a,b,v,u,T(teinte,.865f),terreCuite,normale);
                V d=Arc(c,pasFaitage-.012f,.185f),e=Arc(c,pasFaitage+.006f,.185f);
                V w=d-V.up*(.18f*pente),x=e-V.up*(.18f*pente);
                f.Face(b,d,w,v,teinte,terreCuite,normale);
                f.Face(d,e,x,w,T(teinte,.97f),terreCuite,normale);
                f.Face(e,Arc(c,pasFaitage+.006f,.139f),x-normale*.046f,x,T(teinte,.72f),terreCuite,axe);
            }
            for(int k=0;k<8;k++){
                V a=Arc(k,0,.147f),b=Arc(k+1,0,.147f);
                V c=Arc(k+1,pasFaitage-.019f,.176f),d=Arc(k,pasFaitage-.019f,.176f);
                V e=Arc(k+1,pasFaitage-.012f,.185f),g=Arc(k,pasFaitage-.012f,.185f);
                V l=Arc(k+1,pasFaitage+.006f,.185f),m=Arc(k,pasFaitage+.006f,.185f);
                V p=Arc(k+1,pasFaitage+.006f,.139f),q=Arc(k,pasFaitage+.006f,.139f);
                f.Face(a,b,c,d,teinte,terreCuite,default,.72f);
                f.Face(d,c,e,g,T(teinte,.82f),terreCuite);
                f.Face(g,e,l,m,T(teinte,1.107f),terreCuite);
                f.Face(m,l,p,q,T(teinte,.846f),terreCuite);
                if(j==nombre-1||j==0){
                    V u=Arc(k,0,.114f),v=Arc(k+1,0,.114f);
                    f.Face(u,q,p,v,T(teinte,.49f),terreCuite);
                    if(j==0)f.Face(a,u,v,b,T(teinte,.81f),terreCuite);
                }
            }
        }
    }
 }
}
