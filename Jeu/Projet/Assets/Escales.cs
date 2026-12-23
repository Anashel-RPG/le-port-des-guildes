using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 // Les trois torons partagent une surface fermée. Un seul anneau de sommets
 // entre deux sections, même au creux des sillons et dans les coudes.
 internal sealed partial class Forme {
    public void Aussiere(System.Func<float,V> trajet,int sections,float rayon,float pas,int teinte){
        const int n=18;
        const int chanvre=33;
        V precedente=trajet(0),axe=V.zero;
        float distance=0;
        int debut=pts.Count;
        for(int j=0;j<=sections;j++){
            V p=trajet((float)j/sections);
            V suivante=trajet((float)Min(j+1,sections)/sections);
            V tangente=(suivante-precedente).normalized;
            if(j==0)axe=Abs(tangente.y)<.82f?V.up:V.right;
            V b=V.Cross(tangente,axe).normalized;
            axe=V.Cross(b,tangente);
            distance+=V.Distance(p,precedente);
            float phase=2*PI*distance/pas;
            int depart=pts.Count;
            for(int k=0;k<n;k++){
                float a=2*PI*k/n+phase;
                float c=Cos(a),s=Sin(a);
                V radial=axe*c+b*s;
                V tour=b*c-axe*s;
                float creux=Cos(k*PI/3);
                float r=rayon*(.871f-.129f*creux);
                float pente=rayon*.387f*Sin(k*PI/3);
                V normale=(radial-tour*(pente/r)+tangente*(2*PI*pente/pas)).normalized;
                float ton=k<6?.96f:k<12?1.058f:.91f;
                Add(p+radial*r,normale,T(teinte,ton),chanvre,.83f-.17f*creux);
                if(j==0)continue;
                int i=depart+k,l=depart+(k+1)%n;
                I(i-n,l-n,i);I(l-n,l,i);
            }
            precedente=p;
        }
        int fin=debut+sections*n;
        int a0=Add(trajet(0),(trajet(0)-trajet(1f/sections)).normalized,teinte,chanvre,.62f);
        int a1=Add(trajet(1),(trajet(1)-trajet(1-1f/sections)).normalized,teinte,chanvre,.62f);
        for(int j=0;j<n;j++){
            int k=(j+1)%n;
            I(a0,debut+k,debut+j);I(a1,fin+j,fin+k);
        }
    }
 }
 internal sealed partial class Rade {
    // La main courante garde son tracé entre les deux côtés du seuil.
    static void MainCourante(Forme f,V a,V b,float fleche){
        V Trace(float u)=>V.Lerp(a,b,u)-V.up*(4*fleche*u*(1-u));
        f.Aussiere(Trace,CeilToInt(V.Distance(a,b)*65),.04f,.298f,0xc58449);
    }
    static void Amarrage(Forme f,V p){
        // Trois tours à coins arrondis épousent le chanfrein du pieu.
        V Tour(float u){
            float a=6*PI*u;
            float x=Cos(a),z=Sin(a);
            float xx=x*x*x,zz=z*z*z;
            float r=.175f/Pow(xx*xx+zz*zz,1/6f);
            return p+P(-r*x,.57f+.202f*u+.003f*Sin(a*2),r*z);
        }
        f.Aussiere(Tour,264,.037f,.253f,0xd6aa74);
        // Sur la face intérieure, les deux bouts sont repris sous la bride croisée.
        V Bout(float u,int sens){
            float haut=sens<0?0:1;
            return V.Lerp(Tour(haut),p+P(-.18f,.662f,sens*.102f),u)
                +P(-.046f*Sin(u*PI),0,0);
        }
        for(int sens=-1;sens<=1;sens+=2)
            f.Aussiere(u=>Bout(u,sens),17,.034f,.234f,0xd99a52);
        V Bride(float u)=>p+P(-.176f-.086f*Sin(u*PI),.733f-.138f*u,.102f-.205f*u);
        f.Aussiere(Bride,34,.032f,.216f,0xe6b77d);
    }
    // Chaque racine se place sur le bloc qui la porte. L'ouverture de la cale
    // et les anneaux ont leur propre marge, mesurée depuis l'axe des pieux.
    static float DistancePieu(float z){
        float d=z+5.68f;
        return Abs(d-3.21f*Round(d/3.21f));
    }
    static bool JointLibre(float z){
        float d=DistancePieu(z);
        return d>.319f&&Abs(d-.873f)>.339f&&(z<3.83f||z>7.4f);
    }
    void Retombee(Forme f,V racine,int nombre,float phase){
        V q=racine;
        for(int i=0;i<nombre;i++){
            float a=phase+i*2.42f;
            V bout=racine+P(.094f+.011f*Cos(a),i==0?.019f:.042f-i*.048f,.036f*Sin(.78f*i+phase));
            f.Rod(q,bout,.006f,.005f,0x667726,Feuille,5,false);
            for(int s=-1;s<=1;s+=2){
                float k=(.84f+.19f*Sin(a+s))*(1-.052f*i);
                V pointe=bout+P(.039f+.012f*Cos(a),-.058f+.036f*Sin(a+s),s*.091f)*k;
                Brin(f,bout,pointe,.029f*k,i==0?0xb5c840:s==1?0x799333:0x577b2b);
            }
            q=bout;
        }
    }
    void Marguerites(Forme f,V racine,int nb,float taille){
        float phase=racine.z*32.02f+racine.x*11.1f;
        float ecart=DistancePieu(racine.z);
        // Limiter le feuillage sous la courbe réelle de l'aussière.
        float u=Clamp01((ecart+.137f-.174f)/2.862f);
        float plafond=.662f-1.214f*u*(1-u)-.066f;
        if(racine.x<4.745f)plafond=.459f;
        float libre=plafond-racine.y;
        if(libre<.08f)return;
        for(int j=0;j<19;j++){
            float a=phase+j*2.39996f;
            V d=P(Cos(a),0,Sin(a));
            float l=(.121f+.043f*Cos(a*3.27f))*taille;
            float h=Min(libre*.51f,(.092f+.043f*Sin(a*4.52f))*taille);
            int ton=j%3==0?0x558127:j%3==1?0x8ea42e:0xc1c84b;
            Brin(f,racine,racine+d*l+V.up*h,l*.267f,ton);
        }
        for(int i=0;i<nb;i++){
            float a=phase+i*2.39996f;
            V d=P(Cos(a),0,Sin(a));
            float r=Min(.325f*libre,taille*(.049f+.012f*Sin(a*5.11f)));
            float h=Min(libre-r*1.22f,taille*(.161f+.041f*Cos(2.14f*a)));
            V tete=racine+d*(.105f*Sqrt((i+.14f)/nb)*taille)+V.up*h;
            V coude=V.Lerp(racine,tete,.52f)-d*.018f;
            f.Rod(racine,coude,.0046f,.0035f,0x577729,Feuille,4,false);
            f.Rod(coude,tete,.0035f,.0028f,0x8b9c36,Feuille,4,false);
            V regard=P(.48f,.87f,-.36f)+d*.377f;
            Fleurette(f,tete,regard,r,a,i==2&&Cos(phase)>.3f?0xffcf28:0xfffbe8,9);
#if PORT_ESSAI
            corollesQuai++;
#endif
        }
    }
    // La maçonnerie, les pousses et les ferrures restent en dehors du passage du joueur.
    void Escales(){
        var f=new Forme();
        var r=new System.Random(814);
        float U(float a,float b)=>a+(b-a)*(float)r.NextDouble();
        int[] verts={0x799638,0x739328,0x658833,0x96af39,0x567633,0x809329};
        void JointVivant(V p,float taille,int nb,bool bouton=false){
            int fond=verts[r.Next(verts.Length)];
            for(int m=0;m<nb;m++){
                float a=m*2.39996f+p.z;
                V pointe=P(Cos(a),0,Sin(a));
                V l=P(-pointe.z,0,pointe.x)*U(.004f,.016f)*taille;
                V bas=p+pointe*U(0,.036f)*taille-V.up*.004f;
                float h=U(.037f,.143f)*taille;
                V sommet=bas+pointe*h*U(.5f,1.15f)+V.up*h;
                V haut=V.Lerp(bas,sommet,.61f)+V.up*(.229f*h);
                int ton=verts[r.Next(verts.Length)];
                V n=(V.up*.73f-pointe*.68f).normalized;
                f.Face(bas-l*.3f,bas+l*.3f,haut+l,haut-l,T(fond,.69f),Feuille,n);
                f.Tri(haut-l,haut+l,sommet,ton,Feuille,n);
                if(bouton&&m==3){
                    V tete=haut+V.up*(.073f*taille);
                    f.Rod(haut,tete,.0025f,.0018f,fond,Feuille,4,false);
                    for(int j=0;j<5;j++){
                        float an=j*PI*.4f;
                        V d=P(Sin(an),.31f,Cos(an))*.015f*taille;
                        f.Ball(tete+d,P(.012f,.006f,.011f)*taille,0xffedb4,0,5);
                    }
                    f.Ball(tete+V.up*.011f*taille,V.one*.008f*taille,0xe69e25,0,5);
                }
            }
        }
        // Le ressac creuse les arêtes du côté mer. L'assise supérieure déborde.
        var maree=new System.Random(617);
        float Sel(float a,float b)=>a+(b-a)*(float)maree.NextDouble();
        void Moellon(V p,float w,float h,float l,float b,int c){
            float x=w*.5f,z=l*.5f;
            V[] tour={P(-x+b,0,-z),P(-x,0,-z+b),P(-x,0,z-b),P(-x+b,0,z),
                P(x-b,0,z),P(x,0,z-b),P(x,0,z*.38f),P(x,0,-z*.21f),
                P(x,0,-z+b),P(x-b,0,-z)};
            V Dessus(V q)=>p+V.up*(h*.5f)+P(q.x*(1-b*.68f/x),0,q.z*(1-b*.62f/z));
            V Dessous(V q)=>p-V.up*(h*.5f)+q*.937f;
            for(int k=0;k<tour.Length;k++)tour[k].y=b*Sel(.59f,k>=4?1.48f:.92f);
            for(int k=0;k<tour.Length;k++){
                V a=tour[k],d=tour[(k+1)%tour.Length];
                V a0=Dessous(a)-V.up*(a.y*.937f),d0=Dessous(d)-V.up*(d.y*.937f);
                V a1=p+P(a.x,-h*.5f+.021f,a.z),d1=p+P(d.x,-h*.5f+.021f,d.z);
                V a2=p+P(a.x,h*.5f-a.y,a.z),d2=p+P(d.x,h*.5f-d.y,d.z);
                V n=P(a.z-d.z,0,d.x-a.x).normalized;
                f.Face(a0,d0,d1,a1,T(c,.65f),Pierre,n,.71f);
                f.Face(a1,d1,d2,a2,c,Pierre,n,.76f);
                f.Face(a2,d2,Dessus(d),Dessus(a),T(c,1.04f),Pierre,(n+V.up).normalized);
                f.Tri(p+V.up*h*.5f,Dessus(a),Dessus(d),c,Pierre,V.up);
            }
        }
        // Les premières amarres sont vues en enfilade depuis la mer.
        // Les groupes alternent entre le pied du bois et le rebord du couronnement.
        var massifs=new (float x,float z,int fleurs,float taille)[]{
            (4.725f,-6.81f,4,.94f),(4.789f,-6.58f,5,.89f),
            (5.018f,-6.35f,5,.88f),(4.735f,-6.064f,7,1.07f),
            (4.943f,-5.987f,6,1.03f),(4.679f,-5.792f,4,.82f),
            (4.718f,-5.498f,6,1.02f),(5.019f,-5.35f,5,.86f),
            (4.718f,-3.015f,4,.87f),(4.91f,-2.788f,6,1.09f),
            (4.684f,-2.549f,5,.89f),(4.737f,-2.311f,5,.93f),
            (5.017f,-2.148f,4,.86f),(4.757f,.421f,6,1.04f),
            (4.716f,.675f,3,.77f),(4.988f,1.087f,4,.93f),
            (4.711f,3.453f,4,.89f),(4.718f,3.679f,5,1.04f),
            (4.809f,7.455f,4,.87f),(4.944f,10.014f,4,.98f)
        };
        int[] pierreMarine={0x857c80,0x897367,0xb09379,0x938583,0x9e8b76,0x9c9193};
        for(int j=0;j<4;j++){
            float z=-15;
            while(z<18.99f){
                float fin=Min(19,z+U(.566f,1.086f));
                if(19-fin<.211f)fin=19;
                bool chapeau=j==0;
                float h=chapeau?.333f: .325f;
                float sommet=.223f-.313f*j+U(-.016f,.014f);
                float largeur=chapeau?U(.488f,.519f):U(.357f,.468f);
                int c=chapeau?T(0xd3bda6,U(.815f,1.072f)):pierreMarine[r.Next(pierreMarine.Length)];
                float x=4.612f+largeur*.5f;
                Moellon(P(x,sommet-h*.5f,(z+fin)*.5f),largeur,h,fin-z-.013f,U(.021f,.06f),c);
                if(chapeau){
                    foreach(var m in massifs){
                        if(m.z<z||m.z>=fin)continue;
                        float place=Clamp(m.z,z+.049f,fin-.049f);
                        Marguerites(f,P(m.x,sommet-.025f,place),m.fleurs,m.taille);
                    }
                    // Quelques brins franchissent le chanfrein et retombent contre le parement.
                    foreach(float site in new[]{-6.135f,-5.268f,-2.921f,-.862f,1.143f,3.51f,7.59f}){
                        if(site<z||site>=fin)continue;
                        V pied=P(4.612f+largeur-.071f,sommet-.023f,site);
                        Retombee(f,pied,site< -4?7:5,site*3.71f);
                    }
                }
                if(j>0&&j<3&&z>-10&&z<9&&Sel(0,1)<.62f){
                    V source=P(4.61f+largeur,sommet-.034f,z+.065f);
                    for(int i=0;i<7;i++){
                        V q=source+P(.006f,-i*.024f,.021f*Sin(i*1.82f));
                        float facteur=Sel(.47f,1.19f);
                        if(JointLibre(source.z))
                            f.Ball(q,P(.022f,.034f,.045f)*facteur,i<3?0x7b8325:0x566525,Feuille,6);
                    }
                }
                if(j==1&&z>-10&&z<11&&JointLibre(z+.055f)){
                    V pied=P(4.612f+largeur-.068f,sommet-.093f,z+.055f);
                    Retombee(f,pied,4+RoundToInt(1+Sin(z*7)),z*4);
                    for(int k=0;k<9;k++){
                        float a=k*2.39996f+z;
                        V pointe=pied+P(.145f+.057f*Sin(a),-.043f+.089f*Cos(a),.111f*Sin(a*4.3f));
                        Brin(f,pied,pointe,.027f,k%2==0?0x7e9431:0x587934);
                    }
                }
                if(chapeau&&z>=-11&&z<11.5f){
                    // Les touffes occupent les joints du couronnement, libres de ferrures.
                    float ecartPieu=DistancePieu(z);
                    if(ecartPieu>.61f&&(z<3.83f||z>7.4f)&&Abs(z+6.32f)>.4f&&Sin(z*13.02f) > -.41f){
                        V racine=P(4.703f+.022f*Cos(7*z),sommet-.016f,z+.035f);
                        FleurettesDeRive(f,racine,1.03f+.23f*Cos(11*z),z*3.799f,4);
                        if(JointLibre(z+.056f))Retombee(f,P(4.612f+largeur-.071f,sommet-.023f,z+.056f),5,z);
                    }
                    JointVivant(P(4.611f,0,z),U(.56f,1.26f),r.Next(11,22),r.Next(3)==0);
                    if(r.Next(3)==0)JointVivant(P(4.693f,.207f,z),.591f,8);
                }
                z=fin;
            }
        }
        // Bord de mer. Pieux doublés, chevilles de laiton, anneaux de fer et torons visibles.
        const int fer=0x48383a,brun=0x824b30;
        void Organeau(float z,float rayon){
            V pivot=P(5.14f,.006f,z);
            f.Rod(pivot-V.right*.18f,pivot+V.right*.024f,.164f,.119f,fer,Or,10);
            f.Rod(pivot+V.right*.021f,pivot+V.right*.056f,.097f,.071f,0xac7142,Or,10);
            f.Ball(pivot+V.right*.078f,P(.073f,.069f,.059f),0x5c3e30,Or,8);
            V Point(float t)=>pivot+P(.088f+.017f*Sin(t),.008f-rayon+rayon*Cos(t),rayon*Sin(t));
            for(int j=0;j<20;j++){
                V a=Point(j*PI*.1f),b=Point((j+1)*PI*.1f);
                f.Rod(V.LerpUnclamped(a,b,-.13f),V.LerpUnclamped(a,b,1.13f),.039f,.039f,
                    j==1||j==14?0x85533d:0x503638,Or,9,false);
            }
        }
        for(int k=-2;k<=6;k++){
            float z=-5.68f+k*3.21f;
            V p=P(5.137f,0,z);
            f.Bloc(p-V.up*.22f,P(.251f,1.469f,.319f),.027f,brun,Bois);
            f.Bloc(p+P(-.197f,.518f,0),P(.291f,.695f,.289f),.041f,0xa0532b,Bois);
            for(int j=0;j<3;j++){
                V baseFente=p+P(-.258f+.061f*j,.866f,-.093f);
                f.Tri(baseFente,baseFente+V.right*.011f,baseFente+P(-.021f,0,.145f),0x583026,Bois,V.up);
            }
            for(int q=0;q<2;q++){
                V bande=p+V.up*(.31f-.836f*q);
                f.Box(bande,P(.278f,.066f,.339f),fer,Or);
                f.Ball(bande+V.right*.139f,V.one*.029f,0xeaaa63,Or,8);
            }
            V pilier=P(4.94f,0,z);
            Amarrage(f,pilier);
            // L'intervalle 3–4 reste libre devant la descente en pierre.
            if(k>=6||k==3)continue;
            Organeau(z+.875f,.152f);
            Organeau(z+2.34f,.145f);
            V Corde(float u)=>pilier+P(0,.662f-1.214f*u*(1-u),.174f+2.862f*u);
            f.Aussiere(Corde,196,.052f,.318f,0xd6a971);
        }
        f.Finish("Pierres et organeaux",port,pigment);
        f=new Forme();
        // Casiers en chêne. Les mailles se rabattent contre le flanc côté mer.
        void Casier(float z,float s){
            V p=P(4.27f,0,z);
            f.Box(p+V.up*.43f*s,P(.94f,.85f,.94f)*s,0x653829,Bois);
            for(int i=-1;i<=1;i+=2){
                for(int k=-2;k<=2;k++){
                    int teinte=T(0xbd703a,Sel(.74f,1.13f));
                    f.Box(p+P(i*.479f,.42f,k*.18f)*s,P(.036f,.79f,.169f)*s,teinte,Bois);
                    f.Box(p+P(k*.18f,.42f,i*.479f)*s,P(.169f,.79f,.036f)*s,teinte,Bois);
                }
                for(int k=-1;k<=1;k+=2){
                    f.Box(p+P(i*.465f,.43f,k*.465f)*s,P(.142f,.87f,.142f)*s,Chene,Bois);
                    float h=.43f+k*.37f;
                    f.Box(p+P(i*.48f,h,0)*s,P(.13f,.126f,1.04f)*s,0xdf9854,Bois);
                    f.Box(p+P(0,h,i*.48f)*s,P(.93f,.126f,.13f)*s,0xdf9854,Bois);
                }
            }
            for(int i=-5;i<=5;i++)for(int sign=-1;sign<=1;sign+=2){
                V Maille(int k){
                    float u=k/12f,v=Clamp(i*.18f+sign*(u-.5f),-.49f,.49f);
                    float pli=Sin(PI*u);
                    return p+P(.565f+.045f*pli,.87f-.83f*u-.05f*pli,v)*s;
                }
                for(int k=0;k<12;k++){
                    V a=Maille(k),b=Maille(k+1);
                    if(Abs(a.z-b.z)>.001f)f.Rod(a,b,.006f,.006f,sign==1?0xd6af71:0xa88154,Toile,5,false);
                }
            }
            for(int i=0;i<=5;i++){
                V bout=p+P(.565f,.87f,-.45f+i*.18f)*s;
                f.Rope(bout,bout-V.right*s,.009f,.011f,0xc69356,5);
                f.Ball(bout,P(.019f,.021f,.028f),0xf1b560,Bois,6);
            }
        }
        Casier(-.35f,.516f);
        Casier(3.13f,.614f);
        Casier(5.21f,.632f);
        Casier(7.55f,.62f);
        // Descente extérieure, sous les grandes amarres.
        for(int i=0;i<8;i++){
            float z=4.29f+i*.341f,h=.218f-Max(0,i-1)*.193f;
            f.Bloc(P(5.633f,(h-1.26f)*.5f,z),P(1.164f,h+1.26f,.336f),.036f,T(0xc9b296,U(.72f,1.04f)));
            f.Bloc(P(6.26f,(h-1.162f)*.5f,z),P(.198f,h+1.367f,.34f),.033f,0xa59b88);
            if(i<=3)JointVivant(P(6.104f,h,z+.16f),.76f,12,i==1);
        }
        // Les deux niveaux du seuil et les plantes entre les contremarches.
        for(int i=-3;i<=3;i++)if(i!=0&&i!=-1){
            float z=i*Travee+2.04f;
            for(int s=-1;s<=1;s+=2){
                for(int m=0;m<6;m++){
                    float delta=U(.343f,.503f)*s;
                    JointVivant(P(-5.859f,.114f,z+delta),U(.36f,.69f),8,m==2);
                    JointVivant(P(-5.49f,.002f,z+delta*1.23f),U(.31f,.91f),10,m==4);
                }
            }
        }
        for(int s=-1;s<=1;s+=2){
            for(int m=0;m<9;m++){
                float delta=U(.385f,.664f)*s;
                JointVivant(P(-5.729f,.002f,1.286f+delta),U(.48f,.975f),10,m%4==0);
                JointVivant(P(-5.833f,.066f,1.286f+delta),.437f,6);
            }
        }
        f.Finish("Laisse de haute mer et seuils",port,pigment);
    }
 }
}
