using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Forme {
    // Les cotes du visage sont en millimètres. Les normales sont calculées dans
    // cette unité avant conversion pour conserver les détails sous le millimètre.
    internal void Modeler(int nx,int ny,System.Func<float,float,V> position,
                         System.Func<float,float,int> teinte,int mat,bool boucle=false){
        int debut=pts.Count,colonnes=boucle?nx:nx+1;
        var points=new V[(ny+1)*colonnes];
        for(int j=0;j<=ny;j++)for(int i=0;i<colonnes;i++)
            points[j*colonnes+i]=position(i/(float)nx,j/(float)ny);
        for(int j=0;j<=ny;j++)for(int i=0;i<colonnes;i++){
            int k=j*colonnes+i;
            int g=i>0?k-1:boucle?k+nx-1:k;
            int d=i<colonnes-1?k+1:boucle?k-nx+1:k;
            V dx=points[d]-points[g];
            V dy=points[j==ny?k:k+colonnes]-points[j==0?k:k-colonnes];
            V n=V.Cross(dx,dy).normalized;
            Add(points[k]*.001f,n,teinte(i/(float)nx,j/(float)ny),mat);
            if(j==ny||d==k)continue;
            int a=debut+k,b=debut+d;
            I(a,b,b+colonnes);I(a,b+colonnes,a+colonnes);
        }
    }
    // La teinte des lèvres suit la peau au repos même quand la joue se soulève.
    internal void RepereBouche(System.Func<float,float,Vector2> repere){
        coupes=new System.Collections.Generic.List<Vector2>(pts.Count);
        foreach(V p in pts)coupes.Add(repere(p.x*1000,p.y*1000));
    }
    // Sur le devant du crâne, les lignes montent et les colonnes avancent de
    // gauche à droite. Suivre la diagonale exacte des triangles de Modeler.
    internal V SurCrane(float x,float y,float decalage,int colonnes,int lignes){
        int i=0,j=lignes;
        while(j-i>1){
            int m=(i+j)/2;
            if(pts[m*colonnes].y*1000<y)i=m;else j=m;
        }
        int a=i*colonnes,b=j*colonnes;
        float t=InverseLerp(pts[a].y,pts[b].y,y*.001f);
        V Bord(int k)=>V.Lerp(pts[a+k],pts[b+k],t)*1000;
        i=0;j=112;
        while(j-i>1){
            int m=(i+j)/2;
            if(Bord(m).x<x)i=m;else j=m;
        }
        V g=Bord(i),d=Bord(j),diagonale=V.Lerp(pts[a+i],pts[b+j],t)*1000;
        if(x<diagonale.x)d=diagonale;else g=diagonale;
        return P(x,y,Lerp(g.z,d.z,InverseLerp(g.x,d.x,x))+decalage);
    }
    // Le second canal UV reçoit le déplacement vertical et la profondeur de la pose fermée.
    // La pupille reste circulaire dans le repère de la cornée au passage des paupières.
    internal void Pli(int nx,int ny,System.Func<float,float,bool,V> pose,
                      System.Func<float,float,int> teinte,int mat){
        int debut=pts.Count;
        Modeler(nx,ny,(u,v)=>pose(u,v,false),teinte,mat);
        coupes??=new System.Collections.Generic.List<Vector2>(pts.Count);
        for(int j=0;j<=ny;j++)for(int i=0;i<=nx;i++){
            V d=pose(i/(float)nx,j/(float)ny,true)*.001f-pts[debut+j*(nx+1)+i];
            coupes.Add(new Vector2(d.y,d.z));
        }
    }
 }
 internal sealed partial class Maelle {
    // Les profils ont un pas vertical variable, plus serré à la naissance du nez.
    // Les quatre composantes sont le rayon, l'avant, le centre et la saillie du nez.
    const int CorneeGauche=41,CorneeDroite=42,Paupiere=43,Cils=44,Teint=45,Cou=47,
              Sourcil=48,Rousseur=50,Pavillon=51;
    static readonly (float y,float x,float front,float centre,float nez)[] profils={
        // Coupe par le menton, la branche et le corps de la mandibule.
        // Le centre de chaque anneau suit la crête, indépendamment de la nuque.
        (-148,6,119,113,0),(-147,14,125,110,0),(-144,23,129,107,0),
        (-140,30,131,100,0),(-134,40,132,90,0),(-127,56,134,74,0),
        (-114,80,136,53,0),(-105,94,136.8f,38,0),(-95,101,137.34f,34,0),
        (-80,110,138,29,0),(-70,117,139.1f,21,0),(-66,120,139.56f,18,2),
        (-62,123,139.77f,15.5f,8),(-58,126,139.56f,13.7f,17.7f),(-54,129,139.22f,12,27.5f),
        (-50,132,139,11,32.01f),(-46,134,139,10,32.55f),(-42,136,138,9,30.79f),
        (-36,138,137,9,26),(-26,140,136,8,17),(-15,141,135,7,13),
        (-4,142,135,7,9),(7,142,136,7,6),(19,143,140,7,4),
        (31,143,143,6,2),(42,144,145,6,1),(58,144,145,5,0),
        (76,143,144,5,0),(94,140,141,4,0),(112,132,133,3,0),
        (131,118,119,1,0),(149,99,100,0,0),(165,69,70,0,0),(176,11,12,0,0)
    };
    static float Doux(float a)=>Exp(-a*a);
    static int Fondre(int a,int b,float t){
        t=Clamp01(t);
        int Canal(int n)=>RoundToInt(Lerp((a>>n)&255,(b>>n)&255,t))<<n;
        return Canal(16)|Canal(8)|Canal(0);
    }
    static int Niveau(float y){
        int a=0,b=profils.Length-1;
        while(b-a>1){
            int m=(a+b)/2;
            if(profils[m].y<y)a=m;else b=m;
        }
        return a;
    }
    static Vector4 Profil(int i,float t){
        Vector4 Point(int k){
            var p=profils[k];return new Vector4(p.x,p.front,p.centre,p.nez);
        }
        Vector4 Pente(int k){
            int a=Max(0,k-1),b=Min(profils.Length-1,k+1);
            return (Point(b)-Point(a))/(profils[b].y-profils[a].y);
        }
        float d=profils[i+1].y-profils[i].y,r=1-t;
        return Point(i)*(r*r*(1+2*t))+Point(i+1)*(t*t*(1+2*r))
             +d*r*t*(Pente(i)*r-Pente(i+1)*t);
    }
    // Abscisse relative et distance verticale signée au contact des lèvres, en mm.
    static Vector2 Bouche(float x,float y){
        float t=(x-2.64f)/54.65f,a=Clamp(t,-1.13f,1.13f);
        // La commissure du côté de la raie monte plus haut. La pointe du
        // sourire se relève après la lèvre, sans interrompre son trait.
        float joint=-84.1f+6.67f*a*a+2.54f*a+2.59f*a*a*a-.22f*Doux(a*4.2f)
                    +.76f*Doux((a+.27f)*5.3f)+1.84f*Doux((Abs(a)-.984f)/.089f);
        return new Vector2(t,y-joint);
    }
    static float ModelerBouche(float x,float y){
        if(y < -128 || y > -52 || Abs(x)>78)return 0;
        Vector2 uv=Bouche(x,y);
        float h=uv.y,t=Abs(uv.x);
        float w=Max(0,1-t*t);
        float arc=Doux((t-.266f)/.19f);
        float dessus=(4.27f+arc*.69f)*Doux((h-(4.11f+1.04f*arc)*w)/(2.33f+3.32f*w));
        float dessous=3.54f*Doux((h+5.25f*w)/(2.16f+5.17f*w));
        float joint=0.55f*Doux(h/(1.29f+.57f*w));
        float coin=1.94f*Doux((t-.976f)/.094f)*Doux(h/3.15f);
        return w*(.37f+.63f*w)*(dessus+dessous-joint)-coin
              -.86f*Doux((h+16.3f)/6.05f)*Doux(t/.54f);
    }
    static float Relief(float x,float y,float nez){
        float u=Abs(x),s=x>0?1:-1;
        // Arête concave puis pointe retroussée. Les ailes se séparent de
        // la columelle par deux creux courts, dans la surface du nez.
        float aile=Doux((y+54)/7.2f);
        float pointe=Doux((y+46)/10.75f);
        float reliefNez=nez*Doux(u/(12.8f+11.7f*pointe))
              +aile*13.45f*Doux((u-17.42f)/7.14f)
              -aile*3.21f*Doux((u-11.45f)/4.36f)
              -1.21f*Doux((u-24.4f)/4.66f)*Doux((y+53)/8.8f);
        // Adoucir la pointe en vue de trois quarts, puis la séparer de l’aile.
        if(y>-64 && y<-22 && u<31){
            float fondu=SmoothStep(0,1,InverseLerp(-64,-55,y))*
                         SmoothStep(0,1,InverseLerp(-22,-30,y))*SmoothStep(0,1,InverseLerp(31,23,u));
            reliefNez+=fondu*(2.24f*Doux((u-8)/7)*Doux((y+46)/8.3f)
                   -.47f*Doux((u-12)/5.22f)*Doux((y+55)/5)
                   +.62f*Doux((u-19)/5.7f)*Doux((y+52)/6.7f));
        }
        // Distinguer tempes, plan haut de la pommette et creux sous la joue.
        float sourire=Doux((y+76.65f-4.6f*s)/6.91f)*Doux((u-51.36f)/6.34f);
        float joue=13.88f*Doux((u-84)/44)*Doux((y+34-1.6f*s+.16f*(u-78))/24)
              +9.04f*Doux((u-78)/42)*Doux((y+60-3*s)/21)
              -1.84f*Doux((u-92)/22)*Doux((y+76)/23)-1.26f*sourire;
        float arcade=-1.64f*Doux((u-58)/39)*Doux((y-1)/20)
              +6.43f*Doux((u-58)/43)*Doux((y-34)/15)
              -2.9f*Doux((u-118)/21)*Doux((y-22)/28);
        float levres=5.12f*Doux(u/44)*Doux((y+84)/23)
              +ModelerBouche(x,y)+0.31f*Doux((u-6)/4.7f)*Doux((y+70)/8.3f)
              -0.36f*Doux(u/4.7f)*Doux((y+71)/9)
              -.75f*Doux(u/26)*Doux((y+111)/9.8f);
        return reliefNez+joue+arcade+levres;
    }
    static V Surface(float x,float y,float c,Vector4 coupe){
        // Deux demi-profils. La joue se prolonge jusqu'à la crête de la mâchoire.
        // Côté nuque, le cou rejoint l'occiput sans tablette sous l'oreille.
        float z=coupe.z+(coupe.y-coupe.z)*c;
        float branche=SmoothStep(0,1,InverseLerp(-58,-95,y))*SmoothStep(0,1,InverseLerp(-147,-112,y));
        if(c<0){
            float nuque=SmoothStep(0,1,InverseLerp(-38,-91,y))*SmoothStep(0,1,InverseLerp(-140,-94,y));
            // Le plan du cou remonte jusque derrière le tragus.
            z+=(-c)*(25*nuque+11*branche);
            x*=1-branche*(.034f+.305f*(1-Exp(4.31f*c)));
        }else{
            float plan=1-SmoothStep(0,1,InverseLerp(.03f,.82f,c));
            x*=1-.034f*plan*branche;
            z+=c*Relief(x,y,coupe.w);
        }
        return P(x,y,z);
    }
    static V PeauDuVisage(float x,float y,float saillie=0){
        int j=Niveau(y);
        var q=Profil(j,InverseLerp(profils[j].y,profils[j+1].y,y));
        float u=x/q.x;
        return Surface(x,y,Sqrt(Max(0,1-u*u)),q)+V.forward*saillie;
    }
    static int Carnation(float abscisse,float y){
        float x=Abs(abscisse),s=abscisse>0?1:-1;
        float joue=Doux((x-81)/39)*Doux((y+39-2*s)/22);
        int c=Fondre(0xf5af83,0xf47e60,joue*.63f);
        c=Fondre(c,0xc26b50,.49f*Doux((x-62)/42)*Doux((y-9)/20));
        c=Fondre(c,0xf8a073,.36f*Doux(x/11)*Doux((y+28)/22));
        c=Fondre(c,0xbe5945,.58f*Doux(x/25)*Doux((y+58)/7));
        c=Fondre(c,0xbd6047,.27f*Doux((x-52)/6)*Doux((y+79-4*s)/5));
        return Fondre(c,0xac4b3d,.115f*Doux(x/28)*Doux((y+110)/6));
    }
    void Visage(){
        var f=new Forme();
        const int N=144;
        int dernier=profils.Length-1;
        V Crane(float u,float v){
            // Resserrement vertical local, sans couture, entre -116 et -70 mm.
            float rang=v*(3*dernier+36);
            float p=rang<18?rang/3:rang<66?6+(rang-18)/12:(rang-36)/3;
            p=Clamp(p,0,dernier);
            int j=Min(dernier-1,(int)p);
            Vector4 a=Profil(j,p-j);
            float t=(N*u-56)/56;
            float angle=t<=1?t*(.76f+.81079633f*t*t):PI*(.5f+(N*u-112)/32);
            return Surface(a.x*Sin(angle),Lerp(profils[j].y,profils[j+1].y,p-j),Cos(angle),a);
        }
        f.Modeler(N,3*dernier+36,Crane,(u,v)=>{
            V p=Crane(u,v);return p.z<31?Sable:Carnation(p.x,p.y);
        },Teint,true);
        for(int k=0;k<N;k++)
            f.Tri(P(0,-.148f,.113f),Crane((k+1)/(float)N,0)*.001f,Crane(k/(float)N,0)*.001f,Sable,Teint,V.down);

        f.RepereBouche(Bouche);
        V Marque(float x,float y,float z)=>f.SurCrane(x,y,z,N,3*dernier+36);
        for(int s=-1;s<=1;s+=2){
            Regard(f,s);
            var rousseur=new System.Random(5127+s*163);
            float Hasard(float a,float b)=>Lerp(a,b,(float)rousseur.NextDouble());
            for(int k=0;k<158;k++){
                bool front=k>=146;
                float x=s*(front?Hasard(8,79):k<26?Hasard(1,24):Hasard(23,111));
                float y=front?Hasard(56,89):-36+Hasard(-15,15)+Hasard(-14,14);
                y+=.105f*(Abs(x)-57);
                if(!front&&y>-23)y=-23-Hasard(0,8);
                float r=Hasard(.34f,1.4f)*(front?.63f:1);
                float biais=Hasard(-.34f,.34f);
                int fond=Carnation(x,y);
                int brun=Fondre(fond,0xb55b39,Hasard(.34f,.77f));
                f.Modeler(5,3,(u,v)=>{
                    float a=u*2-1,b=(v*2-1)*Sqrt(Max(.01f,1-a*a));
                    return Marque(x+r*a,y+r*(.82f*b+biais*a),.218f);
                },(u,v)=>Fondre(brun,fond,.53f*Pow(Max(Abs(2*u-1),Abs(2*v-1)),3)),Rousseur);
            }
            Oreille(f,s);
        }
        Coiffure(f);
        f.Finish("Maëlle",tete,mat);
    }
    void Regard(Forme f,int s){
        var e=new Forme();
        // Une cornée par œil. Les deux poses de la paupière partagent les commissures.
        const float milieu=58.95f,rayon=33.35f;
        V origine=P(s*milieu,-3.2f,122);
        // Le bord inférieur se relève légèrement au sourire. Au repos,
        // c'est la paupière haute qui recouvre l'iris. Le coin externe est plat.
        float Axe(float t)=>-3.05f+3.98f*t+.65f*s*(1-t*t);
        float Arc(float t)=>Max(.001f,1-t*t);
        float Haut(float t)=>Axe(t)+14.13f*Pow(Arc(t),.651f)*(1-.19f*t-.12f*t*t);
        float Bas(float t)=>Axe(t)-10.48f*Pow(Arc(t),.866f)*(1-.17f*t);
        float Joint(float t)=>Axe(t)-4.87f*Arc(t);
        float GaucheDroite(float u)=>(2*u-1)*s;
        V Oeil(float t,float y,float relief){
            float x=s*(milieu+rayon*t);
            float galbe=Arc(t)*(3.8f+1.24f*Doux((y+1.95f)/17));
            return PeauDuVisage(x,y,galbe+.29f+relief)-origine;
        }
        e.Pli(46,15,(u,v,clos)=>{
            float t=GaucheDroite(u);
            float y=clos?Joint(t):Lerp(Bas(t),Haut(t),v);
            return Oeil(t,y,0);
        },(u,v)=>0xffefd8,s>0?CorneeDroite:CorneeGauche);

        foreach(int bord in new[]{-1,1}){
            bool haut=bord>0;
            float Ligne(float t,bool clos)=>clos?Joint(t):haut?Haut(t):Bas(t);
            // Le bord resté sur l'arcade ne glisse pas pendant la fermeture.
            e.Pli(46,14,(u,v,clos)=>{
                float t=GaucheDroite(u),k=haut?v:1-v;
                float y=Lerp(Ligne(t,clos),Ligne(t,false)+bord*(haut?12.7f:5.05f)*Arc(t),k);
                float creux=haut?.55f*Doux((k-.71f)/.169f):0;
                return Oeil(t,y,.57f+(1.24f*Sin(PI*k)-creux)*Arc(t)-8.7f*k*k);
            },(u,v)=>{
                float t=GaucheDroite(u),k=haut?v:1-v;
                int peau=Carnation(s*(milieu+rayon*t),Ligne(t,false)+bord*9*k);
                if(!haut)return Fondre(Fondre(0xda845f,0xf7a573,Clamp01(3*k)),peau,k);
                int ombre=Fondre(Fondre(0xad5a43,0xffb488,Clamp01(3*k)),peau,k);
                return Fondre(ombre,0x9e5039,.48f*Arc(t)*Doux((k-.68f)/.087f));
            },Paupiere);
            e.Pli(48,4,(u,v,clos)=>{
                float t=GaucheDroite(u),bordure=Pow(Arc(t),.38f);
                float h=haut?4.9f+3.77f*t:.81f+.4f*t;
                float y=Ligne(t,clos)+(v-(haut?.33f:.62f))*bordure*h;
                return Oeil(t,y,.31f+bordure*(.51f+1.31f*Sin(PI*v)));
            },(u,v)=>haut?0x321914:0xb1684b,Cils);
        }
        // Les cils se terminent en fuseaux, solidaires du bord supérieur.
        for(int j=0;j<12;j++){
            float depart=-.48f+.127f*j;
            e.Pli(7,3,(u,v,clos)=>{
                float k=s>0?u:1-u;
                float t=depart+(.029f*(j-2))*k;
                float y=(clos?Joint(depart):Haut(depart))+(clos?-1:1)*(2.68f*k+(2.12f+1.16f*Sin(j*3.85f)+.18f*j)*k*k)
                       +(1.68f+.141f*j)*(v-.5f)*(1-.967f*k)+.91f;
                return Oeil(t,y,1.26f+6.48f*k);
            },(u,v)=>0x331c21,Cils);
        }
        e.Finish("Regard",tete,mat,origine*.001f);
        // La tête du sourcil est faite de poils dressés. Le tracé s'affine
        // après le point haut et suit le plan de la tempe.
        // L'arc entier, un départ épais et une queue effilée.
        // Départ bas, l'accent se déplace vers la tempe, extrémité effilée.
        float Hauteur(float t){
            float sommet=.545f+.057f*s;
            float a=t-sommet;
            float pente=a<0?25.6f:37.8f;
            return 38.25f-pente*(Sqrt(a*a+.0021f)-.045f)
                 +s*(2.79f-1.4f*t)+1.37f*Sin(PI*t)-2.4f*Doux(t/.12f);
        }
        float Epaisseur(float t)=>.18f+10.36f*Pow(1-t,1.03f)*SmoothStep(.21f,1,Clamp01(t*6.3f));
        f.Modeler(44,8,(u,v)=>{
            float t=s>0?u:1-u;
            float bord=.61f*Sin(t*99.4f+.66f*s)+.32f*Sin(t*176.6f);
            float y=Hauteur(t)+(v-.5f)*(Epaisseur(t)+(1-t)*bord);
            float epaisseur=Sin(PI*v)*(1.55f+.52f*(1-t));
            return PeauDuVisage((21.2f+86*t-3.19f*v*(1-t))*s,y,epaisseur-.14f);
        },(u,v)=>Fondre(0x6f2f1e,0xaa5023,.13f+.59f*v+.21f*Sin(98*u-4*v)),Sourcil);
        for(int k=0;k<8;k++){
            float t0=.024f*k;
            f.Modeler(4,8,(u,v)=>{
                float a=2*u-1,t=t0+v*(.049f+.028f*Sin(2.4f*k));
                float x=17.26f+86*t-2.4f*Sin(v*PI);
                float y=Hauteur(t)-3.66f+(9.14f+2.69f*Cos(2.8f*k))*v;
                return PeauDuVisage(s*x+a*(.17f+.72f*(1-v)),y,.43f+Sin(v*PI)*1.81f);
            },(u,v)=>Fondre(0x4c221c,0x8d4328,v),Sourcil);
        }
    }
    static void Oreille(Forme f,int s){
        // Pavillon dessiné en facettes larges, pointe haute rejetée vers la nuque.
        V centre=P(145*s,-36,10);
        V flanc=P(.67f*s,0,-.7424f),sortie=P(.7424f*s,0,.67f);
        // Le sillon est ouvert côté joue. Le fond teinté évite le trou noir.
        float[] relief={8,9,10,11,13,15,16,14,12,9,2,-9,-18};
        float[] rayon={.002f,.17f,.29f,.41f,.54f,.61f,.73f,.83f,.9f,.95f,1,.89f,.06f};
        int[] tons={0xdc7653,0xda7354,0xdd7652,0xf69063,0xc96646,0xc95f40,
                    0xfa8962,0xfa9471,0xffaa7c,0xfd9971,0xed805d,0xbd553b,0xa44a37};
        V PavillonLocal(float x,float y,float z){
            // L'hélix penche, le bas du lobe revient au contact de la joue.
            return centre+flanc*(x+.428f*y)+V.up*(y-.065f*x)+sortie*z;
        }
        // Contour de l’hélix dans son plan incliné. Quatre échantillons par
        // segment de la courbe fermée, sommet commun aux deux faces.
        Vector2[] ligne={
            new(43f,0f),new(43.3f,4.07f),new(42.9f,7.83f),new(41.8f,11.67f),
            new(40f,16f),new(37.94f,20.23f),new(35.68f,23.91f),new(32.83f,27.39f),
            new(29f,31f),new(25.94f,33.4f),new(22.94f,35.26f),new(19.73f,36.74f),
            new(16f,38f),new(11.94f,38.93f),new(8.39f,39.26f),new(4.89f,39.2f),
            new(1f,39f),new(-4.04f,38.68f),new(-8.36f,38.14f),new(-12.51f,37.29f),
            new(-17f,36f),new(-20.57f,34.82f),new(-23.58f,33.59f),new(-26.31f,32.07f),
            new(-29f,30f),new(-31.62f,27.53f),new(-33.61f,25.1f),new(-35.04f,22.37f),
            new(-36f,19f),new(-36.34f,15.46f),new(-35.99f,12.19f),new(-35.14f,8.81f),
            new(-34f,5f),new(-32.97f,2.59f),new(-31.68f,0.46f),new(-30.56f,-1.64f),
            new(-30f,-4f),new(-30.86f,-8.23f),new(-33.08f,-11.49f),new(-35.25f,-14.75f),
            new(-36f,-19f),new(-35.49f,-22.85f),new(-34.4f,-26.4f),new(-32.36f,-29.75f),
            new(-29f,-33f),new(-24.98f,-35.52f),new(-20.92f,-36.94f),new(-16.65f,-37.64f),
            new(-12f,-38f),new(-6.19f,-37.98f),new(-1.37f,-37.21f),new(3.14f,-35.83f),
            new(8f,-34f),new(11.85f,-32.29f),new(14.93f,-30.45f),new(17.8f,-28.38f),
            new(21f,-26f),new(25.06f,-23.07f),new(28.54f,-20.41f),new(31.75f,-17.54f),
            new(35f,-14f),new(37.84f,-10.64f),new(40.17f,-7.55f),new(41.92f,-4.19f)
        };
        f.Modeler(64,relief.Length-1,(u,v)=>{
            int k=RoundToInt(v*(relief.Length-1));
            Vector2 bord=ligne[RoundToInt((s>0?1-u:u)*64)%64];
            float r=rayon[k];
            float x=r*bord.x-8.7f*(1-r);
            float y=r*bord.y-6.3f*(1-r);
            float pli=5.1f*Doux((x-8-.55f*y)/6.2f)*Doux(y/15);
            float fourche=3.75f*Doux((y-9+.12f*x)/5.6f)*Doux((x-3)/15);
            float lobe=5.1f*Doux((y+26)/11.5f);
            float creux=3.45f*Doux((x+15)/10.5f)*Doux((y+8)/11);
            return PavillonLocal(x,y,relief[k]+lobe+(pli+fourche-creux)*(1-v*v));
        },(u,v)=>tons[RoundToInt(v*(relief.Length-1))],Pavillon,true);
        f.Modeler(17,10,(u,v)=>{
            float x=s*2*(u-.5f),y=2*v-1;
            float d=9.35f*(1-x*x)*(1-y*y);
            return PavillonLocal(-23-10*x,8*y-13+4*x,7.6f+d);
        },(u,v)=>Fondre(0xcf7047,0xffad79,Sin(PI*u)*Sin(PI*v)),Pavillon);
    }
 }
}
