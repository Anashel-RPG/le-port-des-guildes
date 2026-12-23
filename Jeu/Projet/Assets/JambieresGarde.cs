using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Maelle {
    // Les profils des plates et de leurs bordures sont en millimètres.
    const int JGAcier=52,JGMaille=53,JGDorure=54;
    const int JGBleu=0x42475b,JGOr=0xe7a64a,JGRevers=0x252535,JGBuffle=0x57312a;

    static void JGClou(Forme f,V p,float r=5){
        f.Ball(p*.001f,V.one*(.001f*r),0xffc16a,Or,7);
    }

    // La bride fait le tour de la doublure. Le cadre et l'ardillon sont du côté extérieur.
    static void JGBride(Forme f,int s,float y,float x,float z,float dz,float largeur){
        f.Galbe(24,4,(a,i)=>{
            float b=i==0||i==4?-2:0;
            return P((x+b)*Sin(a),y+(i-2)*largeur*.25f,dz+(z+b)*Cos(a))*.001f;
        },JGBuffle,Peausserie);
        V boucle=P(s*(x+1),y,dz)*.001f;
        float l=largeur*.0005f;
        for(int a=-1;a<=1;a+=2){
            f.Box(boucle+V.forward*(a*.021f),P(.008f,2*l+.006f,.006f),JGOr,JGDorure);
            f.Box(boucle+V.up*(a*l),P(.008f,.006f,.041f),JGOr,JGDorure);
        }
        f.Box(boucle+P(s*.004f,0,.004f),P(.006f,.005f,.034f),0xffcb72,Or);
        JGClou(f,P(s*(x-8),y,dz-36),4);
    }

    // Profil de la pièce enroulée sur la jambe. Le biais laisse libre le pli du genou.
    static void JGPlastron(Forme f,int s,bool cuisse){
        const int n=24;
        V Coque(float u,float v,float epaisseur){
            float a=(u-.5f)*(cuisse?2.74f:2.67f);
            float face=Max(0,Cos(a)),d=Abs(2*u-1);
            float arrete=Pow(1-d,7);
            float y,x,z,dz;
            if(cuisse){
                float bas=-371+29*d;
                float haut=-182+31*face+11*s*Sin(a);
                y=Lerp(bas,haut,v);
                x=85+20*v;
                z=92+19*v;
                dz=3-10*v;
            }else{
                float bas=-358+31*arrete+4*face;
                float haut=-69-26*arrete-16*d;
                y=Lerp(bas,haut,v);
                float mollet=Exp(-Pow((y+155)/81,2));
                x=62+26*mollet;
                z=71+23*mollet;
                dz=-3-8*mollet;
            }
            float bombe=arrete*(cuisse?10:14)+epaisseur;
            return P((x+epaisseur)*Sin(a),y,dz+(z+bombe)*Cos(a));
        }
        f.Modeler(n,14,(u,v)=>Coque(u,v,0),(u,v)=>T(JGBleu,
            .90f+.16f*Cos((u-.47f)*3)+.07f*Sin(u*15)),JGAcier);
        // Liseré et retour sombre sur les deux tranches, puis filets repoussés.
        for(int a=-1;a<=1;a+=2){
            float bord=a<0?0:1;
            f.Modeler(n,3,(u,v)=>Coque(u,bord+(v-.5f)*.044f,1+2*Sin(PI*v)),
                (u,v)=>T(JGOr,.84f+.22f*v),JGDorure);
            f.Modeler(n,1,(u,v)=>Coque(u,bord+a*.022f,a<0?Lerp(-8,1,v):Lerp(1,-8,v)),
                (u,v)=>JGRevers,JGAcier);
            f.Modeler(2,12,(u,v)=>Coque(bord-a*(a==1?1-u:u)*.027f,v,1.45f),
                (u,v)=>0xb78147,JGDorure);
            for(int l=0;l<2;l++)JGClou(f,Coque(bord-a*.047f,.16f+l*.69f,1),4);
        }
        if(!cuisse){
            // Nervure dorée effilée qui descend du V de la genouillère.
            f.Modeler(4,9,(u,v)=>Coque(.5f+(u-.5f)*(.011f+.034f*v*v),
                .317f+.666f*v,1.2f+1.67f*Sin(PI*u)),(u,v)=>JGOr,JGDorure);
        }
    }

    static void CuisseGarde(Forme f,int s){
        // Maille souple sous les tassettes, puis cuir sombre derrière la cuisse.
        f.Loft(0x312631,Peausserie,22,(-.469f,.038f,.046f,0),
            (-.437f,.067f,.073f,0),(-.407f,.076f,.080f,.002f),
            (-.365f,.079f,.084f,.003f),(-.312f,.083f,.088f,0),
            (-.244f,.088f,.093f,-.005f),(-.177f,.095f,.104f,-.007f),
            (-.106f,.103f,.11f,-.006f));
        f.Galbe(28,10,(a,i)=>{
            float t=i*.1f;
            float bas=-.158f+.018f*Cos(a)+.014f*s*Sin(a);
            float galbe=.097f+.012f*Sin(t*2.31f);
            return P(galbe*Sin(a),Lerp(bas,0,t),-.006f+(galbe+.012f)*Cos(a));
        },0x3a3642,JGMaille);
        JGBride(f,s,-187,98,108,-6,25);
        JGBride(f,s,-315,87,92,0,22);
        JGPlastron(f,s,true);

        // Le centre du genou reste rond sous la coque, même à flexion complète.
        f.Ball(P(0,-.404f,0),P(.078f,.079f,.079f),0x312b33,JGMaille,16);
        JGBride(f,s,-404,85,83,1,31);
        // Genouillère en losange : deux versants biseautés se rejoignent sur une arête.
        const int n=32;
        V Genou(float t,float r,float saillie){
            float a=2*PI*t;
            float x=-Sin(a),y=-Cos(a);
            float facette=1/(1+.53f*Abs(x*y));
            float largeur=87*r*x*facette;
            float haut=(y>0?110:91)*r*y*facette;
            float avant=133-35*r*r-54*Pow(Abs(r*x),2)+9*Pow(1-Abs(r*x),6);
            return P(largeur,-404+haut,avant+saillie);
        }
        f.Modeler(n,10,(u,v)=>Genou(u,Lerp(.0625f,1,v),0),
            (u,v)=>T(JGBleu,.86f+.14f*Cos(u*4*PI)+.18f*(1-v)),JGAcier,true);
        for(int i=0;i<n;i++){
            V a=Genou(i/(float)n,.0625f,0),b=Genou((i+1f)/n,.0625f,0);
            f.Tri(P(0,-.404f,.142f),b*.001f,a*.001f,JGBleu,JGAcier,V.forward);
        }
        f.Modeler(n,3,(u,v)=>Genou(u,.918f+.087f*v,1.6f+2.4f*Sin(v*PI)),
            (u,v)=>JGOr,JGDorure,true);
        f.Modeler(n,2,(u,v)=>Genou(u,1.005f-v*.013f,1.6f-v*25),
            (u,v)=>v<.5f?0xb17937:JGRevers,JGDorure,true);
        f.Modeler(n,1,(u,v)=>Genou(u,.876f+.014f*v,1),
            (u,v)=>0xd69c50,JGDorure,true);
        for(int a=-1;a<=1;a+=2){
            // Aile et pivot latéraux sous le bord rabattu du losange.
            V axe=V.right*a;
            V p=P(0,-.404f,.027f);
            f.Rod(p+axe*.072f,p+axe*.089f,.032f,.029f,JGBleu,JGAcier,12);
            f.Rod(p+axe*.089f,p+axe*.093f,.018f,.015f,JGOr,JGDorure,12);
            f.Ball(p+axe*.094f,V.one*.008f,Bronze,Or,8);
        }
    }

    static void GreveGarde(Forme f,int s){
        f.Loft(0x412a2a,Peausserie,22,
            (-.392f,.052f,.057f,.002f),(-.349f,.057f,.061f,0),
            (-.304f,.056f,.063f,-.005f),(-.238f,.066f,.072f,-.009f),
            (-.181f,.079f,.084f,-.012f),(-.144f,.082f,.087f,-.009f),
            (-.102f,.078f,.082f,-.004f),(-.068f,.071f,.074f,0),(-.021f,.063f,.066f,0));
        // Contre-grève ajustée au galbe du mollet. Deux courroies la ferment sur le côté.
        V Dos(float u,float v,float bord){
            float a=PI+(u-.5f)*2.83f;
            float y=Lerp(-346-9*Cos(a),-87+7*Cos(a),v);
            float muscle=Exp(-Pow((y+155)/85,2));
            return P((61+27*muscle+bord)*Sin(a),y,
                (68+26*muscle+bord)*Cos(a)-4-8*muscle);
        }
        f.Modeler(18,12,(u,v)=>Dos(u,v,0),(u,v)=>T(JGBleu,.81f+.22f*u),JGAcier);
        for(int a=0;a<=1;a++){
            f.Modeler(18,2,(u,v)=>Dos(u,a+(v-.5f)*.023f,1+Sin(PI*v)),(u,v)=>0xc88741,JGDorure);
            for(int j=0;j<3;j++)JGClou(f,Dos(a==0?.041f:.959f,.08f+j*.416f,1),3.8f);
        }
        JGBride(f,s,-148,91,98,-11,22);
        JGBride(f,s,-298,67,75,-5,19);
        JGPlastron(f,s,false);
        // Deux écailles au-dessus du cou-de-pied. Le soleret pivote en dessous.
        for(int l=0;l<2;l++){
            int lame=l;
            V Ecaille(float u,float v){
                float a=(u-.5f)*3.67f;
                float r=68-lame*3+7*(1-v);
                return P(r*Sin(a),-392+26*lame+37*v+22*Pow(Max(0,Cos(a)),5),
                         (r+13)*Cos(a)+6);
            }
            f.Modeler(20,4,Ecaille,(u,v)=>T(JGBleu,1.12f-.22f*v),JGAcier);
            f.Modeler(20,1,(u,v)=>Ecaille(u,v*.119f)+P(0,0,1.5f),(u,v)=>JGOr,JGDorure);
        }
    }

    static void SoleretGarde(Forme f,int s){
        // L'empeigne et la semelle partagent leurs profils. Les lames se chevauchent
        // vers la pointe, avec un léger déport du gros orteil vers l'intérieur.
        V Tranche(float a,float y,float rayon,float avant,float arriere,float creux=0){
            float z=Cos(a),x=Sin(a),pointe=Max(0,z);
            float galbe=1+.174f*z+.114f*Abs(z)-.038f*Cos(4*a);
            float levee=3*SmoothStep(0,1,(z-.75f)*4);
            return P(rayon*x*galbe-7*s*pointe,y+creux*SmoothStep(0,1,-z*2)+levee,
                     .5f*(avant-arriere+z*(avant+arriere)));
        }
        const int tour=28;
        V Fond(float t)=>Tranche(2*PI*t,-98,75,220,101,16);
        f.Modeler(tour,3,(u,v)=>{
            float galbe=SmoothStep(0,1,Min(1,v*2));
            return Tranche(2*PI*u,-98+34*v,75+4*galbe,220+10*galbe,
                           101+7*galbe,16*(1-v));
        },(u,v)=>v<.3f?0x231c23:0x39252a,Peausserie,true);
        for(int j=0;j<tour;j++)
            f.Tri(P(0,-.098f,.066f),Fond((j+1f)/tour)*.001f,Fond(j/(float)tour)*.001f,
                  0x2e2026,Peausserie,V.down);
        // Talon court biseauté, fermé sous le pied. Les deux appuis restent à -98 mm.
        f.Bloc(P(0,-.081f,-.054f),P(.113f,.026f,.095f),.014f,0x342127,Peausserie);
        f.Bloc(P(0,-.096f,-.054f),P(.111f,.004f,.094f),.013f,0x21191f,Peausserie);
        V[] dessous={P(-42.5f,0,-47),P(-55.5f,0,-34),P(-55.5f,0,34),P(-42.5f,0,47),
                     P(42.5f,0,47),P(55.5f,0,34),P(55.5f,0,-34),P(42.5f,0,-47)};
        V milieu=P(0,-.098f,-.054f);
        for(int k=0;k<8;k++)f.Tri(milieu,milieu+.001f*dessous[(k+1)%8],milieu+.001f*dessous[k],0x21191f,Peausserie,V.down);
        f.Modeler(tour,3,(u,v)=>Tranche(2*PI*u,-66+10*v,80,231,109),
                  (u,v)=>v<.5f?0x79432a:0xc08140,Peausserie,true);

        // Les sections supérieures se resserrent à mesure que le pied rejoint la cheville.
        var profils=new (float y,float r,float avant,float arriere)[]{
            (-64,78,228,107),(-45,77,221,105),(-31,75,203,102),
            (-15,73,167,97),(1,68,125,89),(23,63,93,79),(46,60,75,69),(62,51,57,59)
        };
        V FormePied(float a,float rang,float epaisseur){
            float t=Clamp(rang,0,profils.Length-1);
            int k=Min(FloorToInt(t),profils.Length-2);
            float u=t-k;
            var p=profils[k];var q=profils[k+1];
            float arrete=Pow(Abs(Cos(a)),19);
            float relief=epaisseur+7*arrete*Sin(PI*t/7);
            return Tranche(a,Lerp(p.y,q.y,u)+epaisseur*.46f,
                Lerp(p.r,q.r,u)+epaisseur,Lerp(p.avant,q.avant,u)+relief,
                Lerp(p.arriere,q.arriere,u)+relief);
        }
        f.Modeler(tour,14,(u,v)=>FormePied(2*PI*u,v*7,0),
                  (u,v)=>0x3f2626,Peausserie,true);
        // Coque de talon et retour doré autour de la cheville.
        V Talon(float u,float v,float relief){
            float a=PI+(u-.5f)*2.52f;
            return FormePied(a,Lerp(.19f,4.42f+1.27f*Pow(Max(0,-Cos(a)),5),v),relief);
        }
        f.Modeler(20,8,(u,v)=>Talon(u,v,3),(u,v)=>T(JGBleu,.79f+.19f*Sin(PI*u)),JGAcier);
        f.Modeler(20,2,(u,v)=>Talon(u,.951f+v*.058f,4+Sin(v*PI)),(u,v)=>JGOr,JGDorure);
        f.Modeler(20,1,(u,v)=>Talon(u,.042f*v,4),(u,v)=>JGOr,JGDorure);
        for(int a=0;a<2;a++)JGClou(f,Talon(a==0?.087f:.913f,.64f,4),4.4f);

        // La première lame coiffe la pointe. Les suivantes couvrent la ligne
        // de jonction précédente et se retournent sur les flancs du pied.
        for(int j=0;j<5;j++){
            int lame=j;
            float depart=j==0?.13f:j+.21f;
            float fin=j==0?1.49f:j==4?6.57f:j+1.5f;
            V Plaque(float u,float v,float ajout){
                float a=(u-.5f)*(3.39f-.139f*lame);
                float pointe=Pow(Max(0,Cos(a)),9);
                float t=Lerp(depart,fin,v)+(lame==0?.208f*v:.208f)*(1-pointe);
                return FormePied(a,t,2.05f+3.05f*(1-v)+ajout);
            }
            f.Modeler(20,5,(u,v)=>Plaque(u,v,0),
                (u,v)=>T(JGBleu,.797f+.206f*(1-v)+.13f*Sin(PI*u)),JGAcier);
            f.Modeler(20,2,(u,v)=>Plaque(u,v*.116f,1+Sin(v*PI)),
                (u,v)=>JGOr,JGDorure);
            f.Modeler(20,1,(u,v)=>Plaque(u,0,-4+4.8f*v),
                (u,v)=>0x956335,JGDorure);
            if(j==0){
                f.Modeler(8,4,(u,v)=>Plaque(.5f+(u-.5f)*(.266f-.235f*v),.141f+.738f*v,1.5f),
                    (u,v)=>JGOr,JGDorure);
            }
            for(int a=0;a<2;a++)JGClou(f,Plaque(a==0?.046f:.954f,.37f,0),3.3f);
        }
        // Les rosaces restent sur le pied quand la cheville fléchit.
        for(int a=-1;a<=1;a+=2){
            V p=P(a*.066f,.007f,-.001f);
            f.Rod(p-V.right*(a*.011f),p+V.right*(a*.006f),.024f,.026f,JGBuffle,Peausserie,10);
            f.Rod(p+V.right*(a*.006f),p+V.right*(a*.01f),.019f,.018f,JGOr,JGDorure,10);
            f.Ball(p+V.right*(a*.011f),V.one*.008f,Bronze,Or,8);
        }
    }
 }
}
