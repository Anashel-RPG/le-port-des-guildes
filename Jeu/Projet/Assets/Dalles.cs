using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Rade {
    // Décor uniquement. Le FBX et les bandes planes du quai gardent les collisions.
    void Dalles(){
        const float gauche=-5.16f,droite=4.61f,fin=11.94f;
        const float seuil=-4.65f,rigole=4.24f;
        const int calcaire=13;
        var sol=Node("Dallage 3D",port,V.zero);
        var rand=new System.Random(93041);
        float Entre(float a,float b)=>a+(b-a)*(float)rand.NextDouble();
        var patine=new System.Random(23108);
        float Grain(float a,float b)=>a+(b-a)*(float)patine.NextDouble();
        var f=new Forme();
        var j=new Forme();
        var feuillage=new Forme();
        var racines=new System.Random(17031);
        float Vent(float min,float max)=>min+(float)racines.NextDouble()*(max-min);
        int[] tons={0xbdae9e,0xcbb8a7,0xb4a89f,0xc9bda9,0xc5ab99,0xd3bea4,
                    0xb2a39e,0xbfb4a7,0xb8aba6,0xbbad9e,0xc6b79f,0xb9aaa3};
        int[] herbes={0x899535,0x728d2d,0x657523,0x9da634,0x748f31,0xbfb951};
        int[] roche={0x8d765c,0xbd9f80,0xd8bf97,0xbca89b,0xa9977b};

        // Même déformation continue pour les deux pierres d'un joint. Les lignes
        // se redressent aux quatre limites et le filet côté mer reste droit.
        V Trace(float x,float z){
            float bx=Clamp01(Min(x-gauche,droite-x)*2.5f)*Clamp01(Abs(x-rigole)*3);
            float bz=Clamp01((fin-Abs(z))*2.5f);
            float dx=.028f*Sin(1.35f*x+2.34f*z)+.016f*Cos(3.92f*z-x);
            float dz=.084f*Sin(.82f*x+.94f*z)+.021f*Sin(2.61f*x-1.62f*z);
            return P(x+bx*dx,0,z+bz*dz);
        }
        void Eclat(V p,float s,int couleur){
            // Toute la base de l'éclat plonge dans le lit de mortier.
            V c=p+V.up*(s*.22f);
            V a=p+P(s,-.041f,0);
            for(int i=1;i<=5;i++){
                float an=i*PI*.4f;
                V b=i==5?p+P(s,-.041f,0):p+P(Cos(an)*s,-.041f,-Sin(an)*s*.78f);
                V m=V.Lerp(a,c,.9f)+P((a.x-p.x)*.65f,0,(a.z-p.z)*.65f);
                V n=V.Lerp(b,c,.9f)+P((b.x-p.x)*.65f,0,(b.z-p.z)*.65f);
                j.Tri(c,m,n,couleur,Pierre);
                j.Face(a,b,n,m,T(couleur,.76f),Pierre);
                a=b;
            }
        }
        void Joint(float x,float z){
            if(x<gauche+.17f||x>droite-.17f||Abs(z)>fin-.17f)return;
            float bord=InverseLerp(1.64f,4.2f,Abs(x));
            float zone=.56f+.44f*Sin(z*2.86f+x*3.52f);
            // Six valeurs par brin sont tirées sur la graine des pavés.
            // Préserver la taille et la place des pierres en isolant les nouvelles pousses.
            if(Entre(0,1)<(.023f+.255f*bord)*zone){
                int nombre=rand.Next(4,11);
                rand.NextDouble();
                for(int k=0;k<nombre;k++){
                    for(int m=0;m<5;m++)rand.NextDouble();
                    rand.Next(herbes.Length);
                }
            }
            if(Entre(0,1)<.052f+.15f*bord){
                int nb=rand.Next(2,6);
                for(int a=0;a<nb;a++){
                    V q=Trace(x+Entre(-.009f,.009f),z+Entre(.018f,.116f));
                    Eclat(q,Entre(.011f,.031f),roche[rand.Next(roche.Length)]);
                }
            }
        }

        // Garder les contours au niveau du mortier, par bandes de 25 cm.
        // Les chanfreins et le dessus de chaque pierre restent dans ce contour.
        var bords=new List<(V a,V b)>[97];
        for(int k=0;k<bords.Length;k++)bords[k]=new List<(V,V)>();
        int Bande(float z)=>(int)((z+12)*4);
        var joints=new List<(float x,float z,float finX,float finZ)>();
        bool Ouvert(V p){
            p.y=-.041f;
            int passages=0;
            foreach(var (a,b) in bords[Bande(p.z)]){
                if((a.z>p.z)!=(b.z>p.z)){
                    float x=a.x+(b.x-a.x)*(p.z-a.z)/(b.z-a.z);
                    if(x>p.x)passages+=b.z>a.z?1:-1;
                }
                if(p.x<Min(a.x,b.x)-.003f||p.x>Max(a.x,b.x)+.003f)continue;
                V v=b-a,w=p-a;
                float t=Clamp01(V.Dot(w,v)/v.sqrMagnitude);
                if((w-v*t).sqrMagnitude<.003f*.003f)return false;
            }
            return passages==0;
        }

        // Contour dans le sens horaire vu de dessus. Les trois anneaux suivent
        // les mêmes rayons pour conserver les ébréchures jusqu'à la couronne.
        var piedMur=new V[32];var arete=new V[32];var levre=new V[32];var couronne=new V[32];
        var cassure=new V[6];
        var coin=new V[4];
        void PierreTaillee(float x0,float z0,float x1,float z1,int teinte,float h,int faceFendue){
            float jeu=Entre(.004f,.0075f);
            float bas=z0+jeu,haut=z1-jeu,ouest=x0+jeu,est=x1-jeu;
            coin[0]=P(ouest,0,bas);coin[1]=P(ouest,0,haut);
            coin[2]=P(est,0,haut);coin[3]=P(est,0,bas);
            if(faceFendue>=0){
                int s=faceFendue==0?1:-1;
                coin[faceFendue]=P(cassure[s>0?0:5].x+s*.0023f,0,s>0?bas:haut);
                coin[faceFendue+1]=P(cassure[s>0?5:0].x+s*.0023f,0,s>0?haut:bas);
            }
            V centre=(coin[0]+coin[1]+coin[2]+coin[3])*.25f;
            V sommet=Trace(centre.x,centre.z)+V.up*h;
            float penteX=Entre(-.012f,.012f),penteZ=Entre(-.016f,.016f);
            V normale=P(-penteX,1,-penteZ).normalized;
            float usure=Entre(.011f,.026f);
            int n=0;
            void Point(V point,float casse,bool faille,bool detail=false){
                V q=Trace(point.x,point.z);
                V rayon=sommet-q;rayon.y=0;
                V dir=rayon.normalized;
                float y=Clamp(h-penteX*rayon.x-penteZ*rayon.z-.0015f,-.009f,.010f);
                float b=faille?Entre(.001f,.004f):usure*(detail?Grain(.68f,1.07f):Entre(.6f,1.14f))+casse;
                piedMur[n]=q-V.up*.041f;
                arete[n]=q+V.up*(y-Min(.025f,.004f+b*.59f+Grain(0,.003f)));
                levre[n]=q+dir*b+V.up*(y-Min(.011f,.002f+casse*.34f));
                float epaule=faille?.005f:detail?Grain(.012f,.024f):Entre(.011f,.024f);
                couronne[n]=q+dir*(b+epaule)+V.up*y;
                n++;
            }
            float retour=.034f;
            for(int i=0;i<4;i++){
                V a=coin[i],b=coin[(i+1)%4];
                V d=(b-a).normalized;
                bool faille=i==faceFendue;
                float longueur=(b-a).magnitude;
                float t0=Min(longueur*.19f,Entre(.012f,.056f));
                float t1=Min(longueur*.19f,Entre(.011f,.053f));
                if(faille){
                    int s=i==0?1:-1;
                    Point(a+d*.009f,0,true);
                    for(int k=1;k<=4;k++)Point(cassure[s>0?k:5-k]+V.right*(s*.0023f),0,true);
                    Point(b-d*.009f,0,true);
                    retour=0;
                    continue;
                }
                bool abime=Entre(0,1)<.13f;
                if(abime)t0=Min(longueur*.26f,.089f);
                V dedans=P(d.z,0,-d.x);
                // Les coins adoucis et les coins cassés gardent des profils distincts.
                if(!abime&&retour>0&&Grain(0,1)<.77f)
                    Point(a+(d*t0+dedans*retour)*Grain(.22f,.37f),0,false,true);
                Point(a+d*t0,abime?Entre(.011f,.032f):0,false);
                int inter=longueur>.72f?2:1;
                for(int k=1;k<=inter;k++){
                    float t=(k+Entre(-.2f,.2f))/(1+inter);
                    float eclat=Entre(0,1)<.084f?Entre(.008f,.024f):0;
                    V q=V.Lerp(a,b,t)+dedans*Entre(-.0018f,.005f);
                    if(eclat>0&&longueur*t>t0+.07f&&longueur*(1-t)>t1+.07f){
                        Point(q-d*Grain(.033f,.055f),0,false,true);
                        V versCentre=(centre-q).normalized;
                        Point(q+versCentre*eclat*.62f,eclat,false);
                        Point(q+d*Grain(.021f,.046f),0,false,true);
                    }else Point(q,eclat,false);
                }
                Point(b-d*t1,0,false);
                retour=t1;
            }
            for(int i=0;i<n;i++){
                int k=(i+1)%n;
                V basA=piedMur[i],basB=piedMur[k];
                for(int ligne=Bande(Min(basA.z,basB.z)-.003f);ligne<=Bande(Max(basA.z,basB.z)+.003f);ligne++)
                    bords[ligne].Add((basA,basB));
                V tangent=arete[k]-arete[i];
                V dehors=P(-tangent.z,0,tangent.x).normalized;
                float entaille=Clamp01((couronne[i].y-levre[i].y-.002f)*125f);
                V pan=(dehors*(.53f+entaille*.45f)+V.up).normalized;
                V arrondi=(normale+dehors*(.135f+entaille*.19f)).normalized;
                f.Face(piedMur[i],piedMur[k],arete[k],arete[i],T(teinte,.78f),calcaire,dehors,.64f);
                f.Face(arete[i],arete[k],levre[k],levre[i],T(teinte,.968f-.084f*entaille),calcaire,pan,.90f);
                f.Face(levre[i],levre[k],couronne[k],couronne[i],teinte,calcaire,arrondi,.985f);
                f.DessusDalle(sommet,couronne[i],couronne[k],teinte,calcaire,normale);
            }
            // Une faille suit la même veine des deux côtés de la cassure.
            V milieu=P((x0+x1)*.5f,0,(z0+z1)*.5f);
            float u=Sin(7.67f*x0+z1*4.51f),v=Sin(5.86f*z0-x1*11.5f);
            f.Veine(milieu,u*2.78f,new UnityEngine.Vector2(.5f+u*.223f,.5f+v*.159f),.496f+.092f*Sin(x1*5+z0));
        }

        bool premierPlan=false;
        void Germer(float x0,float z0,float x1,float z1){
            if(z0< -10.5f||z1>11.7f||x0< -4.2f)return;
            float bord=InverseLerp(.88f,3.73f,Abs(x0));
            float rosee=.52f+.24f*Cos(2.96f*z0+x0*1.7f)+.24f*Sin(x0*5f-z0*1.15f);
            float chance=(.139f+.428f*bord)*(.5f+rosee);
            bool proche=!premierPlan&&x0<2.44f&&x1>1.94f&&z0< -1.26f&&z0> -1.83f;
            if(Vent(0,1)>chance&&!proche&&x0!=rigole)return;
            bool sens=proche||(Vent(0,1)<.47f&&x0<rigole);
            float t=proche?Clamp((2.19f-x0)/(x1-x0),.16f,.75f):Vent(.06f,.59f);
            float s=Vent(.72f,1.12f)*(.612f+.547f*bord);
            int count=racines.Next(2,6);
            bool fleur=proche||(bord>.42f&&Vent(0,1)<.24f&&Abs(x0)<4.08f);
            bool plante=false;
            for(int g=0;g<count&&t<.97f;g++){
                float x=sens?Lerp(x0,x1,t):x0,z=sens?z0:Lerp(z0,z1,t);
                V p=Trace(x,z);
                p.y=-.041f;
                // Rechercher le vide entre les deux parois au lieu de planter
                // dans un pavé quand le joint dévie. La tige a 2,4 mm de rayon.
                V axe=sens?V.forward:V.right;
                for(int essai=1;essai<=6&&!Ouvert(p);essai++){
                    p=Trace(x,z)+axe*((essai%2==1?1:-1)*((essai+1)/2)*.003f);
                    p.y=-.041f;
                }
                t+=Vent(.038f,.084f)/(sens?x1-x0:z1-z0);
                if(!Ouvert(p))continue;
                // Couronne des pavés à +11 mm au maximum. Seule la tige nue
                // monte depuis le mortier, les feuilles s'ouvrent au-dessus.
                V baseFeuilles=p+V.up*.054f;
                feuillage.Rod(p,baseFeuilles,.0024f,.0023f,0x495d20,Feuille,5,false);
                float phase=Vent(0,6.28f);
                bool allee=Abs(p.x)<1.68f;
                if(!plante||(!allee&&Cos(phase)>.047f))
                    Trefle(feuillage,baseFeuilles,phase,allee?.688f:Clamp(1.46f*s,.718f,1.253f));
                int n=racines.Next(5,9);
                for(int k=0;k<n;k++){
                    int c=herbes[racines.Next(herbes.Length)];
                    bool brin=k%3==0;
                    float l=Vent(.033f,.101f)*s;
                    float h=Vent(.021f,.057f)*s*(brin?1.64f:1);
                    if(allee)h=Min(h,.048f);
                    FeuilleDuJoint(feuillage,baseFeuilles,phase+k*2.4f,l,h,brin,c);
                    if(k%2==0)FeuilleDuJoint(feuillage,baseFeuilles,phase+k*1.27f,l*.68f,h*.436f,false,0x527220);
#if PORT_ESSAI
                    if(allee)hauteurPassage=Max(hauteurPassage,baseFeuilles.y+h);
#endif
                }
                if(!plante&&fleur&&!allee){
                    FloraisonDuJoint(feuillage,baseFeuilles,phase,proche?.76f:Min(1.06f,s),racines.Next(3,6));
                    if(proche)premierPlan=true;
#if PORT_ESSAI
                    fissuresFleuries++;
#endif
                }
#if PORT_ESSAI
                if(!plante)poches++;
#endif
                plante=true;
                s*=.86f;
            }
        }
        void BlocQuai(float x0,float z0,float x1,float z1,bool rive){
            int teinte=T(tons[rand.Next(tons.Length)],Entre(.973f,1.027f));
            float h=Entre(-.003f,.009f);
            if(rive)h-=.003f;
            if(!rive&&x1-x0>.585f&&Entre(0,1)<.105f){
                // Deux pierres distinctes de même grain bordent une faille brisée.
                float milieu=(x0+x1)*.5f,ecart=Entre(-.092f,.092f);
                for(int k=0;k<=5;k++){
                    float t=k*.2f;
                    float x=milieu+ecart*(2*t-1)+Entre(-.027f,.027f);
                    cassure[k]=P(x,0,Lerp(z0,z1,t));
                }
                PierreTaillee(x0,z0,x1,z1,teinte,h,2);
                PierreTaillee(x0,z0,x1,z1,T(teinte,.985f),h+.002f,0);
            }else PierreTaillee(x0,z0,x1,z1,teinte,h,-1);
            Joint(x0,z0);
            joints.Add((x0,z0,x1,z1));
        }
        // Les pierres des rives suivent le quai dans sa longueur. Les rangs
        // centraux changent de profondeur et s'amorcent en quinconce.
        void Rive(float x0,float x1){
            for(float z=-fin;z<fin;){
                float suivant=z+Entre(.56f,1.03f);
                if(fin-suivant<.39f)suivant=fin;
                BlocQuai(x0,z,x1,suivant,true);
                z=suivant;
            }
        }
        Rive(gauche,seuil);
        Rive(rigole,droite);
        int rang=0;
        for(float z=-fin;z<fin;){
            float prochain=z+Entre(.344f,.512f);
            if(fin-prochain<.314f)prochain=fin;
            for(float x=seuil;x<rigole;){
                float suivant=x+Entre(.386f,.851f);
                if(x==seuil)suivant=x+(rang%2==0?Entre(.30f,.47f):Entre(.61f,.81f));
                if(rigole-suivant<.337f)suivant=rigole;
                BlocQuai(x,z,suivant,prochain,false);
                x=suivant;
            }
            z=prochain;
            rang++;
            if(rang%9==0||z==fin){
                f.Finish("Calcaire du quai "+rang,sol,pierre,V.zero,false);
                f=new Forme();
            }
        }
        foreach(var lit in joints)Germer(lit.x,lit.z,lit.finX,lit.finZ);
        // Sur la rive, rattacher chaque bouquet à l'ouverture la plus proche du poteau.
        foreach(V vise in new[]{P(3.199f,0,-6.529f),P(3.674f,0,-6.559f),P(3.746f,0,-6.19f),
                P(4.126f,0,-6.39f),P(4.24f,0,-6.236f),P(4.24f,0,-5.784f),P(4.227f,0,-5.56f)}){
            float ecart=.378f;V site=V.zero;
            foreach(var lit in joints){
                if(lit.finX<2.8f||lit.finZ< -7.02f||lit.z> -5.12f)continue;
                for(int h=0;h<2;h++)for(int pas=1;pas<32;pas++){
                    float t=pas/32f;
                    V test=Trace(h==0?Lerp(lit.x,lit.finX,t):lit.x,h==1?Lerp(lit.z,lit.finZ,t):lit.z);
                    if(V.Distance(test,P(3.44f,0,-6.32f))<.247f)continue;
                    float m=V.Distance(test,vise);
                    if(m>=ecart||!Ouvert(test))continue;
                    ecart=m;site=test;
                }
            }
            if(ecart>=.378f)continue;
            feuillage.Rod(site-V.up*.041f,site+V.up*.014f,.0024f,.0023f,0x42511b,39,5,false);
            Marguerites(feuillage,site+V.up*.013f,7,1.162f);
        }
        j.Finish("Pousses et éclats dans les joints",sol,pigment,V.zero,false);
        feuillage.Finish("Plantain et fleurs des joints",sol,pigment);
    }
 }
}
