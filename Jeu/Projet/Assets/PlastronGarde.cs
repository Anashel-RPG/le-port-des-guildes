using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Forme {
    // Transporter la section le long du tracé. Fermer la torsion résiduelle
    // sur un tour entier pour conserver un reflet continu au raccord.
    public void BordLisse(int n,System.Func<int,V> point,float rayon,int teinte,int mat,int sections=6){
        var p=new V[n+1];var ax=new V[n+1];var radial=new V[n+1];
        for(int i=0;i<=n;i++)p[i]=point(i);
        bool ferme=(p[0]-p[n]).sqrMagnitude<1e-10f;
        for(int i=0;i<=n;i++){
            V devant=p[i==n?(ferme?1:n):i+1];
            V avant=p[i==0?(ferme?n-1:0):i-1];
            V t=(devant-avant).normalized;
            ax[i]=t;
            radial[i]=i==0?V.Cross(t,Abs(t.y)<.9f?V.up:V.right).normalized:
                 Q.FromToRotation(ax[i-1],t)*radial[i-1];
        }
        int depart=pts.Count;
        float torsion=ferme?V.SignedAngle(radial[n],radial[0],ax[0]):0;
        for(int i=0;i<(ferme?n:n+1);i++){
            for(int k=0;k<sections;k++){
                V d=Q.AngleAxis(torsion*i/n+360f*k/sections,ax[i])*radial[i];
                Add(p[i]+rayon*d,d,teinte,mat);
            }
        }
        for(int i=0;i<n;i++)for(int k=0;k<sections;k++){
            int a=depart+i*sections,b=depart+(ferme?(i+1)%n:i+1)*sections;
            int l=(k+1)%sections;
            I(a+k,a+l,b+k);I(b+k,a+l,b+l);
        }
    }
 }
 internal sealed partial class Maelle {
    const int AcierGarde=52,MaillesGarde=53,DorureGarde=54;
    const int BleuiGarde=0x42475b,OrGarde=0xe7a64a,CuirGarde=0x592d20,CreuxGarde=0x281e24;

    // Les filets suivent le galbe des lames, jusque sur leurs retours.
    static void JoncGarde(Forme f,int n,System.Func<float,V> chemin,float rayon,int ton=OrGarde,int mat=DorureGarde){
        f.BordLisse(n,k=>chemin(k/(float)n),rayon,ton,mat,rayon>=.004f?8:5);
    }

    void PlastronGarde(Forme f){
        // La crête ventrale descend plus bas que les flancs pour chevaucher la ceinture.
        var sections=new (float y,float x,float z,float avance,float pointe)[]{
            (.151f,.179f,.149f,.002f,.078f),(.166f,.174f,.145f,.001f,.066f),
            (.194f,.163f,.138f,.003f,.035f),(.224f,.166f,.14f,.003f,.018f),
            (.273f,.187f,.148f,.011f,.006f),(.317f,.217f,.162f,.018f,0),
            (.361f,.229f,.173f,.021f,0),(.395f,.232f,.169f,.021f,0),
            (.433f,.228f,.16f,.016f,.003f),(.471f,.224f,.15f,.012f,.012f),
            (.498f,.211f,.143f,.01f,.029f),(.523f,.19f,.137f,.008f,.041f)
        };
        V Cuirasse(float a,int j){
            var q=sections[j];
            float c=Cos(a),s=Sin(a),devant=Max(0,c);
            float pointe=devant*Max(0,1-Abs(s)*1.61f);
            float nervure=Pow(devant,18)*(.014f+.006f*Cos(.5f*j));
            return P(s*q.x,q.y-q.pointe*pointe,q.avance+c*q.z+nervure);
        }
        f.Galbe(48,11,Cuirasse,BleuiGarde,Forme.AcierDecore);
        V Sortie(float a)=>P(Sin(a),0,Cos(a));
        // Le gorgerin joint les deux broches et se ferme en V sous le cabochon.
        f.Galbe(48,2,(a,j)=>Cuirasse(a,9+j)+Sortie(a)*.006f,0x32384c,AcierGarde);
        foreach(int rang in new[]{0,1,9,11}){
            JoncGarde(f,48,t=>{
                float a=t*PI*2;
                return Cuirasse(a,rang)+Sortie(a)*(rang>1?.006f:.001f);
            },rang==0?.008f:rang==1?.002f:.004f,rang==1?0xa46632:OrGarde);
        }
        for(int j=0;j<12;j++){
            float a=j*PI/6;
            f.Ball(Cuirasse(a,10)+Sortie(a)*.007f,V.one*.0049f,OrGarde,Or,7);
        }
        // Deux pans dorés se rejoignent sur une arête, avec un élargissement en croix.
        float[] largeur={.002f,.018f,.014f,.011f,.009f,.011f,.018f,.012f,.012f,.018f};
        V Arete(int j,int s){
            float z=s==0?.013f:.001f;
            if(j==0)z=.002f;
            return Cuirasse(0,j)+P(s*largeur[j],0,z);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<9;j++){
                V a=Arete(j,0),b=Arete(j,s),c=Arete(j+1,s),d=Arete(j+1,0);
                f.Face(a,b,c,d,s>0?OrGarde:0xffcd75,DorureGarde,s*V.Cross(b-a,d-a).normalized);
            }
            // Quatre rais effilés, emboutis près de la surface du plastron.
            V centre=Arete(6,0);
            V bas=Arete(5,s)+P(-s*.002f,.024f,.0006f);
            V haut=Arete(7,s)+P(-s*.002f,-.015f,.003f);
            float arc=s*.406f;
            V pointe=Cuirasse(arc,6)+Sortie(arc)*.0021f;
            V milieu=Cuirasse(arc*.441f,6)+V.forward*.0058f;
            V bordBas=milieu+P(0,-.004f,-.002f);
            V bordHaut=milieu+P(0,.004f,-.002f);
            V dessous=(V.forward*.86f-V.up*.43f).normalized;
            V dessus=(V.forward+V.up*.37f).normalized;
            f.Face(centre,bas,bordBas,milieu,0xc78937,DorureGarde,dessous);
            f.Face(centre,haut,bordHaut,milieu,0xffde93,DorureGarde,dessus);
            f.Tri(milieu,bordBas,pointe,0xd99a41,DorureGarde,dessous);
            f.Tri(milieu,bordHaut,pointe,0xffdb85,DorureGarde,dessus);
            // Côtes gravées et garniture de l'emmanchure.
            JoncGarde(f,12,t=>{
                float u=3+5*t;
                int j=Min(7,(int)u);
                float a=s*(.237f+.205f*t*t);
                return V.Lerp(Cuirasse(a,j),Cuirasse(a,j+1),u-j)+Sortie(a)*.001f;
            },.0018f,0x958667);
            JoncGarde(f,9,t=>{
                int j=Min(8,(int)(t*9));
                float a=s*(1.43f-.49f*t*t);
                return V.Lerp(Cuirasse(a,j+2),Cuirasse(a,j+3),t*9-j)+Sortie(a)*.003f;
            },.005f,0xae7037);
            for(int j=0;j<4;j++){
                float a=s*(.51f+.196f*j);
                f.Ball(Cuirasse(a,2)+Sortie(a)*.001f,V.one*.005f,OrGarde,Or,6);
            }
        }

        // Le col rembourré monte derrière la nuque et s'ouvre sous le menton.
        V Col(float a,float t){
            float x=Sin(a),z=Cos(a),ouvert=Max(0,z);
            float r=.15f+.018f*t+.009f*Sin(t*PI);
            float y=.499f+.109f*t-(.035f+.079f*t)*Pow(ouvert,4);
            return P(r*x,y,(.135f+.018f*t)*z-.011f*t);
        }
        f.Galbe(48,6,(a,j)=>Col(a,j/6f),0xffeee3,Teinte);
        f.Galbe(48,4,(a,j)=>Col(a,1-j*.25f)-Sortie(a)*.021f,0x926262,Teinte);
        JoncGarde(f,48,t=>Col(t*2*PI,1)-.01f*Sortie(t*2*PI),.012f,0xffcbb7,Teinte);
        JoncGarde(f,48,t=>Col(t*2*PI,.78f),.002f,0xfdca88,Toile);
        for(int j=0;j<48;j++){
            float a=j*PI/24,b=(j+1)*PI/24;
            f.Face(Cuirasse(a,11),Cuirasse(b,11),Col(b,.43f),Col(a,.43f),0xc48274,Teinte,V.up);
        }

        for(int s=-1;s<=1;s+=2){
            V Cape(float t,float k)=>P(s*(.173f+.034f*k),.502f+.037f*Sin(t*2.97f),.116f-.174f*t);
            V boucle=P(s*.173f,.508f,-.058f);
            f.Rod(boucle+V.forward*.008f,boucle-V.forward*.014f,.019f,.017f,OrGarde,DorureGarde,12);
            f.Ball(boucle-V.forward*.014f,P(.012f,.012f,.006f),0xffcc79,Or,8);
            for(int j=0;j<9;j++){
                float a=j/9f,b=(j+1)/9f;
                f.Face(Cape(a,-1),Cape(a,1),Cape(b,1),Cape(b,-1),0xffe5d5,Teinte,V.up);
                f.Rod(Cape(a,-1),Cape(b,-1),.006f,.006f,0xffd2ba,Teinte,6,false);
            }
            V p=P(.174f*s,.5f,.116f);
            V d=P(.36f*s,.18f,1).normalized;
            f.Rod(p-d*.027f,p+d*.006f,.043f,.039f,CreuxGarde,Peausserie,16);
            f.Rod(p+d*.005f,p+d*.015f,.039f,.037f,OrGarde,DorureGarde,16);
            f.Rod(p+d*.014f,p+d*.018f,.031f,.028f,0xa96629,Or,16);
            f.Ball(p+d*.021f,P(.024f,.024f,.013f),0xc9e4ed,55,12,R(-9,s*18));
        }
        Broche(f);
    }
    // Le centre du fermoir est dans le repère du buste. Les galons rejoignent
    // les deux oreilles du serti et la pointe rejoint la nervure du plastron.
    static void Broche(Forme f){
        V centre=P(0,.476f,.185f);
        const int taille=12;
        V Facette(int k,float largeur,float z){
            float a=2*PI*k/taille,x=Sin(a),y=Cos(a);
            float b=1-.216f*Abs(y);
            return centre+P(x*.031f*b*largeur,y*.039f*largeur,z);
        }
        void Taille(V a,V b,V c,int col,int mat){
            V normale=V.Cross(b-a,c-a).normalized;
            f.Tri(a,b,c,col,mat,normale.z<0?-normale:normale);
        }
        for(int k=0;k<taille;k++){
            V Coin(int j,int n){
                float r=n==0?1.15f:n==1?1.345f:n==2?1.223f:n==3?1.09f:.967f;
                float z=n==0?-.018f:n==1?.002f:n==2?.010f:n==3?.013f:.008f;
                return Facette(j,r,z);
            }
            for(int n=0;n<4;n++){
                int couleur=n==0?0x61361d:n==1?0xd88931:n==2?0xffd67a:0x502719;
                V a=Coin(k,n),b=Coin(k+1,n),c=Coin(k+1,n+1),d=Coin(k,n+1);
                Taille(a,b,c,couleur,DorureGarde);
                Taille(a,c,d,couleur,DorureGarde);
            }
            V pied=Facette(k,1,.009f),voisin=Facette(k+1,1,.009f);
            V couronne=Facette(k,.779f,.019f),suite=Facette(k+1,.779f,.019f);
            V table=Facette(k,.526f,.023f),autre=Facette(k+1,.526f,.023f);
            V mi=(couronne+suite)*.5f+V.forward*.0022f;
            Taille(pied,voisin,mi,0xbde7ff,57);
            Taille(pied,mi,couronne,k%2==0?0x96b1de:0xedffea,57);
            Taille(voisin,mi,suite,k%2==0?0xfafffc:0x97cdfa,57);
            Taille(couronne,mi,table,0x93b2cb,57);
            Taille(suite,autre,mi,0xdaeeff,57);
            Taille(mi,table,autre,0xf2fcff,57);
            Taille(table,autre,centre+V.forward*.023f,0xfaffff,57);
        }
        for(int s=-1;s<=1;s+=2){
            // Deux volutes latérales s'aplatissent pour rejoindre le cuir du gorgerin.
            V Oreille(float t)=>centre+P(s*(.036f+.028f*Sin(PI*t)),
                       .021f*(2*t-1)+.007f*Sin(PI*t),.002f-.007f*Sin(PI*t));
            f.BordLisse(26,i=>Oreille(i/26f),.0023f,0xffca64,DorureGarde,8);
            f.Ball(centre+P(s*.049f,.005f,.003f),P(.0052f,.0052f,.0045f),0xffcc74,DorureGarde,10);
            foreach(int t in new[]{-1,1}){
                V prise=centre+P(s*.025f,t*.022f,.012f);
                f.Rod(prise+P(s*.007f,t*.004f,-.006f),prise,.003f,.0022f,OrGarde,DorureGarde,8);
                f.Ball(prise,V.one*.0031f,0xffdf85,DorureGarde,8);
            }
        }
    }

    static void MancheGarde(Forme f,int s){
        // La maille continue de part et d'autre du coude et glisse sous le canon.
        f.Loft(0x544e4e,MaillesGarde,18,
            (-.476f,.039f,.042f,0),(-.406f,.058f,.06f,.002f),(-.375f,.061f,.064f,.002f),
            (-.344f,.062f,.066f,-.003f),(-.323f,.064f,.068f,-.005f),(-.302f,.062f,.064f,-.008f),
            (-.29f,.061f,.064f,-.009f),(-.271f,.063f,.063f,-.005f),(-.251f,.061f,.064f,0),
            (-.218f,.064f,.074f,.004f),(-.173f,.073f,.081f,.005f),(-.12f,.078f,.082f,0),
            (-.061f,.093f,.092f,0),(.008f,.094f,.091f,0),(.055f,.059f,.06f,0));
        for(int k=0;k<2;k++){
            float y=k==0?-.167f:-.31f,r=k==0?.089f:.075f;
            f.Band(P(0,y,k==0?.003f:-.004f),r,.032f,CuirGarde,Peausserie,18);
            for(int j=-1;j<=1;j+=2)
                f.Ball(P(s*r*.67f,y,j*r*.748f),V.one*.006f,OrGarde,Or,6);
        }

        // Les deux lames inférieures entrent sous la précédente par leur sommet.
        // La maille reste visible dans le creux du bras.
        for(int lame=2;lame>=0;lame--){
            V Point(float a,float t){
                float x=Cos(a),z=s*Sin(a);
                float r=lame==0?.126f:lame==1?.115f:.101f;
                float rayon=lame==0?Sin(.012f+1.562f*t):.697f+.303f*Sin(t*1.47f);
                float y=lame==0?.018f+.102f*Cos(t*1.57f):.031f-.059f*(lame-1)-.083f*t;
                float exterieur=Max(0,x);
                float pointe=.011f*Abs(z)+.028f*exterieur+.024f*Pow(Abs(z),8);
                y-=rayon*(pointe+.021f*x);
                return P(s*(.015f+r*rayon*x),y,r*rayon*1.047f*z);
            }
            const int n=48;
            int rangs=lame==0?14:7;
            f.Galbe(n,rangs,(a,j)=>Point(a,j/(float)rangs),lame==0?BleuiGarde:0x383d50,AcierGarde);
            f.Galbe(n,2,(a,j)=>Point(a,1)*(1-.068f*j)+V.up*(.003f*j),
                CreuxGarde,Peausserie);
            JoncGarde(f,n,t=>Point(2*PI*t,1),lame==0?.009f:.007f);
            JoncGarde(f,n,t=>Point(2*PI*t,.867f),.0023f,0xffcf79);
            for(int j=-2;j<=2;j++){
                float a=j*.756f;
                f.Ball(Point(a,.808f),V.one*.0054f,0xffcb6b,Or,7);
                if(lame==0){
                    // Filet festonné en creux, à l'intérieur du rebord d'or.
                    JoncGarde(f,9,t=>Point(a+(t-.5f)*.756f,.809f-.117f*Sin(t*PI)),.0019f,0xb38c59);
                    JoncGarde(f,6,t=>Point(a+(t-.5f)*.43f,.82f-.078f*Sin(t*PI)),.00145f,0xe2b97c);
                }
            }
            if(lame==0){
                // Volutes des deux côtés de la crête et petites feuilles gravées.
                for(int signe=-1;signe<=1;signe+=2){
                    for(int branche=0;branche<2;branche++){
                        JoncGarde(f,23,t=>{
                            float theta=4.92f*t;
                            float r=.236f*(1-.86f*t);
                            return Point(signe*(.814f+branche*.734f+r*Cos(theta)),
                                   .591f-.424f*r*Sin(theta));
                        },.00168f,0xe6b86f);
                        JoncGarde(f,12,t=>Point(signe*(.11f+branche*.734f+.719f*t),
                                .529f-.218f*Sin(PI*t)+.058f*t),.00165f,0xb98e54);
                    }
                }
                JoncGarde(f,12,t=>Point(PI,t),.009f);
                JoncGarde(f,12,t=>Point(0,t),.004f,0xa87e4b);
                for(int j=-1;j<=1;j+=2){
                    // Paire de feuilles gravées de chaque côté de la nervure.
                    for(int k=0;k<2;k++){
                        JoncGarde(f,14,t=>{
                            float o=.04f+(k==0?.178f:.11f);
                            float az=j*(.05f+.92f*t+.15f*Sin(t*PI));
                            return Point(az,.634f-.132f*t-o*Sin(t*PI));
                        },.0016f,k==0?0xac8856:0xdbbb81);
                    }
                    float a=j*2.26f;
                    V p=Point(a,.7f);
                    f.Ball(p,V.one*.012f,OrGarde,Or,8);
                }
            }
        }
        // Cubitière à quatre pans, pointe inclinée vers l'extérieur du bras.
        V dos=P(.41f*s,0,-.912f),cote=P(.912f,0,.41f*s);
        V Coquille(float a,float r){
            float x=Sin(a),y=Cos(a);
            return P(0,-.29f,0)+dos*(.102f-.041f*r*r)+r*(cote*x*.069f+
                V.up*y*(.057f+.034f*Pow(Abs(y),5)))-dos*(.022f*x*x*r);
        }
        f.Galbe(16,4,(a,j)=>Coquille(-a,.008f+.248f*j),BleuiGarde,AcierGarde);
        JoncGarde(f,16,t=>Coquille(t*2*PI,1),.006f);
        for(int k=0;k<2;k++)JoncGarde(f,4,t=>Coquille(k*PI,t),.003f);
    }

    static void GanteletGarde(Forme f,int s){
        // Manchette conique fermée par deux courroies sur la face interne.
        f.Loft(CuirGarde,Peausserie,16,(-.252f,.044f,.05f,0),(-.175f,.05f,.056f,0),
            (-.102f,.062f,.068f,0),(-.071f,.066f,.071f,0));
        for(int j=0;j<2;j++){
            float y=j==0?-.101f:-.214f,r=j==0?.073f:.056f;
            f.Band(V.up*y,r,.025f,0x743725,Peausserie,18);
            f.Ball(P(-s*r*.76f,y,r*.66f),V.one*.006f,OrGarde,Or,7);
        }
        V Canon(float a,float t){
            float x=Cos(a),z=s*Sin(a),pointe=Pow(Max(0,x),9);
            float r=.051f+.023f*t+.009f*t*t+.006f*pointe;
            return P(s*r*x,-.244f+.166f*t+(.016f-.037f*t)*(1-pointe),r*z);
        }
        f.Galbe(24,7,(a,j)=>Canon(-a,j/7f),BleuiGarde,AcierGarde);
        for(int k=0;k<2;k++){
            JoncGarde(f,24,t=>Canon(t*PI*2,k),.006f);
            JoncGarde(f,24,t=>Canon(t*PI*2,k==0?.058f:.938f),.0017f,0xf5c36f);
            for(int j=-1;j<=1;j+=2)
                f.Ball(Canon(j*.78f,k==0?.12f:.881f),V.one*.005f,OrGarde,Or,6);
        }
        JoncGarde(f,9,t=>Canon(0,t),.0024f,0xf0b960);
        for(int k=-1;k<=1;k+=2){
            JoncGarde(f,9,t=>Canon(k*(.118f+.417f*t),.91f-.311f*Sin(PI*t)),.0018f,0xc59257);
        }

        f.Loft(CreuxGarde,Peausserie,16,(-.328f,.021f,.041f,0),(-.313f,.032f,.053f,0),
            (-.286f,.037f,.055f,.004f),(-.255f,.036f,.048f,0),(-.23f,.041f,.048f,0));
        V Main(float a,float t){
            float z=Cos(a),x=Sin(a);
            return P(.045f*x,-.243f-t*(.079f+.012f*Max(0,x*s)),.058f*z+.003f);
        }
        f.Galbe(18,4,(a,j)=>Main(a,1-.25f*j),BleuiGarde,AcierGarde);
        JoncGarde(f,18,t=>Main(t*PI*2,1),.004f);
        for(int j=-1;j<=1;j+=2)
            f.Ball(Main(PI*.5f*s+j*.63f,.76f),V.one*.0048f,OrGarde,Or,6);

        // Gant sombre entre les lames. Les articulations restent lisibles
        // même lorsque les doigts se referment vers la paume.
        for(int doigt=0;doigt<5;doigt++){
            bool pouce=doigt==4;
            float l=doigt==3?.061f:doigt==1?.084f:.077f;
            float r=pouce?.016f:.0118f-.00064f*doigt;
            V Axe(float t){
                if(pouce)return P(-s*(.012f+.045f*t),-.276f-.077f*t,.036f+.082f*t-.061f*t*t);
                return P(s*(.006f+.014f*t-(.048f+.003f*doigt)*t*t*t),
                    -.312f-l*t+.008f*t*t*t,.038f-.024f*doigt-.002f*doigt*t);
            }
            V Doigt(float a,float t,float marge){
                V d=(Axe(t+.002f)-Axe(t-.002f)).normalized;
                V x=V.Cross(V.forward,d).normalized;
                V z=V.Cross(d,x);
                float rayon=r*(1-.122f*t)+marge;
                if(t>.94f)rayon*=Sqrt(Max(.001f,(1-t)/.06f));
                return Axe(t)+(x*Cos(a)+z*Sin(a))*rayon;
            }
            f.Galbe(8,12,(a,j)=>Doigt(a,j/12f,0),CreuxGarde,Peausserie);
            for(int k=0;k<3;k++){
                float depart=.085f+k*.296f;
                f.Galbe(8,3,(a,j)=>Doigt(a,depart+j*.083f,.0016f),k==0?0x5a5562:BleuiGarde,AcierGarde);
                if(k!=1)JoncGarde(f,8,t=>Doigt(t*PI*2,depart+.231f,.0017f),.00135f,0xbd8b4d);
            }
        }
    }
 }
}
