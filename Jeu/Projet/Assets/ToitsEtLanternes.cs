using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Forme {
    // Chaque vitre est un seul panneau bombé. La nuance du verre suit ses sommets.
    public void VerreTaille(V a,V b,V c,V d,int bas,int haut){
        int i=pts.Count;
        Face(a,b,c,d,bas,Lumiere);
        colors[i+2]=colors[i+3]=C(haut);
    }
 }
 internal sealed partial class Rade {
    // Anneau forgé. Le plan passe par le crochet et le sommet du chapeau.
    static void AnneauSuspendu(Forme f,V moyeu,V droite,float rx,float ry,float fil,int ton){
        const int n=14,m=6;
        V profondeur=V.Cross(droite,V.up).normalized;
        V Point(int i,int j){
            float a=i*2*PI/n,b=j*2*PI/m;
            return moyeu+droite*(Cos(a)*(rx+fil*Cos(b)))+
                   V.up*(Sin(a)*(ry+fil*Cos(b)))+profondeur*(fil*Sin(b));
        }
        for(int i=0;i<n;i++)for(int j=0;j<m;j++)
            f.Face(Point(i,j),Point(i+1,j),Point(i+1,j+1),Point(i,j+1),ton,Or);
    }
    // Le centre du crochet est le point fixe de la potence.
    static void Fanal(Forme f,V attache,float taille,float lacet){
        const int fer=0x293249, acier=0x435269, noir=0x201b29, laiton=0xc9853e;
        var r=R(0,lacet);
        V haut=V.up*taille;
        V A(float y)=>attache+haut*y;
        V D(int i)=>r*R(0,90*i)*V.forward;
        V X(int i)=>r*R(0,90*i)*V.right;
        V Panneau(int i,float y,float largeur,float u)=>A(y)+taille*largeur*(D(i)+u*X(i));
        // Tranches carrées aux angles abattus, verre à quatre meneaux en Y.
        void Corps(float h0,float a,float h1,float b,int ton,float coin=.111f){
            float w=1-coin;
            for(int j=0;j<4;j++){
                V l=Panneau(j,h0,a,-w),d=Panneau(j,h0,a,w);
                V l1=Panneau(j,h1,b,-w),d1=Panneau(j,h1,b,w);
                f.Face(l,d,d1,l1,ton,Or);
                f.Face(d,Panneau(j+1,h0,a,-w),Panneau(j+1,h1,b,-w),d1,T(ton,1.12f),Or);
            }
        }
        // Embout inférieur, double corniche et base de la cage.
        f.Rod(A(-.934f),A(-.889f),.008f*taille,.034f*taille,fer,Or,8);
        f.Ball(A(-.883f),new V(.031f,.026f,.031f)*taille,laiton,Or,8);
        Corps(-.871f,.012f,-.831f,.057f,fer);
        Corps(-.831f,.057f,-.790f,.138f,fer);
        Corps(-.790f,.138f,-.778f,.153f,acier);
        Corps(-.778f,.153f,-.754f,.153f,fer);
        Corps(-.754f,.153f,-.739f,.13f,acier);
        Corps(-.739f,.13f,-.731f,.125f,laiton);
        float bas=-.736f,sommet=-.398f;
        for(int i=0;i<4;i++){
            V Vitre(float u,float v,float sur=0){
                float l=Lerp(.118f,.156f,v);
                return A(Lerp(bas,sommet,v))+(D(i)*(l+sur+.009f*(1-u*u)*4*v*(1-v))+X(i)*(u*l))*taille;
            }
            for(int k=0;k<2;k++){
                float u=k-1;
                void Verre(float t,float v,int m,int n){
                    f.VerreTaille(Vitre(u,t),Vitre(u+1,t),Vitre(u+1,v),Vitre(u,v),m,n);
                }
                Verre(0,.20f,0xff982b,0xffde69);
                Verre(.20f,.55f,0xffde69,0xfff5a0);
                Verre(.55f,.83f,0xfff5a0,0xffbd46);
                Verre(.83f,1,0xffbd46,0xe7762e);
            }
            V b=Vitre(.961f,0,.003f),h=Vitre(.961f,1,.005f);
            f.Rod(b,h,.022f*taille,.031f*taille,fer,Or,6);
            f.Rod(b,b+(h-b)*.106f,.028f*taille,.023f*taille,acier,Or,6);
            V noeud=Vitre(0,.615f,.011f);
            f.Bar(Vitre(0,.00f,.011f),noeud,.012f*taille,fer,Or);
            for(int c=-1;c<=1;c+=2)f.Bar(noeud,Vitre(c*.95f,.838f,.004f),.015f*taille,fer,Or);
            f.Ball(noeud,V.one*(.014f*taille),laiton,Or,6);
        }
        Corps(-.407f,.168f,-.394f,.176f,fer);
        Corps(-.394f,.176f,-.388f,.184f,laiton);
        Corps(-.388f,.184f,-.371f,.215f,noir);
        Corps(-.371f,.215f,-.347f,.211f,fer);
        Corps(-.347f,.211f,-.332f,.191f,acier);
        Corps(-.332f,.191f,-.294f,.129f,fer);
        Corps(-.294f,.129f,-.212f,.049f,0x37445b);
        Corps(-.212f,.049f,-.188f,.043f,noir);
        Corps(-.188f,.043f,-.171f,.079f,acier,.25f);
        Corps(-.171f,.079f,-.145f,.074f,fer,.25f);
        Corps(-.145f,.074f,-.103f,.018f,acier,.25f);
        f.Band(A(-.102f),.022f*taille,.024f*taille,laiton,Or,8);
        AnneauSuspendu(f,A(-.049f),X(0),.044f*taille,.067f*taille,.010f*taille,fer);
        f.Rod(A(.032f),A(-.005f),.023f*taille,.015f*taille,fer,Or,8);
        f.Rod(A(-.008f)-D(0)*.036f*taille,A(-.008f)+D(0)*.036f*taille,.011f*taille,.011f*taille,laiton,Or,8);
    }
    // Une potence sous la sablière, dégagée du store et des bannières.
    static void FanalEtage(Forme f,float x,float y){
        const int fer=0x2d3141,bronze=0xbd7b3b;
        V pied=P(x,y-.47f,.616f),coude=P(x,y,.641f),bout=P(x,y,2.256f);
        f.Bloc(pied+V.up*.217f,P(.182f,.762f,.109f),.027f,fer,Or);
        f.Bar(coude,bout+V.forward*.166f,.116f,fer,Or);
        f.Bar(pied,P(x,y,.641f+.562f),.092f,fer,Or);
        f.Bar(P(x,y-.16f,1.025f),P(x,y-.16f,.732f),.06f,fer,Or);
        foreach(float z in new[]{.746f,1.23f,2.253f}){
            f.Bloc(P(x,y,z),P(.143f,.144f,.073f),.014f,bronze,Or);
        }
        f.Bloc(bout+V.forward*.162f,P(.136f,.14f,.113f),.013f,fer,Or);
        f.Ball(bout+V.forward*.236f,V.one*.065f,bronze,Or,8);
        Fanal(f,bout-V.up*.084f,1.13f,8f);
    }

    // Même profil pour les toits des halles et les deux pignons au bout de la rue.
    static void ToitDesHalles(Forme f,float h,bool pignon,int brique,int chaux,int mur,int cle,bool court=false){
        const int terre=34;
        float demi=court?.655f:pignon?2.463f:2.169f;
        float portee=court?1.95f:pignon?2.244f:2.52f, pente=court?.98f:pignon?.9f:.686f;
        V centre=court?P(0,h+1.835f,.47f):P(0,h+(pignon?2.106f:1.742f),pignon?-1.278f:-1.13f);
        V axe=pignon?V.forward:V.right;
        V cote=pignon?V.right:V.forward;
        float inflexion=(court?.921f:1)+.113f*Sin(2.64f*cle);
        // t suit le rampant, v le faîte. Volige, tuiles et rives partagent ce profil.
        V Peau(int s,float t,float v,float levage=0){
            float u=Clamp01(t), pointe=Pow(1-u,2.18f);
            float bord=Pow(u,5);
            float nez=court?Pow(Clamp01((v+demi)/(2*demi)),1.68f):pignon?Pow(Clamp01((v+1.96f)/(demi+1.96f)),3.75f):0;
            float cintre=pignon?(.091f+.413f*nez)*pointe+.097f*bord+.044f*nez:
                .014f+.102f*bord+.113f*Pow(Abs(v/demi),3.1f)*u;
            float derive=.023f*Sin(2.14f*v+cle*1.34f)*u+.017f*Sin(4.32f*u+s+cle);
            float avance=pignon?(.083f+.247f*pointe+.043f*bord)*nez:0;
            return centre+cote*(s*(t*portee+.025f*bord))+axe*(v+avance)
                    +V.up*(levage-t*portee*pente+cintre*inflexion+derive*u);
        }
        // Le bois se prolonge sous le nez en terre cuite sans jour sous les tuiles.
        int rangs=court?6:pignon?7:8, colonnes=court?3:pignon?10:9;
        float module=2*demi/colonnes;
        for(int s=-1;s<=1;s+=2){
            int orient=pignon?s:-s;
            V largeur=axe*orient;
            V penteH=(V.up+cote*(s*pente)).normalized;
            V Pente(float x,float y,float z=0)=>Peau(s,x,orient*y,z);
            for(int j=0;j<rangs;j++){
                float t0=j/(float)rangs,t1=(j+1f)/rangs;
                for(int k=0;k<colonnes;k++){
                    float l=-demi+.046f+(module-.092f/colonnes)*k;
                    float d=l+module-.092f/colonnes;
                    V a=Pente(t0,l,.025f),b=Pente(t0,d,.025f);
                    V c=Pente(t1,d,.025f),e=Pente(t1,l,.025f);
                    V sous=V.down*.163f;
                    f.Face(a,b,c,e,0x663529,Bois);
                    f.Face(e+sous,c+sous,b+sous,a+sous,0x5b3025,Bois);
                    if(k==0)f.Face(a,e,e+sous,a+sous,0x9a5431,Bois,-largeur);
                    if(k==colonnes-1)f.Face(c,b,b+sous,c+sous,0x9a5431,Bois,largeur);
                    if(j==rangs-1)f.Face(e,c,c+sous,e+sous,0x773c21,Bois,cote*s);
                }
                // L'entraxe de la tuile varie, ses deux voisines partagent le même joint.
                float depart=-demi;
                float decalage=(j%2==1?.5f:0);
                for(int k=0;k<colonnes+(j&1);k++){
                    float phase=17.173f*k+23.71f*j+cle*4.77f+s*3.93f;
                    float grain=Sin(phase)+.44f*Cos(phase*2.17f);
                    float fin=k==colonnes-1+(j&1)?demi:-demi+(k+1-decalage+.078f*Sin(phase*.461f))*module;
                    float nez=t1+(.059f+.018f*Sin(phase*2.7f))/portee;
                    float epaisseur=.132f+.016f*grain;
                    float roulis=.017f*Cos(phase*1.8f),ecart=.014f*Sin(.67f*phase);
                    int ton=T(brique,1.008f+.092f*grain+.052f*Sin(j*2.1f+cle));
                    if(Cos(phase*.57f)>.86f)ton=T(0xf77539,.91f+.068f*grain);
                    if(Sin(phase*1.44f)<-.826f)ton=T(0xb94528,.94f+.074f*grain);
                    V Point(int m,int bande){
                        float u=m==1?.094f:m==3?.914f:m*.25f;
                        float x=2*u-1;
                        float arrondi=x*x;
                        float coin=m==0||m==4?1:0;
                        float t=bande==0?t0:nez+(ecart*x-.012f*arrondi-.014f*coin-(bande==1?.022f:0))/portee;
                        float retrait=.003f+(bande>1?.013f:bande==1?.006f:0);
                        float y=Lerp(depart+retrait,fin-retrait,u);
                        float z=epaisseur+.027f*(1-arrondi)+roulis*x-.013f*coin;
                        if(bande==0)z=.034f+.012f*(1-arrondi);
                        if(bande==2)z-=.016f;
                        if(bande==3)z=.025f+roulis*x-.008f*coin;
                        return Pente(t,y,z);
                    }
                    for(int m=0;m<4;m++){
                        V a=Point(m,0),b=Point(m+1,0),c=Point(m+1,1),d=Point(m,1);
                        f.Face(a,b,c,d,T(ton,m==0?.904f:m==3?1.037f:1),terre,default,.667f);
                        V l=Point(m,2),r=Point(m+1,2);
                        f.Face(d,c,r,l,T(ton,1.116f),terre);
                        f.Face(l,r,Point(m+1,3),Point(m,3),T(ton,.705f),terre);
                    }
                    int ombre=T(ton,.629f);
                    for(int m=0;m<=4;m+=4){
                        V a=Point(m,0),b=Point(m,1),c=Point(m,2),d=Point(m,3);
                        V n=largeur*(m==0?-1:1);
                        f.Face(a,b,d,a-V.up*.071f,ombre,terre,n);
                        f.Tri(b,c,d,ombre,terre,n);
                    }
                    if(j==rangs-1||k==0||fin>=demi-.001f)
                        f.Face(Point(0,3),Point(4,3),Point(4,0)-V.up*.07f,Point(0,0)-V.up*.07f,ombre,terre,-penteH);
                    depart=fin;
                }
            }
            if(!pignon)continue;
            // Le haut du pignon rejoint le faîtage. Un bandeau en chêne suit la courbe.
            for(int k=0;k<rangs;k++){
                float a=k/(float)rangs,b=(k+1f)/rangs;
                foreach(float z in court?new[]{.58f}:new[]{.512f,-3.41f}){
                    V normale=z>0?V.forward:V.back;
                    V G(float t){
                        V m=Peau(s,t*(court?.901f:.965f),z-centre.z,-.025f);
                        return P(m.x,m.y,z);
                    }
                    V ga=G(a),gb=G(b);
                    f.Face(P(ga.x,h-.01f,z),P(gb.x,h-.01f,z),gb,ga,chaux,mur,normale);
                }
                if(k%2==0){
                    float t=(k+.572f)/rangs;
                    V p=Peau(s,t,(court?.47f:.412f)-centre.z,-.214f);
                    V q=Peau(s,t,demi-.31f,-.227f);
                    f.Bar(p,q,.144f,noyerMarche,Bois,.208f);
                    f.Bar(p+V.down*.19f,V.Lerp(p,q,.72f),.099f,Acajou,Bois);
                }
                V CheneAuVent(float u,float z,float retrait)=>Peau(s,u,z,-retrait);
                V sa=CheneAuVent(a,demi-.097f,.077f),sb=CheneAuVent(b,demi-.097f,.077f);
                V ba=CheneAuVent(a,demi-.097f,.325f),bb=CheneAuVent(b,demi-.097f,.325f);
                V da=CheneAuVent(a,demi-.443f,.321f),db=CheneAuVent(b,demi-.443f,.321f);
                f.Face(sa,sb,bb,ba,0x783b25,Bois,V.forward);
                f.Face(ba,bb,db,da,0x523022,Bois,-penteH);
                f.Face(da,db,db+V.up*.241f,da+V.up*.241f,noyerMarche,Bois,V.back);
                if(k==rangs-1)f.Face(sb,bb,db,db+V.up*.24f,noyerMarche,Bois,cote*s);
                f.Bar(ba+P(0,.026f,.018f),bb+P(0,.026f,.018f),.073f,Chene,Bois,.086f);
                // Une rangée de tuiles de rive enveloppe le chevron apparent.
                V Bord(float t,int n){
                    float z=n==0?demi-.077f:n==1?demi+.029f:n==2?demi+.075f:demi+.063f;
                    float y=n==0?.130f:n==1?.173f:n==2?.132f:n==3?-.027f:-.055f;
                    return Peau(s,t,z,y+.027f*(t-a)/(b-a));
                }
                float fin=b+.011f;
                int ton=T(brique,1.062f+.078f*Sin(k*4.17f+s+cle));
                for(int j=0;j<4;j++){
                    V n=j==0?penteH:j==1?(V.forward+penteH).normalized:j==2?V.forward:(V.forward-penteH).normalized;
                    f.Face(Bord(a,j),Bord(a,j+1),Bord(fin,j+1),Bord(fin,j),T(ton,j==1?1.12f:j==3?.684f:1),terre,n,.622f);
                }
                f.Face(Bord(a,4),Bord(fin,4),Bord(fin,0)-V.up*.206f,Bord(a,0)-V.up*.206f,T(ton,.616f),terre,-penteH);
                f.Face(Bord(fin,0),Bord(fin,1),Bord(fin,2),Bord(fin,3),T(ton,.712f),terre,cote*s);
                f.Face(Bord(fin,0),Bord(fin,3),Bord(fin,4),Bord(fin,0)-V.up*.206f,T(ton,.712f),terre,cote*s);
            }
        }
        // Demi-rondes emboîtées. Une lèvre et un fond en retrait ferment chaque about.
        int nombre=RoundToInt(2*demi/.506f);
        float pasFaitage=2*demi/nombre;
        for(int j=0;j<nombre;j++){
            float debut=-demi+j*pasFaitage;
            float fin=debut+pasFaitage;
            int ton=T(brique,1.04f+.071f*Sin(j*11.27f+cle));
            V Arc(int k,float z,float r){
                float a=PI*k/8;
                return Peau(1,0,z)+(pignon?V.right:V.back)*(Cos(a)*r)+V.up*(.037f+Sin(a)*r);
            }
            for(int k=0;k<8;k++){
                V a=Arc(k,debut,.161f),b=Arc(k+1,debut,.161f);
                V c=Arc(k+1,fin-.026f,.192f),d=Arc(k,fin-.026f,.192f);
                V u=Arc(k,fin-.005f,.213f),v=Arc(k+1,fin-.005f,.213f);
                float z=fin+(j==nombre-1?.122f:.028f);
                V w=Arc(k,z,.212f),x=Arc(k+1,z,.212f);
                f.Face(a,b,c,d,ton,terre,default,.822f);
                f.Face(d,c,v,u,T(ton,1.136f),terre);
                f.Face(u,v,x,w,ton,terre);
                f.Face(w,x,Arc(k+1,z,.158f),Arc(k,z,.158f),T(ton,.799f),terre,axe);
                if(j==nombre-1){
                    V pivot=Peau(1,0,z-.042f)+V.up*.037f;
                    f.Face(Arc(k,z,.158f),Arc(k+1,z,.158f),Arc(k+1,z-.042f,.158f),Arc(k,z-.042f,.158f),T(ton,.54f),terre);
                    f.Tri(pivot,Arc(k,z-.042f,.158f),Arc(k+1,z-.042f,.158f),T(ton,.412f),terre,axe);
                }
                if(j==0)f.Tri(Peau(1,0,debut)+V.up*.037f,a,b,T(ton,.62f),terre,-axe);
            }
        }
    }
 }
}
