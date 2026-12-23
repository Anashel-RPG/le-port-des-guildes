using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Maelle {
    // Les guides sont en millimètres, dans le repère du visage.
    // Le bord remonte au-dessus du pavillon, puis redescend vers la nuque.
    static float Naissance(float a){
        float c=Cos(a);
        return 12+72*c+Min(c,0)*34+5*Sin(a*4+.8f)+3.8f*Cos(9*a);
    }
    static V CuirChevelu(float a,float t,float relief=0){
        float debut=Naissance(a);
        float y=debut+(182-debut)*t;
        float x,z,centre;
        if(y<0){
            float u=-y/110;
            x=151-56*u*u;
            z=156-35*u*u;
            centre=-5+9*u;
        }else{
            float u=Max(0,(y-50)/132);
            float r=Sqrt(Max(.000004f,1-u*u));
            x=151*r;
            z=154*r;
            centre=-5-11*u;
        }
        float decalage=relief+1.5f*Sin(a*13+6*t)+1.5f*Cos(a*7-7*t);
        float hauteur=Clamp01((y-66)/116);
        V n=P(Sin(a)*(1-hauteur),hauteur,Cos(a)*(1-hauteur)).normalized;
        // Épouser le profil du front, jusque dans les creux entre deux mèches.
        int j=Niveau(y);
        var coupe=Profil(j,InverseLerp(profils[j].y,profils[j+1].y,y));
        float volume=SmoothStep(0,1,Clamp01((183-y)*.085f));
        x=Max(x,coupe.x+6*volume);
        float front=Max(0,coupe.y+9*volume-z-centre);
        float c=Max(Cos(a),0);
        float drape=SmoothStep(0,1,Min(1,t*4));
        return P(x*Sin(a),y,centre+z*Cos(a)+front*c*c)+n*(decalage+volume*drape*2);
    }

    // Une raie courte entraîne les vagues de chaque côté du front.
    static void Coiffure(Forme f){
        // Fond des raies entre les mèches. Le premier anneau rentre sous la peau.
        const int tour=84,tranches=22;
        f.Modeler(tour,tranches,(u,v)=>{
            float a=2*PI*u;
            return CuirChevelu(a,v,-19*(1-SmoothStep(0,1,Min(1,v*10))));
        },(u,v)=>Fondre(0x6e2820,0xa34422,.28f+.17f*Sin(u*69+v*6)+.36f*v),Cheveux,true);
        f.RepererRacines(tour,tranches);

        // Les pointes successives se décalent et reviennent sur les mèches du rang inférieur.
        // Le dernier rang inclut l'arrière du crâne, visible pendant toute la promenade.
        for(int couche=0;couche<4;couche++){
            int nombre=couche==0?14:couche==1?16:couche==2?15:11;
            float bord=couche==0?1.854f:couche==1?1.291f:couche==2?1.025f:.842f;
            float bas=couche==0?.017f:couche==1?.188f:couche==2?.425f:.664f;
            for(int j=0;j<nombre;j++){
                int id=17*couche+j;
                float a=Lerp(bord,2*PI-bord,(j+.5f+.153f*Sin(id*1.38f))/nombre);
                float onde=Sin(7.32f*id+.53f),biais=Cos(2.45f*id);
                // L'épi est décentré. Les groupes tournent autour de lui plutôt
                // que de se rejoindre systématiquement sur l'axe de la nuque.
                float nuque=SmoothStep(0,1,InverseLerp(.02f,.64f,-Cos(a)));
                float sens=Lerp(a<PI?1:-1,Sin(2.52f*a+2.4f*couche+.53f*j)>.12f?1:-1,nuque);
                float fin=bas+(.032f+.048f*nuque)*biais;
                float arc=sens*(.22f+.107f*onde+.055f*couche)*(1-.31f*nuque);
                float elan=14+4*onde;
                V n=P(Sin(a),.14f+.24f*couche,Cos(a)).normalized;
                V racine=CuirChevelu(a-arc*.61f,Min(.976f,fin+.343f),-4);
                V pli=CuirChevelu(a-arc*.55f,fin+.277f,elan);
                V vague=CuirChevelu(a+arc*.31f,fin+.154f,elan+3);
                V creux=CuirChevelu(a+arc*.98f,fin+.077f,6+biais*6);
                V pointe=CuirChevelu(a+arc*.41f,fin,15+9*onde);
                if(couche==0){
                    pointe.y-=21+12*onde;
                    pointe.z-=6;
                }
                float taille=(couche==0?16:couche==3?21:23)+onde*2.1f;
                if(nuque>.23f){
                    // Une seule ondulation qui change de sens à des hauteurs différentes.
                    V lat=P(Cos(a),0,-Sin(a));
                    pli+=lat*(12*onde)+n*(7*biais);
                    vague+=lat*(7*biais)-V.up*(13*onde);
                    creux+=(4+10*onde)*n;
                    pointe+=lat*(11*biais);
                    taille*=.867f;
                }
                Volute(f,id,taille,n,racine,pli,vague,creux,pointe);
            }
        }

        // Quelques boucles se détachent de la ligne du crâne. Leur rayon varie de la
        // tempe à l'occiput. Le dernier quart s'enroule vers une pointe de pinceau.
        for(int i=0;i<13;i++){
            float a=1.47f+.278f*i;
            float t=.31f+.23f*(1+Sin(i*2.16f));
            float r=17+4*Sin(4.8f*i);
            V n=P(Sin(a),.22f,Cos(a)).normalized;
            V d=P(Cos(a),0,-Sin(a))*(i%3==1?-1:1);
            V c=CuirChevelu(a,t,14);
            V m=V.up*r,b=d*r,l=n*r;
            Volute(f,60+i,8.7f+.94f*Sin(i),n,
                c-1.55f*b-.88f*l+.46f*m,c-.76f*b+1.1f*m+.33f*l,
                c+.32f*b+.99f*m+l,c+b+.1f*m+.84f*l,
                c+.56f*b-.69f*m+.6f*l,c-.22f*b-.52f*m+.8f*l,
                c-.31f*b+.02f*m+1.05f*l);
        }
        // Groupes en S, boucles retournées et épis de la nuque. Le volume
        // se réduit avant le col. Les pointes se retournent vers la peau.
        for(int j=0;j<23;j++){
            int rang=j<9?0:j<17?1:2;
            int index=j-(rang==0?0:rang==1?9:17);
            int nombre=rang==0?9:rang==1?8:6;
            float p=j*2.399963f+.91f, sens=Cos(p)>.085f?1:-1;
            float a=PI+(index-.5f*(nombre-1)+.22f*Sin(p*3))*(2.4f/nombre);
            float niveau=.123f+.222f*rang+.049f*Sin(p*4.51f);
            V n=P(Sin(a),.115f+.119f*rang,Cos(a)).normalized;
            V d=P(Cos(a),0,-Sin(a))*sens;
            V haut=V.up;
            V centre=CuirChevelu(a,niveau,20+7*Sin(p*5));
            float rayon=13.2f+2.01f*rang+2.9f*Sin(p*3.79f);
            // Le vecteur vertical devient tangent à l’occiput, près du sommet.
            V r=rayon*d, y=rayon*(haut-n*(.09f+.17f*rang)).normalized, z=rayon*n;
            float rythme=.5f+.6f*Sin(p*4.9f);
            V repousse=CuirChevelu(a-.13f*sens,Min(.917f,niveau+.196f),-1);
            V talon=centre-.75f*r+2.13f*y+(-.3f+.32f*rythme)*z;
            V sommet=centre+.14f*r+1.53f*y+.73f*z;
            V tournant=centre+1.09f*r+.47f*y+.81f*z;
            V milieu=centre+.63f*r-.34f*y+.93f*z;
            V pli=centre-.79f*r-.94f*y+z*(.64f+.31f*rythme);
            V bas=centre-(.64f+.43f*rythme)*r-1.94f*y+.21f*z;
            V pointe=centre+.35f*r-2.23f*y-.28f*z;
            V retour=centre+.57f*r-1.67f*y-.48f*z;
            if(j%3==1){
                sommet-=.82f*r;
                tournant-=.92f*r;
                bas-=.53f*y;
                retour+=.87f*r-.91f*y;
            }
            // Deux passes de subdivision coupent les angles sans éloigner la racine.
            V[] Lisser(params V[] guide){
                for(int i=0;i<2;i++){
                    V[] suivant=new V[guide.Length*2];
                    suivant[0]=guide[0]; suivant[suivant.Length-1]=guide[guide.Length-1];
                    for(int k=0;k<guide.Length-1;k++){
                        suivant[k*2+1]=V.Lerp(guide[k],guide[k+1],.248f);
                        suivant[k*2+2]=V.Lerp(guide[k],guide[k+1],.752f);
                    }
                    guide=suivant;
                }
                return guide;
            }
            Volute(f,240+j,9.14f+1.48f*rang+1.85f*Sin(p),n,Lisser(repousse,talon,sommet,tournant,milieu,pli,bas,pointe,retour));
            if(j%3!=0)Volute(f,280+j,2.17f+.79f*Cos(p*2),n,Lisser(repousse,talon-.47f*r,
                sommet+.31f*y,tournant+.71f*r+.35f*z,milieu+.53f*r+.18f*z,
                pli-.43f*r+.45f*z,bas-.34f*r,pointe-.46f*y,retour+.42f*r));
        }
        // La boucle occipitale dévie vers un seul côté et retombe sur la nuque.
        Volute(f,321,14.7f,V.back,P(-86,90,-86),P(-78,117,-142),P(-29,112,-169),
            P(13,88,-181),P(34,61,-194),P(24,22,-192),P(-16,-4,-194),
            P(-31,-27,-179),P(-15,-43,-161),P(-2,-40,-165));
        Volute(f,322,6.2f,V.back,P(-64,125,-81),P(-76,122,-132),P(-48,109,-167),
            P(-10,106,-177),P(27,87,-196),P(48,51,-201),P(37,25,-194),P(16,21,-197));
        Volute(f,323,3.14f,V.back,P(-99,127,-59),P(-74,155,-98),P(-29,139,-144),
            P(-12,115,-164),P(29,100,-185),P(55,69,-179),P(75,54,-153));
        // Raccorder la raie au volume arrière, même de profil.
        Volute(f,308,18,V.forward,P(-7,123,84),P(-88,148,114),P(-65,185,112),
           P(-32,201,103),P(3,195,81),P(20,177,43),P(1,179,29));
        Volute(f,309,16,V.left,P(-19,144,59),P(-38,181,85),P(-65,185,112),
           P(-81,161,133),P(-58,123,141),P(-30,111,133));
        Volute(f,310,14,V.right,P(14,152,44),P(-16,183,86),P(-28,175,126),
           P(-7,157,166),P(-9,106,162),P(13,89,150));
        Volute(f,311,5,V.up,P(-34,132,104),P(-88,161,112),P(-65,188,127),
           P(-36,205,111),P(17,192,78),P(41,200,37),P(29,209,41));
        // Traverses au sommet, séparées par de minces lignes de racines.
        for(int i=0;i<6;i++){
            float z=55-22*i;
            float h=181+8*Cos(i*1.27f);
            Volute(f,74+i,17,V.up,
                P(-73,136,z-4),P(-52,h+1,z+9),P(6,h+13,z+11),
                P(58,h-5,z-6),P(94,h-34,z-21),P(127,112,z-6));
        }

        // Les racines suivent la ligne du front. Des mèches se croisent
        // au-dessus de chaque tempe, derrière les cinq pointes animées.
        for(int cote=-1;cote<=1;cote+=2){
            V n=P(.71f*cote,.26f,.66f).normalized;
            for(int j=0;j<6;j++){
                float u=j/5f,h=u*39;
                Volute(f,120+j+(cote>0?6:0),16-j*.96f,n,
                    P(cote*(15+9*j),113+h,76-7*j),
                    P(cote*(47+5*j),124+h,129-6*j),
                    P(cote*(91+6*j),90+h,134-8*j),
                    P(cote*(124+7*j),83+h,103-11*j),
                    P(cote*(144+4*j),54+h,78-12*j),
                    P(cote*(156+3*j),47+h,34-11*j));
            }
            for(int j=0;j<4;j++){
                float b=11*j;
                Volute(f,135+j+(cote>0?4:0),12-j,n,
                    P(cote*96,88+b,72-10*j),P(cote*144,76+b,89-11*j),
                    P(cote*148,40+b,79-16*j),P(cote*136,29+b,83-15*j),
                    P(cote*137,5+b,65-15*j),P(cote*146,-14+b,76-14*j));
            }
        }
        V face=V.forward;
        // Le contour reste ouvert au-dessus des oreilles.
        Volute(f,148,5.7f,face,P(86,139,65),P(160,135,56),P(180,96,32),
            P(175,64,12),P(180,43,22),P(191,49,35));
        Volute(f,152,2.8f,V.right,P(141,46,8),P(169,55,15),P(181,46,12),
            P(188,26,-10),P(181,6,-26),P(164,7,-31),P(156,17,-22));
        Volute(f,154,3.3f,V.back,P(84,-23,-115),P(129,-42,-108),P(144,-65,-88),
            P(126,-86,-73),P(104,-85,-89),P(107,-72,-103));
        Volute(f,155,3.2f,V.back,P(-54,-8,-133),P(-96,-19,-145),P(-121,-49,-128),
            P(-112,-68,-116),P(-91,-70,-115),P(-93,-60,-128));
        // Le vent du large soulève une grande vague sur la raie.
        Volute(f,163,5,V.right,P(133,82,-27),P(168,102,-42),P(199,86,-44),
                P(199,56,-51),P(179,35,-67),P(163,45,-72));
        Volute(f,164,9,V.right,P(121,43,-85),P(165,42,-88),P(175,12,-99),
                P(157,-8,-107),P(161,-26,-117),P(178,-27,-110),P(183,-10,-102));
        Volute(f,165,3,V.right,P(112,28,-88),P(177,42,-77),P(199,13,-88),P(187,-24,-83),
                P(152,-25,-96),P(139,-43,-114),P(149,-58,-118));
        Volute(f,166,6,V.back,P(73,-37,-107),P(91,-71,-134),P(68,-104,-128),
                P(79,-120,-114),P(96,-117,-100),P(91,-100,-96));
        Volute(f,167,3.1f,V.back,P(54,-54,-88),P(46,-96,-123),P(24,-119,-110),
                P(35,-151,-94),P(51,-147,-84),P(48,-136,-81));
        Volute(f,177,2.41f,V.right,P(145,8,-39),P(164,39,-83),P(181,26,-109),
                P(172,-2,-121),P(147,-17,-107),P(130,-44,-114),P(146,-65,-111));
        // La silhouette se brise en courbes ouvertes près du front et de la nuque.
        Volute(f,181,2.72f,V.right,P(111,89,-71),P(153,123,-64),P(166,139,-42),
                P(161,166,-16),P(133,174,-8),P(119,160,9),P(111,139,41));
        Volute(f,182,2.14f,V.right,P(142,14,-66),P(162,64,-91),P(182,81,-95),
                P(203,65,-83),P(206,43,-54),P(187,29,-39),P(164,33,-59));
        Volute(f,183,2.71f,V.back,P(43,-64,-108),P(91,-91,-112),
                P(115,-82,-111),P(133,-92,-94),P(131,-114,-81),P(112,-118,-65));
        // Boucle sous l’oreille
        Volute(f,414,2.83f,V.back,
            P(114f,10f,-66f),P(136.74f,-5.82f,-62.57f),P(155f,-24f,-58f),
            P(165.06f,-44.28f,-49.44f),P(162f,-65f,-45f),P(153.94f,-72.23f,-47.05f),
            P(144f,-74f,-53f),P(136.63f,-67.38f,-61.08f),P(136f,-60f,-71f),
            P(142.31f,-59.79f,-84.17f),P(151f,-67f,-92f),P(155.75f,-77.93f,-89.34f),
            P(153f,-88f,-81f),P(142.16f,-93.39f,-75.62f),P(128f,-96f,-71f));
        // Nuque fine
        Volute(f,415,1.51f,V.back,
            P(63f,-51f,-98f),P(81.92f,-67.33f,-115.31f),P(99f,-86f,-122f),
            P(106.23f,-95.98f,-110.9f),P(105f,-105f,-96f),P(97.95f,-113.18f,-89.24f),
            P(87f,-120f,-89f),P(71.99f,-122.12f,-100.17f),P(65f,-125f,-116f),
            P(67.98f,-132.17f,-123.57f),P(76f,-139f,-124f),P(81.7f,-139.88f,-115.56f),
            P(85f,-137f,-104f));
        // Mèche arrière
        Volute(f,416,2.2f,V.back,
            P(-52f,-15f,-117f),P(-74.03f,-31f,-133.51f),P(-97f,-48f,-141f),
            P(-117.88f,-60.22f,-130.17f),P(-129f,-73f,-111f),P(-128.44f,-83.83f,-98.98f),
            P(-118f,-91f,-94f),P(-108.63f,-85.55f,-100.82f),P(-106f,-78f,-114f),
            P(-108.02f,-79.83f,-131.77f),P(-109f,-90f,-143f),P(-103.15f,-99.25f,-138.8f),
            P(-96f,-107f,-128f));
        // Retour
        Volute(f,420,2.12f,V.back,
            P(94f,-2f,-94f),P(114.08f,-11.74f,-101.47f),P(134f,-22f,-104f),
            P(148.86f,-29.42f,-96.97f),P(160f,-38f,-86f),P(168.35f,-49.99f,-78.58f),
            P(169f,-61f,-69f),P(159.72f,-66f,-57.34f),P(146f,-64f,-47f),
            P(141.22f,-61.5f,-43.49f),P(138f,-57f,-42f),P(137.94f,-53.47f,-43.01f),
            P(139f,-50f,-45f));
        // La raie part au-dessus de l’œil gauche. La longue courbe effleure
        // le front, puis remonte à la tempe sous la couronne.
        Pencher(f,27,1,P(-39,122,97),P(-43,154,134),P(-20,161,153),
            P(18,145,159),P(55,117,152),P(98,104,139),P(135,109,108),P(160,99,49));
        Pencher(f,21,2,P(-33,95,103),P(-27,139,141),P(-4,130,154),
            P(24,112,157),P(61,94,150),P(104,94,131),P(138,114,105),P(142,126,59));
        Pencher(f,18,3,P(60,103,107),P(104,116,122),P(141,85,115),
            P(160,64,103),P(177,63,84),P(179,88,69),P(157,110,42));
        Pencher(f,6.2f,4,P(14,113,125),P(40,92,160),P(75,88,153),
            P(114,105,136),P(148,108,99),P(165,87,70));
        Pencher(f,25,5,P(-5,104,94),P(-50,145,135),P(-83,143,143),
            P(-103,130,140),P(-122,99,134),P(-148,81,117),P(-157,92,101),P(-145,107,90));
        Pencher(f,24,6,P(-22,121,111),P(-48,147,135),P(-79,125,149),
            P(-96,101,151),P(-125,91,135),P(-143,108,126),P(-142,125,97));
        Pencher(f,14,7,P(-35,98,112),P(-70,107,147),P(-97,89,147),P(-118,65,129),
            P(-146,65,110),P(-158,90,85));
        Volute(f,225,16.8f,V.right,
            P(126.00f,26.00f,-37.00f),P(137.74f,7.30f,-52.73f),P(147.00f,-12.00f,-69.00f),
            P(152.09f,-27.73f,-84.58f),P(150.00f,-45.00f,-97.00f),P(134.44f,-63.90f,-103.35f),
            P(118.00f,-82.00f,-98.00f),P(117.19f,-96.50f,-83.01f),P(117.00f,-109.00f,-65.00f),
            P(110.88f,-118.14f,-57.78f),P(101.00f,-124.00f,-52.00f),P(92.03f,-124.57f,-46.81f),
            P(84.00f,-120.00f,-45.00f),P(82.21f,-114.22f,-48.10f),P(83.00f,-108.00f,-53.00f));
        // Boucle droite
        Volute(f,226,9.1f,V.right,
            P(142.00f,-18.00f,-64.00f),P(139.08f,-32.71f,-80.63f),P(133.00f,-49.00f,-90.00f),
            P(120.22f,-66.34f,-74.14f),P(105.00f,-82.00f,-59.00f),P(89.44f,-96.51f,-72.78f),
            P(82.00f,-111.00f,-95.00f),P(81.93f,-122.90f,-103.06f),P(89.00f,-133.00f,-107.00f),
            P(100.14f,-134.19f,-104.50f),P(112.00f,-131.00f,-99.00f));
        // Nuque gauche
        Volute(f,227,17.8f,V.left,
            P(-111.00f,22.00f,-75.00f),P(-143.86f,6.19f,-70.69f),P(-164.00f,-17.00f,-65.00f),
            P(-158.46f,-29.89f,-61.00f),P(-146.00f,-41.00f,-60.00f),P(-128.52f,-57.95f,-73.35f),
            P(-114.00f,-76.00f,-80.00f),P(-114.91f,-91.16f,-60.69f),P(-114.00f,-102.00f,-37.00f),
            P(-104.48f,-108.88f,-32.20f),P(-92.00f,-111.00f,-33.00f),P(-84.11f,-106.37f,-36.68f),
            P(-78.00f,-99.00f,-42.00f));
        // Nuque relevée
        Volute(f,228,10.3f,V.left,
            P(-98.00f,0.00f,-91.00f),P(-122.44f,-14.48f,-87.48f),P(-136.00f,-34.00f,-86.00f),
            P(-123.30f,-51.79f,-91.76f),P(-102.00f,-66.00f,-93.00f),P(-85.80f,-83.23f,-70.07f),
            P(-80.00f,-105.00f,-53.00f),P(-81.95f,-122.93f,-64.62f),P(-94.00f,-129.00f,-82.00f),
            P(-105.22f,-122.95f,-84.18f),P(-116.00f,-112.00f,-82.00f));
        // Dessin
        Volute(f,229,5.5f,V.right,
            P(133.00f,-26.00f,-82.00f),P(132.27f,-47.44f,-86.68f),P(129.00f,-67.00f,-85.00f),
            P(119.33f,-78.53f,-61.14f),P(106.00f,-89.00f,-39.00f),P(98.26f,-99.63f,-41.39f),
            P(94.00f,-112.00f,-46.00f),P(98.72f,-122.97f,-42.17f),P(101.00f,-133.00f,-37.00f),
            P(92.64f,-140.50f,-35.75f),P(81.00f,-141.00f,-37.00f),P(74.55f,-135.39f,-38.78f),
            P(70.00f,-127.00f,-41.00f));
        Pencher(f,18,8,P(-57,94,84),P(-112,132,112),P(-155,130,105),
            P(-178,111,97),P(-177,87,94),P(-157,76,101),P(-141,93,112));
        Pencher(f,6,18,P(-58,106,109),P(-70,135,144),P(-94,154,155),P(-127,145,143),
             P(-147,119,133),P(-153,88,125),P(-180,81,118),P(-184,96,98));
        Pencher(f,2.8f,19,P(-59,133,111),P(-87,159,150),P(-120,158,154),
             P(-149,139,151),P(-172,144,127),P(-169,160,118));
        Pencher(f,2,20,P(18,112,91),P(56,133,131),P(104,128,134),
             P(141,102,126),P(165,110,107),P(164,128,92));
        for(int s=-1;s<=1;s+=2){
            V n=P(.72f*s,.16f,.76f).normalized;
            float biais=s*7;
            Volute(f,87+s,22,n,P(71*s,133,45),P(107*s,134,103),
                P(113*s,91+biais,117),P(142*s,73,94),P(166*s,89,36),P(179*s,62,-8));
            Volute(f,90+s,18,n,P(94*s,98,43),P(122*s,82,106),
                P(148*s,47+biais,75),P(172*s,41,26),P(171*s,58,-17),P(157*s,31,-52));
            Volute(f,93+s,12,n,P(115*s,75,54),P(145*s,54,85),P(153*s,29,62),
                P(163*s,27,19),P(175*s,42,-8));
            // Accroche-cœurs en avant du tragus. Les pointes libèrent le bas de l'oreille.
            Volute(f,96+s,5.12f,n,P(124*s,52,69),P(131*s,25,91),P(144*s,9,75),
                P(142*s,-9,71),P(131*s,-25,78),P(135*s,-44,83));
            Volute(f,99+s,4.7f,n,P(142*s,42,42),P(148*s,21,64),P(139*s,1,68),
                P(128*s,-15,82),P(138*s,-29,81),P(147*s,-36,69));
            Volute(f,102+s,12,P(s,0,-.44f),P(125*s,24,-56),P(168*s,3,-53),
                P(178*s,-33,-52),P(147*s,-53,-66),P(139*s,-76,-53),P(150*s,-84,-45));
            Volute(f,105+s,6,P(s,0,-.61f),P(131*s,15,-58),P(162*s,-14,-38),
                P(144*s,-42,-34),P(127*s,-52,-26),P(135*s,-75,-19));
        }
    }

    // Les rotations sont appliquées après construction autour du vrai départ de chaque boucle.
    void BouclesMobiles(){
        for(int i=0;i<5;i++){
            V racine=i==0?P(-33,123,101):i==1?P(108,88,62):
                     i==2?P(-108,85,66):i==3?P(19,163,38):P(-31,-35,-121);
            var f=new Forme();
            f.origin=-racine*.001f;
            switch(i){
            case 0:
                // Les mèches de la vague pivotent ensemble.
                Pencher(f,22,9,racine,P(-69,148,126),P(-78,158,139),P(-62,176,156),
                    P(-34,174,165),P(-5,143,171),P(26,114,172),P(61,106,162),
                    P(96,114,147),P(112,134,120));
                Pencher(f,13,10,racine,P(-69,156,139),P(-56,174,171),P(-34,169,177),
                    P(-1,128,179),P(31,94,172),P(65,92,166),P(99,121,146));
                Pencher(f,3.2f,17,racine,P(-50,162,172),P(-21,139,185),
                    P(13,105,182),P(41,89,175),P(69,98,165),P(89,121,145));
                Pencher(f,3,11,racine,P(-78,158,130),P(-59,184,158),P(-33,185,165),
                    P(-9,159,170),P(14,136,170),P(39,126,160));
                Pencher(f,4.4f,22,racine,P(-25,144,161),P(11,100,167),P(36,84,174),
                    P(66,86,167),P(94,106,157),P(110,121,145));
                Pencher(f,1.85f,23,racine,P(-79,149,129),P(-77,179,136),P(-56,192,158),
                    P(-31,183,166),P(-11,148,181),P(26,120,169));
                break;
            case 1:
                Volute(f,111,12.8f,P(.23f,0,1),racine,P(135,103,112),P(174,103,96),
                       P(192,81,85),P(174,60,103),P(156,73,113),P(170,85,118));
                break;
            case 2:
                // Une boucle en S suit le contour de la tempe.
                Pencher(f,16,12,racine,P(-140,124,116),P(-169,118,123),P(-185,91,123),
                    P(-173,66,128),P(-151,63,127),P(-143,79,123),P(-156,90,112));
                Pencher(f,8.65f,13,racine,P(-130,107,126),P(-162,99,132),P(-174,67,119),
                    P(-156,40,105),P(-160,21,104),P(-174,3,110),P(-180,-15,101),
                    P(-171,-37,95),P(-154,-42,93),P(-147,-30,96),P(-155,-24,97));
                Pencher(f,3,14,racine,P(-128,130,106),P(-178,120,131),P(-186,90,141),
                    P(-172,62,128),P(-170,38,118),P(-184,8,111),P(-189,-16,108),P(-170,-43,99));
                Pencher(f,1.56f,24,racine,P(-164,115,119),P(-186,99,115),P(-197,78,115),
                    P(-178,53,124),P(-165,25,125),P(-175,-2,114));
                Pencher(f,1.64f,15,racine,P(-126,136,114),P(-168,128,126),P(-197,105,118),
                    P(-191,73,123),P(-179,42,130),P(-192,26,130),P(-203,32,119));
                Pencher(f,3.7f,16,racine,P(-135,44,84),P(-147,25,83),P(-146,4,84),
                    P(-139,-14,83),P(-145,-36,78));
                break;
            case 3:
                Volute(f,115,15,V.up,racine,P(54,193,64),P(94,191,58),
                       P(116,168,27),P(110,146,7),P(118,148,-4));
                Volute(f,116,7,V.up,racine,P(-17,201,27),P(-47,216,32),
                       P(-77,199,42),P(-78,176,46),P(-61,178,38));
                break;
            default:
                Volute(f,117,13,V.back,racine,P(-55,-58,-153),P(-57,-91,-144),
                       P(-28,-110,-123),P(-17,-127,-106),P(-31,-137,-103));
                Volute(f,118,9,V.back,racine,P(4,-63,-161),P(40,-79,-137),
                       P(48,-109,-126),P(29,-123,-111));
                break;
            }
            meches[i]=f.Finish("Boucle "+i,tete,mat,racine*.001f);
            meches[i].localRotation=Quaternion.identity;
        }
    }

    internal static int CuivreMeche(int ton,float miel)=>Fondre(ton,0xffa14d,miel);

    static void Pencher(Forme f,float taille,int id,params V[] guide){
        int ton=id%3==0?0xb64b20:id%3==1?0x99341d:0xc45623;
        f.PliCuivre(guide,V.forward,taille,id*2.3999632f,ton,Cheveux,4);
    }
    static void Volute(Forme f,int id,float taille,V normale,params V[] chemin){
        // Masse courte. Le haut se tasse hors de la raie. Les cinq mèches
        // animées conservent exactement leur origine de rotation.
        // Les courbes 400 et suivantes sont exportées à hauteur définitive depuis Blender.
        for(int k=1;id<400 && k<chemin.Length;k++){
            V p=chemin[k];
            float haut=SmoothStep(0,1,InverseLerp(91,224,p.y));
            float raie=SmoothStep(0,1,InverseLerp(56,145,p.z))*
                       SmoothStep(0,1,InverseLerp(34,-48,p.x));
            p.y-=haut*(26-24*raie);
            p.z-=haut*Max(0,p.z)*.061f;
            p.x+=haut*(4-11*raie);
            chemin[k]=p;
        }
        int ton=id%5==0?0xb64b20:id%5==1?0x99341d:id%5==2?0xc45623:
                id%5==3?0xaa3b1b:0xae431d;
        float phase=id*2.3999632f;
        // Les masses partagent une seule surface. Quelques mèches se séparent
        // au vent. Le liséré clair ne suit plus mécaniquement chaque bord.
        bool masse=id<60 || id>=74&&id<=94 || id>=120&&id<=142;
        bool frange=id>=108&&id<=116 || id>=160&&id<=162 || id>=170&&id<=175;
        if(masse)taille*=1.101f;
        if(id>=96&&id<=106)taille*=.77f;
        f.PliCuivre(chemin,normale,taille,phase,ton,Cheveux,0);
        if((frange||id%7==2)&&taille>7&&id<210)
            f.PliCuivre(chemin,normale,taille,phase,ton,Cheveux,1);
        if((id%5==0||frange)&&taille>4)
            f.PliCuivre(chemin,normale,taille,phase,ton,Cheveux,2);
        if((id%3==1&&id<60||frange||id==85)&&taille>5)
            f.PliCuivre(chemin,normale,taille,phase,ton,Cheveux,3);
    }
 }

 internal sealed partial class Forme {
    // Préserver les données de la bouche et des paupières déjà présentes dans UV1.
    internal void RepererRacines(int tour,int tranches){
        coupes??=new System.Collections.Generic.List<Vector2>(pts.Count);
        int premier=pts.Count-tour*(tranches+1);
        while(coupes.Count<premier)coupes.Add(Vector2.zero);
        for(int i=0;i<=tranches;i++)
            for(int j=0;j<tour;j++)
                coupes.Add(new Vector2(Sin(j*PI/4+i*.37f),i/(float)tranches));
    }

    // Les mèches forment de minces rubans bombés. Les normales suivent la torsion
    // et les deux lisières se rejoignent sous le ruban, y compris vu de dos.
    internal void PliCuivre(V[] guide,V normale,float taille,float phase,int ton,int mat,int pli){
        bool souple=pli==4;
        if(souple)pli=0;
        float groupe=pli>0||taille<3?4:taille<7?2:0;
        int subdivisions=guide.Length>=32?1:pli==0?(guide.Length>10?3:guide.Length>6?5:6):3;
        if(souple)subdivisions=8;
        int longueur=(guide.Length-1)*subdivisions;
        int tour=souple?14:pli==0?10:pli==1?6:4;
        int debut=pts.Count;
        coupes??=new System.Collections.Generic.List<Vector2>((longueur+1)*tour+2);
        while(coupes.Count<debut)coupes.Add(Vector2.zero);
        V vers=normale.normalized;
        V premier=V.zero,dernier=V.zero,direction=V.zero;
        float cote=Sin(phase*1.48f)>0?1:-1;
        float largeur=pli==0?1:pli==1?.079f:pli==2?.052f:.034f;
        float relief=souple?.57f:pli==0?.395f:pli==1?.067f:pli==2?.041f:.029f;
        for(int i=0;i<=longueur;i++){
            float t=i/(float)longueur;
            int l=Min(i/subdivisions,guide.Length-2);
            float u=(i-l*subdivisions)/(float)subdivisions;
            V a=guide[l],b=guide[l+1];
            V d0=l==0?b-a:.5f*(b-guide[l-1]);
            V d1=l==guide.Length-2?b-a:.5f*(guide[l+2]-a);
            V h=3*(b-a)-2*d0-d1,k=2*(a-b)+d0+d1;
            V p=a+u*(d0+u*(h+u*k));
            V tangente=d0+u*(2*h+3*u*k);
            V axe=tangente.normalized;
            if(axe.sqrMagnitude<.5f)axe=(b-a).normalized;
            V large=V.Cross(axe,vers);
            if(large.sqrMagnitude<.0001f)large=V.Cross(axe,Abs(axe.y)<.9f?V.up:V.forward);
            large.Normalize();
            vers=V.Cross(large,axe).normalized;
            float angle=souple?.25f*Sin(4*t+phase):.82f*Sin(5.47f*t+phase)+.68f*cote*t;
            V x=large*Cos(angle)+vers*Sin(angle);
            V y=vers*Cos(angle)-large*Sin(angle);
            float vague=Sin(PI*t);
            float corps=souple?.012f+.40f*(1-t)+.84f*Pow(vague<0?0:vague,.76f):.011f+.607f*(1-t)+.611f*vague;
            // Rétrécir le bord intérieur des virages serrés pour éviter un pli retourné.
            float rayon=tangente.sqrMagnitude/Max(.1f,V.Cross(axe,2*h+6*u*k).magnitude);
            float section=Max(.18f,Min(taille*corps,rayon*.64f+taille*.15f));
            float vent=Sin(phase+5*t);
            if(pli==1)p+=cote*x*(.63f*section+.21f*taille*t*t)+y*(.318f*section+.088f*vent*taille*t);
            if(pli==2)p+=-cote*x*(.79f*section+taille*t*(.67f+.89f*Sin(phase)))+y*taille*(.29f+.88f*vague+.18f*vent)*t;
            // Les filaments partent du même point que la mèche. La brise les écarte à mi-course.
            if(pli==3)p+=taille*t*(cote*x*(1.04f+.86f*vent)+y*(.53f+1.54f*vague+.39f*Sin(phase+7*t)));
            if(i==0){premier=axe;direction=p;}
            dernier=p;
            // Racines chaudes, rebond cuivré sur les crêtes et fines lisières caramel.
            float eclair=.5f+.5f*Sin(phase*.871f+5.2f*t);
            float intensite=.63f+.32f*SmoothStep(0,1,Min(1,t*3.9f))+.13f*eclair;
            for(int j=0;j<tour;j++){
                float v=2*PI*j/tour;
                float c=Cos(v),s=Sin(v);
                float fibre=Sin(v*3+.64f*t+phase);
                V position=p+section*(largeur*c*x+relief*(s+.084f*fibre)*y);
                V n=(relief*c*x+largeur*s*y).normalized;
                float bord=Max(0,c*c)*(.42f+.58f*eclair);
                float miel=pli==3?.39f:pli==2?.33f:pli==1?.16f:.038f;
                int couleur=Maelle.CuivreMeche(ton,miel+.043f*bord);
                int col=T(couleur,intensite+.063f*fibre);
                Add(position*.001f,n,col,mat,.83f+.16f*vague);
                coupes.Add(new Vector2(Cos(v+.142f*vent),t+groupe));
                if(i==0)continue;
                int index=debut+(i-1)*tour;
                int gauche=index+j,droite=index+(j+1)%tour;
                I(gauche,droite,droite+tour);
                I(gauche,droite+tour,gauche+tour);
            }
            if(i==longueur){
                int baseRacine=Add(direction*.001f,-premier,ton,mat,.6f);
                int pointe=Add(dernier*.001f,axe,ton,mat,.92f);
                coupes.Add(Vector2.up*groupe);coupes.Add(Vector2.up*(1+groupe));
                for(int j=0;j<tour;j++){
                    int gauche=debut+j,droite=debut+(j+1)%tour;
                    I(baseRacine,droite,gauche);
                    I(pointe,gauche+longueur*tour,droite+longueur*tour);
                }
            }
        }
    }
 }
}
