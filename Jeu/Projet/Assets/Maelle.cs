using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 // Anatomie simplifiée. Le cycle de marche suit les mètres parcourus sur le quai.
 internal sealed partial class Maelle {
    const int Nuit=0x261824,Teck=0x6b3427,Cuir=0x90432a,Couture=0xe49650,Bronze=0xb6692d,Fil=0xf7b747,Grelot=0xffdc80,
      Curry=0xf4b07e,Sable=0xf1b283,Lin=0xffda9b,Denim=0x343043,Tunique=0x245f61,Velours=0x135762,Ecarlate=0xad1637;
    const int Peausserie=5,Cheveux=8;
    const float ReculCou=.033f;
    readonly Transform bassin,buste,tete,ceinture;
    internal readonly bool garde;
    Transform pan,rabat;
    readonly Transform[] pans=new Transform[2];
    readonly Transform[] cuisse=new Transform[2],mollet=new Transform[2],pied=new Transform[2],bras=new Transform[2],avant=new Transform[2],meches=new Transform[5];
    readonly OmbresMaelle mat;float phase,mix,run;
    static readonly int CentreTete=Shader.PropertyToID("_CentreTete");
    static readonly int AnglePortrait=Shader.PropertyToID("_AnglePortrait");
    // Bassin et tête ont des échelles différentes. La direction est calculée
    // avant projection, dans le repère de la tête, sans déformer l'angle.
    internal static Vector4 PoidsPortrait(V vue){
        float horizontal=Sqrt(vue.x*vue.x+vue.z*vue.z);
        if(horizontal<.0001f)return Vector4.zero;
        float x=vue.x/horizontal,z=vue.z/horizontal;
        float pole=SmoothStep(0,1,InverseLerp(.21f,.83f,horizontal));
        float visible=pole*SmoothStep(0,1,InverseLerp(-.379f,-.008f,z));
        float profil=SmoothStep(0,1,InverseLerp(.74f,.992f,Abs(x)));
        float biais=SmoothStep(0,1,InverseLerp(.055f,.665f,Abs(x)));
        return new Vector4(visible*(1-biais),visible*biais*(1-profil),visible*profil,x);
    }
    internal void PoserPortrait(Camera camera){
        if(!tete||!mat.tissu||!tete.gameObject.activeInHierarchy)return;
        V vue=camera.orthographic?-camera.transform.forward:(camera.transform.position-tete.position).normalized;
        mat.tissu.SetVector(CentreTete,tete.position);
        // Les ombres de contact du décor ne doivent pas cerner le blanc des yeux.
        V pivot=camera.transform.InverseTransformPoint(tete.TransformPoint(P(0,-.036f,.077f)));
        Shader.SetGlobalVector("_ZoneMaelle",new Vector4(pivot.x,pivot.y,pivot.z,1));
        mat.tissu.SetVector(AnglePortrait,PoidsPortrait(tete.InverseTransformDirection(vue)));
    }
    static readonly int Iris=Shader.PropertyToID("_Regard");
    // Deux temps de fermeture et une réouverture plus lente. Les deux yeux suivent le même point.
    static float Cligner(float t,float instant){
        float delta=t-instant;
        return 1-SmoothStep(0,1,Clamp01((Abs(delta)-.018f)/(delta<0?.073f:.126f)));
    }
    internal static Vector4 Expression(float t,float marche){
        float p=Repeat(t,10.2f);
        float battement=Max(Cligner(p,.62f),Max(Cligner(p,4.15f),Cligner(p,7.12f)));
        float Fixer(float debut,float fin)=>SmoothStep(0,1,InverseLerp(debut,debut+.118f,p))
                                          -SmoothStep(0,1,InverseLerp(fin,fin+.147f,p));
        float a=Fixer(.61f,2.38f),b=Fixer(3.14f,4.11f),c=Fixer(5.69f,7.07f),d=Fixer(8.16f,9.71f);
        // Les deux yeux observent un même point avant le mouvement de la tête.
        float x=-9.66f*a+9.42f*b-6.85f*c+8.61f*d+.39f*Sin(2.2f*t)-3.23f;
        float y=-.73f*a-.7f*b-.94f*c+.74f*d+.25f*Sin(1.37f*t)-.86f;
        // La joue monte après le regard, puis le coin de la bouche se détend.
        float sourire=Lerp(.32f+.124f*Sin(t*1.18f-.6f)+.58f*Fixer(1.01f,2.63f)
                           +.34f*Fixer(6.25f,7.32f)+.32f*Fixer(8.55f,9.81f),.22f,marche);
        return new Vector4(x*(1-.52f*marche),y-.83f*marche,battement,sourire);
    }
    static void Anneau(Forme f,float y,float r,float d,int c,int m=Or){
        f.Loft(c,m,24,(y-d/2,r*.97f,r*.86f,0),(y,r,r*.89f,0),(y+d/2,r*.963f,r*.86f,0));
    }
    // Les sangles sont plaquées sur les mêmes coupes que la tunique et gardent
    // une épaisseur aux bords, y compris au passage de l'épaule.
    static readonly (float y,float x,float z,float dz)[] sectionsHabit={
        (.043f,.21f,.119f,0),(.16f,.144f,.109f,0),(.254f,.161f,.112f,0),
        (.302f,.196f,.132f,.008f),(.37f,.224f,.15f,.019f),(.416f,.231f,.146f,.015f),
        (.465f,.234f,.125f,.008f),(.507f,.206f,.111f,0),(.529f,.166f,.102f,0),
        (.546f,.094f,.084f,0)
    };
    static V Coupe(float x,float y,int sens,float epaisseur){
        int i=0;
        while(i<sectionsHabit.Length-2&&y>sectionsHabit[i+1].y)i++;
        var a=sectionsHabit[i];var b=sectionsHabit[i+1];
        float t=InverseLerp(a.y,b.y,y);
        float k=x/Lerp(a.x,b.x,t);
        return P(x,y,Lerp(a.dz,b.dz,t)+sens*(epaisseur+Lerp(a.z,b.z,t)*Sqrt(Max(0,1-k*k))));
    }
    static void Bandouliere(Forme f,int sens,float x1,float x2,int ton,float haut){
        int n=26;
        V Bord(float u,float l,float h=0){
            float y=Lerp(.497f,.202f,u);
            return Coupe(Lerp(x1,x2,u)+l*.031f,y,sens,haut+.005f*(1-l*l)+h+.014f*Pow(u,8));
        }
        for(int j=0;j<n;j++){
            float u=(float)j/n,v=(float)(j+1)/n;
            for(int k=-2;k<2;k++){
                float a=k*.5f,b=(k+1)*.5f;
                var p=Bord(u,a);var q=Bord(u,b);var r=Bord(v,b);var w=Bord(v,a);
                f.Face(p,q,r,w,T(ton,k==-2||k==1?.87f:1),Peausserie,sens*V.Cross(r-p,q-w).normalized);
            }
            for(int s=-1;s<=1;s+=2){
                V p=Bord(u,s),q=Bord(v,s);
                f.Face(p,q,q-V.forward*(sens*.012f),p-V.forward*(sens*.012f),0x482422,Peausserie,V.right*s);
                f.Rod(p,q,.0027f,.0027f,0xad6841,Peausserie,5,false);
                f.Rod(Bord(u,.72f*s,.002f),Bord(Lerp(u,v,.53f),.72f*s,.002f),.00124f,.00124f,0xe7b86b,Toile,4,false);
            }
        }
        foreach(float u in new[]{.088f,.185f,.795f,.903f})
            f.Ball(Bord(u,0,.003f),P(.0068f,.0068f,.0042f),Fil,Or,9);
    }
    void Pourpoint(Forme f,bool armure){
        if(!armure){
        // Le lin rentre sous les clavicules, entre les deux revers en V.
        f.Galbe(64,sectionsHabit.Length-1,(angle,j)=>{
            var r=sectionsHabit[j];
            float x=r.x*Sin(angle),z=r.z*Cos(angle)+r.dz;
            float presDuCou=SmoothStep(0,1,InverseLerp(.466f,.535f,r.y))*
                            SmoothStep(0,1,InverseLerp(.162f,.102f,Abs(x)))*
                            SmoothStep(0,1,InverseLerp(-.012f,.048f,z));
            return P(x,r.y-.018f*presDuCou,z-.035f*presDuCou);
        },0x286368,Toile);
        }
        // Une seule surface relie la pointe de l'encolure à la mâchoire.
        var col=new (float y,float x,float z,float dz)[]{(.39f,.013f,.124f,.036f),(.411f,.044f,.131f,.038f),
            (.435f,.073f,.13f,.031f),(.462f,.111f,.125f,.022f),
            (.483f,.128f,.118f,.016f),(.507f,.138f,.114f,.014f),
            (.522f,.132f,.104f,.010f),(.534f,.112f,.094f,.007f),
            (.546f,.091f,.084f,.005f),(.559f,.072f,.074f,.003f),
            (.571f,.061f,.066f,.001f),(.581f,.055f,.061f,.0f),
            (.592f,.051f,.057f,-.0006f),(.604f,.049f,.0545f,-.0005f),
            (.615f,.048f,.0535f,.0005f),(.626f,.048f,.054f,.002f),
            (.647f,.049f,.056f,.006f),(.659f,.05f,.059f,.008f),(.671f,.052f,.061f,.009f),(.68f,.053f,.065f,.008f),(.69f,.057f,.071f,.007f),(.707f,.061f,.077f,.004f),(.721f,.063f,.078f,.002f)};
        // La pente reste continue sur la gorge. Une arête sur un anneau
        // entier projetterait une fausse ombre horizontale sous le menton.
        Vector4 Point(int k){
            var r=col[Clamp(k,0,col.Length-1)];
            // La base du cou ne bouge pas. Répartir le raccourcissement
            // entre les clavicules et la naissance du menton.
            float u=SmoothStep(0,1,InverseLerp(.535f,.675f,r.y));
            float ampleur=.0033f*Sin(u*PI);
            return new Vector4(r.x+ampleur,r.y-ReculCou*u,r.z+ampleur*.52f,r.dz);
        }
        f.Galbe(64,3*(col.Length-1),(angle,j)=>{
            int k=Min(j/3,col.Length-2);
            var a=Point(k-1);var b=Point(k);var c=Point(k+1);var d=Point(k+2);
            float u=j/3f-k;
            var r=b+.5f*u*(c-a+u*(2*a-5*b+4*c-d+u*(-a+3*b-3*c+d)));
            float x=r.x*Sin(angle),z=r.z*Cos(angle)+r.w;
            float bord=SmoothStep(0,1,Min(1,Abs(x)*9.5f));
            float clavicule=Exp(-Pow((r.y-.539f)/.038f,2))*Max(0,Cos(angle));
            return P(x,r.y+.009f*clavicule*bord,z+.005f*clavicule*bord);
        },Sable,Cou);
        if(armure){
            PlastronGarde(f);
            return;
        }
        f.Loft(Teck,Peausserie,32,(.048f,.218f,.127f,0),(.144f,.167f,.123f,0),
            (.179f,.16f,.119f,0),(.202f,.166f,.127f,0),(.215f,.167f,.128f,0));
        f.Loft(0xcc8245,Peausserie,32,(.2f,.167f,.128f,0),(.206f,.169f,.13f,0));
        for(int s=-1;s<=1;s+=2){
            // Passepoils cintrés et petits points de fil de lin.
            V FilDeLin(float t,float dx){
                float y=.21f+.291f*t;
                return Coupe(s*(.096f+.055f*t+.014f*Sin(t*PI)+dx),y,1,.003f);
            }
            for(int i=0;i<22;i++){
                float t=i/22f,u=(i+1)/22f;
                f.Rod(FilDeLin(t,0),FilDeLin(u,0),.0036f,.0036f,0x163a41,Toile,5,false);
                f.Rod(FilDeLin(t,-.006f),FilDeLin(t+.026f,-.006f),.0015f,.0015f,0xdeb976,Toile,5,false);
            }
            Bandouliere(f,-1,s*.152f,-s*.115f,Teck,s==1?.012f:.005f);
            V Epaule(float a,float b)=>P(s*(.165f+b),.489f+.046f*Sin(a*PI),.091f*Cos(a*PI)-.003f);
            for(int j=0;j<18;j++){
                float a=j/18f,b=(j+1)/18f;
                V p=Epaule(a,-.03f),q=Epaule(a,.03f),r=Epaule(b,.03f),v=Epaule(b,-.03f);
                f.Face(p,q,r,v,Teck,Peausserie,s*V.Cross(q-v,r-p).normalized);
                for(int k=-1;k<=1;k+=2)
                    f.Rod(Epaule(a,k*.03f),Epaule(b,k*.03f),.004f,.004f,0xc8834c,Peausserie,6,false);
            }
            // Le revers descend en V jusque sous la broche. Un liseré souligne le pli.
            V Col(float u,float v){
                float a=PI*u;
                float y=.481f+.035f*Sin(a)-.099f*Pow(u,5)+
                    v*(.098f-.082f*Pow(u,4)+.01f*Cos(a*3)+.009f*s*Sin(a));
                float pli=.0065f*Sin(a*3.1f+.42f*s)*v*v;
                float x=(.133f+.026f*v+pli)*Sin(a)-.011f*Pow(u,6);
                float z=-(.122f+.013f*v+pli)*Cos(a)+.054f*Pow(u,5);
                return P(s*x,y,z);
            }
            for(int i=0;i<30;i++){
                float a=i/30f,b=(i+1)/30f;
                for(int j=0;j<5;j++){
                    float t=j*.2f;
                    V l=Col(a,t),r=Col(b,t),q=Col(b,t+.2f),h=Col(a,t+.2f);
                    f.Face(l,r,q,h,T(0xfff2e5,.69f+t*.413f),Teinte,-s*V.Cross(r-h,q-l).normalized);
                }
                f.Rod(Col(a,1),Col(b,1),.0046f,.0046f,0xffdbc4,Teinte,6,false);
                f.Rod(Col(a,.912f),Col(b,.912f),.00125f,.00125f,0xd99b53,Or,5,false);
                if(i<25){
                    V l=Col(a,.811f),r=Col(Lerp(a,b,.54f),.811f);
                    f.Rod(l,r,.00115f,.00115f,0xffcb7b,Toile,4,false);
                }
            }
        }
        // Baudrier diagonal de l'épaule cuirassée à la ceinture.
        Bandouliere(f,1,.159f,-.118f,0x82402b,.011f);
        Bandouliere(f,1,-.151f,.119f,Teck,.004f);
        for(int s=-1;s<=1;s+=2){
            V p=Coupe(s*.131f,.471f,1,.016f);
            f.Ball(p,P(.015f,.016f,.007f),Bronze,Or,9);
            f.Ball(p+V.forward*.005f,P(.009f,.01f,.005f),Grelot,Or,9);
        }
        V axe=P(.012f,.361f,.184f);
        f.Rod(axe-V.forward*.021f,axe,.041f,.041f,Bronze,Or,26);
        f.Rod(axe,axe+V.forward*.006f,.041f,.035f,Grelot,Or,26);
        f.Ball(axe+V.forward*.007f,P(.029f,.029f,.01f),0x255157,Or,18);
        f.Ball(axe+V.forward*.014f,P(.019f,.019f,.008f),0x2ec3ba,Or,16);
        for(int j=0;j<8;j++){
            float a=j*PI*.25f;
            f.Ball(axe+P(.034f*Sin(a),.034f*Cos(a),.006f),V.one*.0034f,Bronze,Or,6);
        }
        f.Ball(P(0,.34f,-.154f),P(.038f,.038f,.014f),Bronze,Or,18);
        f.Ball(P(0,.34f,-.161f),P(.032f,.032f,.012f),Grelot,Or,16);
        f.Ball(P(0,.34f,-.167f),P(.021f,.021f,.012f),0x23626c,Or,12);
    }
    // De petits rabats sur la ceinture accompagnent les pans du tabard.
    static void Rabats(Forme f){
        for(int j=-3;j<=3;j++){
            float angle=j*.39f;
            V Largeur(float a,float t){
                float arc=angle+a*(.177f+.006f*t);
                float b=.008f+.014f*Pow(t,3);
                return P((.221f+b)*Sin(arc),.033f-.103f*t+
                    t*t*(.012f*Abs(a)-.018f*Cos(j*2)), -(.16f+b)*Cos(arc));
            }
            for(int k=-3;k<=2;k++){
                float u=k/3f,v=(k+1)/3f;
                for(int h=0;h<4;h++){
                    float a=h/4f,b=(h+1)/4f;
                    V t=Largeur(u,a),d=Largeur(v,a),p=Largeur(v,b),w=Largeur(u,b);
                    f.Face(t,d,p,w,j%2==0?0x74402b:0x5e3228,Peausserie,V.Cross(d-w,p-t).normalized);
                }
                f.Rod(Largeur(u,1),Largeur(v,1),.0034f,.0034f,0xd89050,Peausserie,5,false);
            }
            for(int k=-1;k<=1;k+=2){
                f.Rod(Largeur(k,0),Largeur(k,1),.0033f,.0033f,0xc77742,Peausserie,5,false);
                f.Ball(Largeur(.59f*k,.21f),V.one*.0065f,Fil,Or,8);
            }
            f.Ball(Largeur(0,.73f),V.one*.0095f,Fil,Or,9);
        }
        // Sacoche à soufflet, sur la hanche droite sous le marteau.
        f.Repere(P(.232f,-.049f,-.072f),112);
        f.Loft(0x7e422a,Peausserie,24,(-.108f,.061f,.031f,0),(-.092f,.097f,.054f,0),
            (-.06f,.105f,.064f,0),(.058f,.094f,.058f,0),(.083f,.083f,.041f,0));
        f.Bloc(P(0,.068f,0),P(.174f,.032f,.086f),.014f,Teck,Peausserie);
        V Sac(float a,float t)=>P(a*(.093f-.009f*t),.073f-.103f*t+.031f*Abs(a*a)*t,
            .06f+.011f*t-.057f*Pow(Abs(a),2.56f));
        for(int j=0;j<16;j++){
            float u=j*.125f-1,v=u+.125f;
            V l=Sac(u,1),r=Sac(v,1);
            f.Face(Sac(u,0),l,r,Sac(v,0),0x673324,Peausserie);
            f.Rod(l,r,.004f,.004f,0xc98450,Peausserie,5,false);
            f.Rod(Sac(u,.9f),Sac(u+.068f,.9f),.0011f,.0011f,Lin,Toile,5,false);
        }
        f.Ball(Sac(0,.71f),P(.017f,.018f,.009f),Fil,Or,14);
        f.Repere(V.zero);
    }
    public Maelle(Transform corps,Material couleur,System.IO.BinaryWriter export=null,bool armure=false){
        garde=armure;
        mat=new OmbresMaelle(couleur,export,garde);
        Emailler();
        foreach(Transform enfant in corps)enfant.gameObject.SetActive(false);
        bassin=Node("Bassin",corps,P(0,.84f,0));
        bassin.localScale=P(.854f,1,.912f);
        buste=Node("Buste",bassin,V.zero);
        var f=new Forme();
        f.Loft(garde?0x342b30:Denim,garde?53:Toile,22,(-.138f,.135f,.084f,0),(-.076f,.215f,.139f,0),(.03f,.21f,.13f,-.01f),(.144f,.16f,.104f,0));
        f.Finish("Haut-de-chausses",bassin,mat);
        f=new Forme();
        Pourpoint(f,garde);
        f.Finish(garde?"Cuirasse de la garde":"Pourpoint de laine et col croisé",buste,mat);
        f=new Forme();
        if(garde)CeinturonGarde(f);
        else CeinturonRoute(f);
        ceinture=f.Finish("Ceinturon",bassin,mat,P(0,.089f,0));
        if(garde){ArmerHanches();Suspendre();}else Jupes();
        for(int i=0;i<2;i++)Membres(i,i*2-1);
        tete=Node("Tête",buste,P(0,.765f-ReculCou,.022f));
        tete.localScale=P(.804f,.843f,.835f);
        Visage();
        BouclesMobiles();
        Pas(0,0,0);
    }
    static void CeinturonRoute(Forme f){
        f.Loft(Teck,Peausserie,24,(-.045f,.235f,.158f,0),(.048f,.207f,.146f,0));
        f.Loft(Couture,0,24,(.035f,.219f,.152f,0),(.046f,.215f,.154f,0));
        f.Loft(Couture,0,24,(-.05f,.24f,.161f,0),(-.038f,.239f,.16f,0));
        for(int s=-1;s<=1;s+=2){
            f.Box(P(.181f*s,-.002f,-.092f),P(.084f,.108f,.052f),Cuir,Peausserie,R(0,-44*s));
            f.Box(P(.163f*s,.01f,.106f),P(.066f,.114f,.043f),Teck,Peausserie,R(0,41*s));
            f.Ball(P(.187f*s,.012f,.128f),V.one*.013f,Fil,Or,9);
            f.Box(P(s*.055f,0,.161f),P(.018f,.084f,.022f),Fil,Or);
            f.Box(P(0,s*.043f,.161f),P(.123f,.016f,.022f),Fil,Or);
            f.Box(P(s*.167f,0,-.113f),P(.031f,.117f,.045f),Bronze,Or,R(0,-42*s));
        }
        f.Box(P(.021f,0,.174f),P(.082f,.012f,.02f),Grelot,Or);
        Rabats(f);
        f.Rod(P(-.211f,.061f,0),P(-.304f,-.19f,-.118f),.045f,.032f,Teck,Peausserie,12);
        f.Rod(P(-.195f,.092f,.032f),P(-.176f,.185f,.076f),.024f,.018f,Fil,Or);
        f.Bar(P(-.266f,.049f,0),P(-.138f,.084f,0),.027f,Fil,Or);
        // Bourse, boucle et petit marteau à panne plate.
        for(int i=-1;i<=1;i+=2){
            f.Box(P(.08f*i,-.003f,-.16f),P(.013f,.076f,.023f),Bronze,Or);
            f.Box(P(0,.038f*i,-.164f),P(.153f,.011f,.025f),Fil,Or);
            f.Ball(P(.139f*i,.011f,-.134f),V.one*.012f,Fil,Or);
        }
        // Deux passants à cheval sur la boucle fixent le double rang de cuir.
        for(int s=-1;s<=1;s+=2){
            float xx=.093f*s;
            f.Bar(P(xx,.048f,-.168f),P(xx,-.05f,-.178f),.027f,Teck,Peausserie,.023f);
            for(int k=-1;k<=1;k+=2){
                f.Ball(P(xx,k*.029f,-.187f),V.one*.005f,Fil,Or,8);
                f.Rod(P(xx+.012f*k,.05f,-.179f),P(xx+.012f*k,-.05f,-.19f),.0016f,.0016f,Couture,Toile,5);
            }
        }
        V manche=P(.156f,.079f,-.142f),outil=P(.279f,-.123f,-.299f);
        V bois=outil-manche;
        Q angle=Q.LookRotation(bois,V.right);
        f.Rod(manche,outil,.023f,.022f,0x9d5931,Peausserie,16);
        for(int i=0;i<5;i++){
            V ray=angle*P(.0216f*Cos(i*PI*.4f),.0216f*Sin(i*PI*.4f),0);
            f.Rod(manche+bois*.21f+ray,manche+bois*.91f+ray,.0013f,.001f,Teck,Peausserie,5,false);
        }
        f.Rod(manche+bois*.164f,manche+bois*.31f,.033f,.033f,Bronze,Or,14);
        f.Bar(P(.19f,.045f,-.123f),manche+bois*.226f,.042f,Cuir,Peausserie,.024f);
        foreach(float u in new[]{.144f,.295f,.746f})f.Rod(manche+bois*u,manche+bois*(u+.024f),.035f,.035f,Fil,Or,16);
        // La tête du marteau présente des chanfreins et un œil autour du manche.
        Q tourne=R(9,8,27);
        f.origin=outil;f.axes=tourne;
        f.Bloc(V.zero,P(.161f,.092f,.088f),.011f,0x783f23,Or);
        for(int i=-1;i<=1;i+=2){
            f.Bloc(P(i*.074f,0,0),P(.048f,.099f,.103f),.009f,0xeeab46,Or);
            f.Bloc(P(i*.048f,0,0),P(.01f,.096f,.096f),.004f,0xb17537,Or);
            f.Bloc(P(i*.099f,0,0),P(.008f,.082f,.086f),.003f,0xa86a3e,Or);
            f.Bloc(P(i*.104f,0,0),P(.008f,.073f,.076f),.003f,0xc79457,Or);
        }
        f.Ball(P(0,.002f,-.046f),V.one*.014f,Fil,Or,10);
        f.Repere(V.zero);
    }
    // Les plis et leur liseré suivent la même surface, jusque dans les retours de l'ourlet.
    static void Etoffe(Forme f,System.Func<float,float,V> pos,int sens,int couleur,int n=24){
        const int m=16;
        for(int i=0;i<n;i++){
            float a=(float)i/n,b=(float)(i+1)/n;
            for(int j=0;j<m;j++){
                float t=(float)j/m,r=(float)(j+1)/m;
                V p=pos(a,t),q=pos(b,t),h=pos(b,r),g=pos(a,r);
                V normal=sens*V.Cross(q-g,h-p).normalized;
                float ombre=.77f+.20f*SmoothStep(0,1,t*2)+.038f*Cos(a*17+t);
                f.Face(p,q,h,g,T(couleur,ombre),Teinte,normal);
                if(i==0||i==n-1)f.Rod(i==0?p:q,i==0?g:h,.004f,.004f,Couture,Toile,6,false);
                if(j==m-1){
                    f.Rod(g,h,.005f,.005f,Fil,Or,6,false);
                    V relief=.0025f*normal;
                    f.Rod(p+relief,q+relief,.0027f,.0027f,Couture,Toile,5,false);
                }
            }
        }
    }
    void Jupes(){
        var f=new Forme();
        V Drap(float a,float t){
            float biais=-.072f*t*t;
            float plis=(.011f*Sin(9*a+t)+.006f*Sin(15*a-t))*(.43f+.62f*t);
            float arrondi=.038f*a*a+.024f*t*Cos(3*a+1.1f);
            return P(biais+a*(.158f+.107f*t+.014f*Sin(t*PI)),
                -.598f*t+.102f*Abs(a+.47f)*t*t-.017f*Sin(5*a)*t*t,
                -.146f*t+arrondi+plis+.019f*(1-t));
        }
        Etoffe(f,(u,t)=>Drap(2*u-1,t),1,0xfff6ed,32);
        Ecusson(f,(x,y)=>Drap(x*1.31f,.559f-y*.564f)+V.back*.0048f,0xffe8bc,V.back,3);
        for(int s=-1;s<=1;s+=2)for(int j=1;j<22;j++){
            float t=j/24f;
            f.Rod(Drap(.91f*s,t)+V.back*.003f,Drap(.91f*s,t+.021f)+V.back*.003f,
                .002f,.002f,Couture,Toile,5,false);
        }
        pan=f.Finish("Tabard brodé",ceinture,mat,P(0,-.021f,-.18f));
        for(int s=-1;s<=1;s+=2){
            f=new Forme();
            V Plis(float u,float t){
                float arc=(u-.836f)*PI*.79f;
                float rayon=.107f+.116f*t;
                float galbe=.027f*Sin(8*u+1.5f*t)*t;
                float rentre=.033f*(1-u)*(1-u)*t;
                return P(s*((.039f+.146f*t+galbe)*Cos(arc)+t*.067f-.05f*Pow(t,6)-rentre),
                    -t*(.418f+.117f*(1-u)+.034f*Sin(3*arc)*t),
                    rayon*Sin(arc)-.062f*t+.026f*Sin(7*u+1.8f)*t+.032f*(1-t));
            }
            Etoffe(f,Plis,s,0xf9dfe4);
            pans[(s+1)/2]=f.Finish("Basque",ceinture,mat,P(.177f*s,-.014f,-.037f));
        }
        f=new Forme();
        V Devant(float u,float t){
            float a=2*u-1;
            return P(a*(.11f+.014f*t)-.014f*t*t,
                -t*(.508f-.061f*a*t+.006f*Sin(a*4)),.058f*t-.024f*a*a+.009f*Sin(7*a+t)+.011f*Cos(11*t-2.4f*a*a)*(1-t));
        }
        Etoffe(f,Devant,-1,0xffeee5);
        // Filet interrompu puis motif de losange au bas du panneau.
        for(int s=-1;s<=1;s+=2){
            V Ancre(float x,float y)=>Devant(.5f+s*x*.5f,y)+V.forward*.003f;
            for(int j=1;j<31;j++){
                float u=j/34f;
                f.Rod(Ancre(.896f,u),Ancre(.896f,u+.016f),.00134f,.00134f,0xffc06c,Toile,5,false);
            }
            V p=Ancre(.819f,.864f),q=Ancre(.913f,.898f),w=Ancre(.819f,.932f),l=Ancre(.725f,.898f);
            foreach(var pair in new[]{(p,q),(q,w),(w,l),(l,p)})
                f.Rod(pair.Item1,pair.Item2,.00196f,.00196f,0xd78c4e,Or,5,false);
        }
        rabat=f.Finish("Tablier",ceinture,mat,P(0,-.031f,.149f));
    }
    public V Appui(int i)=>pied[i].TransformPoint(P(0,-.088f,.039f));
    public void Visible(bool oui)=>bassin.gameObject.SetActive(oui);
    float avanceRepos;
    bool reposPose;

    // u = cycle normalisé d'un pied, début au contact du talon.
    // Les tangentes sont données en mètres par cycle de retour.
    static float Courbe(float a,float b,float v,float w,float h,float t){
        float k=t/h;
        return LerpUnclamped(a,b,k*k*(3-2*k))+t*(1-k)*((1-k)*v-k*w);
    }
    static V Cheville(float u,float appui,float cycle,float course){
        float avant=Lerp(.385f,.301f,course);
        float recul=avant-cycle*appui;
        float depart=Lerp(31,38,course);
        float arrivee=Lerp(-10,-5,course);
        // Deux pivots successifs. La semelle reste fixe entre le déroulé
        // du talon et le départ sur la pointe, même quand la botte s'incline.
        V Rouler(float z,float angle){
            float pied=angle<0?-.094f:.215f;
            float r=angle*Deg2Rad;
            float c=Cos(r),s=Sin(r);
            return P(z+pied*(1-c)+.098f*s,.098f*c+pied*s,angle);
        }
        if(u<appui){
            float k=u/appui;
            float angle=arrivee*(1-SmoothStep(0,1,k/.235f))+
                depart*SmoothStep(0,1,(k-.52f)/.48f);
            return Rouler(avant-cycle*u,angle);
        }
        V A=Rouler(recul,depart),D=Rouler(avant,arrivee);
        float v=(u-appui)/(1-appui),v0=-cycle*(1-appui);
        // Le talon remonte derrière le bassin, puis le genou mène le retour.
        float z1=Lerp(-.469f,-.541f,course),z2=Lerp(-.084f,-.213f,course);
        float z3=Lerp(.306f,.318f,course);
        float h1=Lerp(.245f,.407f,course),h2=Lerp(.171f,.378f,course);
        float h3=Lerp(.167f,.221f,course);
        float a1=Lerp(41,66,course),a2=Lerp(14,45,course);
        float vitesseRetour=Lerp(1.73f,2.31f,course);
        if(v<.21f)return P(
            Courbe(A.x,z1,v0,.27f,.21f,v),
            Courbe(A.y,h1,.37f,.201f,.21f,v),
            Courbe(depart,a1,0,28,.21f,v));
        if(v<.49f)return P(
            Courbe(z1,z2,.27f,vitesseRetour,.28f,v-.21f),
            Courbe(h1,h2,.201f,-.36f,.28f,v-.21f),
            Courbe(a1,a2,28,-143,.28f,v-.21f));
        if(v<.79f)return P(
            Courbe(z2,z3,vitesseRetour,.47f,.30f,v-.49f),
            Courbe(h2,h3,-.36f,Lerp(-.138f,-.68f,course),.30f,v-.49f),
            Courbe(a2,-4,-143,-52,.30f,v-.49f));
        return P(
            Courbe(z3,D.x,.47f,v0,.21f,v-.79f),
            Courbe(h3,D.y,Lerp(-.138f,-.68f,course),0,.21f,v-.79f)+.013f*Pow(Sin((v-.79f)*PI/.21f),2),
            Courbe(-4,arrivee,-52,0,.21f,v-.79f));
    }
    float ventCape,elanCape;
    public bool Pas(float t,float dt,float vitesse){
        int piedAvant=(int)(phase*2);
        float cible=SmoothStep(0,1,InverseLerp(.02f,1.48f,vitesse));
        mix=MoveTowards(mix,cible,dt*(cible>mix?6.3f:4.65f));
        run=MoveTowards(run,SmoothStep(0,1,InverseLerp(1.86f,4.46f,vitesse)),dt*4.7f);
        float cycle=Lerp(1.682f,2.752f,run);
        // Le bassin est aminci en profondeur. Convertir le trajet en mètres locaux
        // avant d'y poser la cheville. La phase reste en mètres du quai.
        float local=cycle/bassin.localScale.z;
        float appui=Lerp(.92f,.84f,run)/local;
        phase=Repeat(phase+dt*vitesse/(cycle*Max(.58f,mix)),1);
        float a=phase*2*PI;
        float sin=Sin(a),cos=Cos(a),doublePas=Sin(2*a),tissu=Sin(3*t);
        bool repos=mix==0&&run==0;
        bool garderJambes=repos&&reposPose;
        float tang=Sin(t*2.9f);
        float yMarche=.817f-.023f*Cos(2*a-.68f);
        float yCourse=.798f-.029f*Cos(2*a-1.87f);
        float y=Lerp(.871f,Lerp(yMarche,yCourse,run),mix);
        V PiedLocal(int i){
            V p=Cheville(Repeat(phase+.5f*i,1),appui,local,run);
            p=V.Lerp(P((i*2-1)*.071f,.098f,0),p,mix);
            float r=p.z*Deg2Rad;
            p.y=Max(p.y,.098f*Cos(r)+(p.z<0?-.094f:.215f)*Sin(r));
            return p;
        }
        V gauche=V.zero,droite=V.zero;
        if(!garderJambes){
            gauche=PiedLocal(0);droite=PiedLocal(1);
            // Baisser le bassin de quelques millimètres avant qu'un genou
            // ne se verrouille. Le pied conserve ainsi sa position au sol.
            float Limite(V p)=>p.y+Sqrt(Max(.01f,.7835f*.7835f-p.x*p.x));
            y=Min(y,Min(Limite(gauche),Limite(droite)));
            float roulis=Lerp(.012f,.005f,run);
            bassin.localPosition=P(-roulis*Sin(a+.39f)*mix,y,0);
        }
        // Contrapposto. Le regard part en premier. Les épaules, le menton et enfin
        // les mèches accusent le mouvement avec des temps de réponse différents.
        Vector4 regard=Expression(t,mix);
        float elan=Expression(t-.252f,0).x/14;
        float calme=1-mix, defi=calme*regard.w;
        float epaules=calme*(6.5f+1.37f*Sin(1.07f*t));
        float brasPas=Cos(a+.33f);
        buste.localRotation=R(1+mix*(3.5f+5.9f*run+.85f*Sin(2*a-1.46f))+tang*.68f,
                 -brasPas*mix*(5+2.45f*run)+epaules,Sin(a+.25f)*mix*2.25f-calme*3.6f);
        if(!garderJambes)ceinture.localRotation=R(0,5.6f*mix*brasPas,-1.5f*mix*Sin(a+.31f));
        tete.localRotation=R(-4.4f-5.1f*run*mix-1.14f*defi+calme*(.75f*Sin(1.34f*t)+2.77f),
            6.3f*brasPas*mix-epaules+calme*(10.32f*elan+1.85f*Sin(.81f*t)),
            1.09f*Sin(t*1.2f)+calme*(4.3f-1.63f*elan)+defi*1.81f);
        if(mat.tissu)mat.tissu.SetVector(Iris,regard);
        float souffle=8+mix*(12+11*run+8*doublePas)+Sin(4*t)*2.1f;
        if(!garde)pan.localRotation=R(souffle,6*tissu,4*tissu+mix*sin*9);
        // Les cinq pointes suivent la tête par leur racine. La marche
        // ajoute une petite oscillation déphasée, freinée quand elle s'arrête.
        for(int j=0;j<meches.Length;j++){
            float retard=.39f*j;
            float air=Sin(2.67f*t+retard)+.48f*Sin(4.27f*t-.91f*j);
            air+=calme*1.95f*(elan-Expression(t-.368f-.021f*j,0).x/14);
            float ressort=Sin(2*a-.58f-retard)*mix*(1.45f+1.64f*run);
            float rafale=Sin(1.61f*t-.7f*j)*SmoothStep(0,1,.5f+.5f*Sin(1.39f*t-.8f))*calme;
            if(j==2||j==3)ressort+=2.16f*rafale;
            float roulis=Sin(a-.7f*j)*mix*(1.04f+1.56f*run);
            meches[j].localRotation=R(.98f*air+ressort, .64f*air+.71f*roulis,
                .84f*Sin(2.48f*t-.9f*j)+roulis+.38f*ressort);
        }
        float avance=garderJambes?avanceRepos:0;

        float balancement=Sin(a-.38f),pli=Sin(2*a-.7f),vent=Sin(t*2.2f);
        for(int i=0;i<2;i++){
            int s=i*2-1;
            if(!garde)pans[i].localRotation=R(souffle-8+mix*s*6*balancement,s*7*mix,
                s*(1.5f+mix*(8+5*pli))+1.7f*vent);
            float u=Repeat(phase+.5f*i,1);
            // Une fois immobile, seules les articulations du haut et les étoffes respirent.
            if(!garderJambes){
                V cheville=i==0?gauche:droite;
                float z=cheville.x,h=y-cheville.y;
                float len=Min(.7859f,Sqrt(h*h+z*z)),aa=.404f,bb=.382f;
                float bend=Acos(Clamp((aa*aa+len*len-bb*bb)/(2*aa*len),-1,1))*Rad2Deg;
                float joint=180-Acos(Clamp((aa*aa+bb*bb-len*len)/(2*aa*bb),-1,1))*Rad2Deg;
                float hip=-Atan2(z,h)*Rad2Deg-bend;
                avance=Max(avance,-hip);
                cuisse[i].localRotation=R(hip,0,s*3*(1-mix));
                mollet[i].localRotation=R(joint);
                pied[i].localRotation=R(-hip-joint+cheville.z,s*6*calme);
            }
            float brasAngle=Cos(u*PI*2+.33f)*mix;
            Q epaule=R(5+(22+run*18)*brasAngle+mix*6,-s*6*mix,s*(16-3*mix+1.4f*tang));
            Q poignet=R(-15-mix*(13+40*run)+brasAngle*14,s*7*calme);
            // Une main se pose au-dessus de la ceinture, l’autre reste libre.
            if(!garde&&s<0&&calme>0){
                Q haut=R(24+.8f*tang,0,-39);
                Q bas=Q.FromToRotation(V.down,P(.485f,-.648f,.606f))*R(0,-22);
                float poids=SmoothStep(0,1,calme);
                epaule=Q.Slerp(epaule,haut,poids);
                poignet=Q.Slerp(poignet,Q.Inverse(haut)*bas,poids);
            }
            if(garde){
                // Au repos les deux poings encadrent les tassettes.
                epaule=R(4+(20+run*18)*brasAngle+mix*7,-s*8*mix,s*(10+mix*3+1.2f*tang));
                poignet=R(-10-mix*(17+42*run)+brasAngle*14,s*5*calme);
            }
            bras[i].localRotation=epaule;
            avant[i].localRotation=poignet;
        }
        reposPose=repos;
        if(repos)avanceRepos=avance;
        if(garde){
            AnimerHanches(avance,a,t);
            Balancer(t,a,mix);
            ventCape=Lerp(ventCape,mix,1-Exp(-dt*10.6f));
            elanCape=Lerp(elanCape,run,1-Exp(-dt*7.2f));
            AnimerCapeGarde(t,a,ventCape,elanCape);
        }
        else rabat.localRotation=R(-Max(3,avance-4)+1.5f*tissu,mix*6*sin,mix*6*cos);
        return mix>.32f&&piedAvant!=(int)(phase*2);
    }
 }
}
