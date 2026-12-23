using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    // Des éventails de feuilles se déploient depuis le terreau devant les vitres.
    void FeuillageDuBac(Forme f,V p,float x,int vert){
        p.x=Clamp(p.x,x-.551f,x+.551f);
        p.y=Max(3.601f,p.y);
        p.z=Clamp(p.z,.993f,1.082f);
        f.Rod(P(p.x,3.56f,Min(p.z,1.041f)),p,.009f,.005f,0x416a24,Feuille,4,false);
        for(int i=0;i<4;i++){
            float a=p.x*23.1f+2.4f*i;
            V pointe=p+P(.119f*Sin(a),.066f+.065f*Cos(3*a),.035f+.117f*Cos(a));
            Brin(f,p,pointe,.044f+.009f*Sin(a),T(vert,.91f+.16f*Cos(4*a)));
        }
    }
    // Les demi-limbes se rejoignent sur une nervure tournée vers le jour.
    void Liane(Forme f,V racine,float phase,int segments,float taille){
        // Sur l'étagère de cruches, la tige passe au-dessus du chant de la tablette.
        if(racine.y<2){
            V coude=P(racine.x,racine.y,.528f);
            f.Rod(racine,coude,.004f,.003f,0x49501e,Feuille,4,false);
            racine=coude;
        }
        bool bac=racine.z>1.17f;
        V p=racine;
        for(int i=0;i<segments;i++){
            float k=phase+i*.81f;
            V q=p+P(.024f*Sin(k),-.061f,.008f+.009f*Cos(.6f*k))*taille;
            if(bac){
                q.x+=.019f*Cos(i*.37f+phase)*taille;
                if(segments>6&&i<5)q.z+=.041f*taille;
            }
            f.Rod(p,q,.005f*taille,.003f*taille,0x49501e,Feuille,4,false);
            for(int s=-1;s<=1;s+=2){
                float t=k*2.1f+s*3.7f;
                float h=taille*(.105f+.023f*Sin(t))*(.62f+.38f*Min(1,(segments-i)*.41f));
                if(bac)h*=Lerp(1.17f,.72f,i/(float)segments);
                V pied=V.Lerp(p,q,s==1?.08f:.45f);
                V d=P(.674f*s+.19f*Sin(t),-.61f+.26f*Cos(t),.41f+.28f*Cos(k+s)).normalized*h;
                if(bac)d=P(.59f*s+.22f*Sin(t)-.23f,-.75f+.35f*Cos(t),.54f+.24f*Cos(k+s)).normalized*h;
                V l=P(-d.y,d.x,h*.27f*Sin(t+1)).normalized*h;
                V milieu=pied+.42f*d+V.forward*(.128f*h);
                V pointe=pied+d-V.forward*(.14f*h);
                int teinte=Sin(t*3)>.34f?0x829e37:Cos(t)>.18f?0x4c7322:0x375923;
                if(bac)teinte=Sin(t*3)>.53f?0xa9c93a:Cos(t)>.18f?0x648f31:0x365f24;
                for(int a=-1;a<=1;a+=2){
                    V haut=pied+d*.14f+l*(a*.314f);
                    V creux=pied+d*.4f+l*(a*.293f);
                    V lobe=pied+d*.635f+l*(a*.423f);
                    V fond=pied+d*.625f+l*(a*.198f);
                    V normal=P(.35f*a+.18f*Cos(t),.46f+.28f*Sin(t+a),.85f).normalized;
                    if(bac)normal=P(-.36f+.39f*a,.61f+.26f*Sin(t+a),.76f).normalized;
                    int ton=T(teinte,a==s?1.24f:.91f);
                    f.Face(pied,haut,creux,milieu,ton,Feuille,normal);
                    f.Face(milieu,creux,lobe,fond,T(ton,1.058f),Feuille,normal);
                    f.Tri(milieu,fond,pointe,ton,Feuille,normal);
                }
                V file=V.forward*.0011f;
                f.Tri(milieu-l*.018f+file,milieu+l*.018f+file,pointe+file,0xd5cd5b,Feuille,V.forward);
            }
            p=q;
        }
    }
    void JardiniereFormee(Forme f,int n,int q){
        float x=q*1.01f;
        bool proche=n==1||n==2;
        bool banniere=n==1&&q<0;
        int graine=1586+n*47+q*311;
        var r=new System.Random(graine);
        float E(float a,float b)=>a+(b-a)*(float)r.NextDouble();
        int[] tons={0xa750ed,0xff778b,0xfff2d8,0xbe82fa,0xff6375,0xfff9e8,0x9453ea,0xffadc0};
        f.Box(P(x,3.566f,.933f),P(1.185f,.017f,.269f),0x4a3224,Bois);
        f.Bloc(P(x,3.543f,1.104f),P(1.301f,.058f,.042f),.009f,0x9a572e,28);
        for(int j=-1;j<=1;j+=2){
            f.Bar(P(x+.455f*j,3.242f,.505f),P(x+.455f*j,3.242f,1.117f),.082f,Chene);
            f.Bar(P(x+.455f*j,3.087f,.577f),P(x+.455f*j,3.24f,1.071f),.081f,Acajou);
            f.Ball(P(x+.455f*j,3.419f,1.143f),V.one*.019f,0x54342c,Or,8);
        }
        void Retombee(V t,float phase,int nb,float taille){
            V pied=P(Clamp(t.x,x-.568f,x+.568f),3.561f,1.018f);
            V coude=P(t.x,3.616f,1.077f);
            f.Rod(pied,coude,.007f,.005f,0x52722c,Feuille,4,false);
            f.Rod(coude,t,.005f,.004f,0x52722c,Feuille,4,false);
            // Les rameaux longs avancent d'abord au-delà du bord de la jardinière.
            float limite=nb>6?2.764f:2.907f;
            taille=Min(taille,(t.y-limite)/(.061f*nb+.146f));
            Liane(f,t,phase,nb,taille);
        }
        int court=proche?16:10;
        for(int j=0;j<court;j++){
            V t=P(x+1.19f*(j/(court-1f)-.5f)+E(-.043f,.043f),E(3.638f,3.761f),E(1.214f,1.291f));
            Retombee(t,E(0,6),r.Next(3,6),E(.74f,1.055f));
        }
        float[] positions={-.558f,-.302f,-.226f,.203f,.315f,.51f};
        int[] longueur={7,13,6,16,11,8};
        for(int j=0;j<positions.Length;j++){
            if(!proche&&(j==2||j==4))continue;
            float ecart=positions[j]*(q<0?1:-1)+E(-.031f,.031f);
            V t=P(x+ecart,E(3.625f,3.681f),E(1.242f,1.308f));
            Retombee(t,E(0,6),longueur[j],E(.92f,1.071f));
        }
        void Fleur(V coeur,float h,int c,bool premier){
            float a=E(0,PI);
            V vue=P(E(-.81f,.29f),E(.14f,.77f),1).normalized;
            V racine=P(Clamp(coeur.x,x-.56f,x+.56f),3.562f,.994f);
            V coude=V.Lerp(racine,coeur,.34f);
            coude.y=Max(coude.y,3.624f);
            f.Rod(racine,coude,.005f,.004f,0x416a24,Feuille,4,false);
            f.Rod(coude,coeur,.004f,.003f,0x567323,Feuille,4,false);
            if(proche){
                V insertion=V.Lerp(coude,coeur,.48f);
                int bord=Cos(a)>0?1:-1;
                Brin(f,insertion,insertion+P(.116f*bord,E(.031f,.129f),.053f),.048f,0x8dae38);
                Brin(f,insertion,insertion+P(-.091f*bord,.022f,.087f),.042f,0x598b34);
                f.Rosette(coeur,vue,h,c,a>2.55f?6:5,a,false);
                if(premier){
                    V u=V.Cross(vue,V.up).normalized,v=V.Cross(vue,u);
                    for(int k=0;k<6;k++){
                        float t=PI*k/3;
                        V pollen=coeur+h*(vue*.288f+.141f*(u*Cos(t)+v*Sin(t)));
                        f.Ball(pollen,V.one*(h*.067f),k%2==0?0xffed83:0xffcb22,0,5);
                    }
                }
                return;
            }
            V right=V.Cross(V.up,vue).normalized,up=V.Cross(vue,right);
            for(int k=0;k<5;k++){
                float t=a+k*1.2566371f;
                V d=(right*Cos(t)+up*Sin(t))*h;
                V l=(up*Cos(t)-right*Sin(t))*h;
                V m=coeur+.536f*d+vue*h*.144f;
                V b=coeur+.936f*d+vue*h*.262f;
                V v=(vue-.26f*d/h).normalized;
                f.Tri(coeur,m-l*.3f,m+l*.3f,T(c,.85f),0,v);
                f.Face(m-.3f*l,b-.21f*l,b+.21f*l,m+.3f*l,c,0,v);
                f.Tri(b-.21f*l,b+.18f*d,b+.21f*l,T(c,1.08f),0,v);
            }
            f.Ball(coeur+vue*h*.145f,V.one*h*.236f,0xffc334,0,6);
        }
        // Les hampes hautes poussent à l'arrière, les corolles basses se penchent
        // vers la rue. Les familles de couleur reviennent par petits bouquets.
        float[] hauteurs={.252f,.312f,.199f,.281f,.404f,.321f};
        int[] familles={6,3,2,1,0,4};
        for(int i=0;i<6;i++){
            int groupe=banniere?i:(i+Abs(n+q))%6;
            float centre=x+(i-2.5f)*.216f+E(-.021f,.021f);
            int ton=familles[groupe];
            float courbe=3.566f+hauteurs[groupe]+E(-.018f,.018f);
            int nombre=banniere?9:proche?8:6;
            for(int k=0;k<nombre;k++){
                float angle=k*2.39996f+groupe;
                float dx=Sin(angle)*(.09f+.009f*k);
                float y=courbe-.021f*k+.039f*Cos(angle);
                float z=1.069f+.033f*k+E(-.02f,.019f);
                bool premier=k==nombre-1;
                if(premier){
                    dx=E(-.063f,.063f);
                    y=3.713f+.082f*Cos(i*3.47f);
                    z=E(1.347f,1.381f);
                }
                V coeur=P(centre+dx,Max(y,3.646f),z);
                float rayon=premier?E(.069f,.088f):E(.044f,.078f);
                int couleur=tons[k==3||k==6?(ton+2)%8:k==4?5:ton];
                Fleur(coeur,rayon,couleur,premier);
            }
        }
        if(banniere){
            // Les fleurs blanches, plus petites, bien devant les grandes mauves.
            for(int j=0;j<10;j++){
                float a=j*2.424f;
                float u=x-.497f+.109f*j+.028f*Cos(a);
                V terre=P(u,3.566f,1.038f);
                V coude=P(u,3.632f,1.121f);
                V coeur=P(u,3.724f+.075f*Sin(a),1.398f+.023f*Sin(3*a));
                f.Rod(terre,coude,.004f,.004f,0x47772a,Feuille,4,false);
                f.Rod(coude,coeur,.004f,.003f,0x799537,Feuille,4,false);
                Brin(f,V.Lerp(coude,coeur,.55f),coeur+P(.035f,-.048f,.002f),.027f,0x789832);
                Fleurette(f,coeur,P(-.54f+.32f*Sin(a),.29f,1),.048f+.011f*Cos(a),
                    a,j%4==1?0xff9dad:0xfff9e7,8);
            }
        }
        V fixation=P(x+q*.565f,n==2?5.439f:n==1||n==-2?5.244f:5.031f,.804f);
        f.Rod(fixation-V.forward*.302f,fixation,.023f,.015f,Acajou,Bois,6);
        f.Bloc(fixation-P(0,.031f,.034f),P(.274f,.088f,.127f),.018f,0x954b2a,Bois);
        f.Box(fixation+P(0,.014f,-.034f),P(.239f,.009f,.098f),0x503724,Bois);
        for(int j=0;j<4;j++)
           Liane(f,fixation+V.right*E(-.112f,.112f),j*1.7f,r.Next(7,15),E(.91f,1.17f));
        if(banniere){
            V depart=fixation-V.right*.093f;
            V coude=depart+P(.183f,.027f,.043f);
            V bout=coude+P(.382f,-.014f,.009f);
            f.Rod(depart,coude,.009f,.008f,0x516522,Feuille,6,false);
            f.Rod(coude,bout,.008f,.005f,0x516522,Feuille,6,false);
            for(int j=0;j<4;j++)Liane(f,V.Lerp(coude,bout,j/3f),1.45f*j,10-j*2,.98f);
        }
    }
 }
}
