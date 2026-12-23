using UnityEngine;
using static UnityEngine.Mathf;
namespace Port {
    // Une seule couche de commandes pour la souris et le clavier.
    internal sealed class Panneau {
        static readonly Color encre=new Color(.037f,.082f,.13f,.93f),medal=Forme.C(0xe7b769),clair=Forme.C(0xffe4a4),ivoire=Forme.C(0xfff4da),brun=Forme.C(0x583921),fade=Forme.C(0xb6c9d2),sel=Forme.C(0x137a7c);
        readonly Texture2D photo,sceaux;
        GUIStyle texte,titre;
        float sc,W,H;
        Font face;
        public Panneau(){
            sceaux=Resources.Load<Texture2D>("Sceaux");
            photo=Resources.Load<Texture2D>("MaellePortrait");
            face=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Palatino","Times New Roman","Arial"},32);
        }
        static Rect B(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        static Rect Int(Rect r,float a)=>new Rect(r.x+a,r.y+a,r.width-a*2,r.height-a*2);
        static void Peindre(Rect r,Color c,float rayon=4,Texture2D tex=null){
            GUI.DrawTexture(r,tex?tex:Texture2D.whiteTexture,tex?ScaleMode.ScaleAndCrop:ScaleMode.StretchToFill,true,0,c,0,rayon);
        }
        static void Cadre(Rect r,float rr=10,bool choisi=false){
            Peindre(new Rect(r.x-1,r.y+3,r.width+2,r.height+1),new Color(.025f,.038f,.089f,.35f),rr+1);
            Peindre(r,brun,rr);Peindre(Int(r,1),choisi?clair:medal,rr-1);
            Peindre(Int(r,3),choisi?sel:encre,rr-3);
        }
        void Label(Rect r,string str,int taille,Color color,bool grand=false,bool centre=false){
            var st=grand?titre:texte;
            st.fontSize=taille;st.alignment=centre?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            st.normal.textColor=color;GUI.Label(r,str,st);
        }
        bool Bouton(Rect r,string k,string nom,bool etat=false){
            bool focus=r.Contains(Event.current.mousePosition);
            Cadre(r,9,etat);
            if(focus)Peindre(Int(r,3),new Color(1,.85f,.48f,.18f),7);
            var touche=B(r.x+9,r.y+8,26,r.height-16);
            Peindre(touche,etat?clair:medal,4);
            Label(touche,k,15,encre,false,true);
            Label(B(r.x+43,r.y,r.width-47,r.height),nom,16,ivoire);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        static readonly int[] metaux={0x67768d,0xdddcca,0x3b304a,0xc47247};
        static readonly int[] tissus={0xba2840,0x2a9fa1,0xec9b30};
        // Les motifs sont calculés en coordonnées locales et mis en mémoire une fois.
        // Ils restent dans leur case quelle que soit la matrice de l'interface.
        readonly Texture2D[,] cachePoincons=new Texture2D[4,4];
        static Texture2D Tailler(int ligne,int option){
            const int n=96;
            var pixels=new Color32[n*n];
            Color orFin=clair;
            void PeindreForme(System.Func<float,float,float> marge,Color couleur){
                for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                    float px=(x+.5f)/3-n/6f,py=n/6f-(y+.5f)/3;
                    float a=Clamp01(.5f+3*marge(px,py));
                    if(a<=0)continue;
                    int p=x+n*y;
                    Color c=Color.Lerp(pixels[p],couleur,a);
                    c.a=Max(pixels[p].a/255f,a);pixels[p]=c;
                }
            }
            void Trait(float x,float y,float u,float v,Color ton,float ep=1.9f){
                Vector2 a=new Vector2(x,y),r=new Vector2(u-x,v-y);
                float inv=1/Max(.0001f,r.sqrMagnitude);
                PeindreForme((p,q)=>{
                    Vector2 d=new Vector2(p,q)-a;
                    return ep*.5f-(d-r*Clamp01(Vector2.Dot(d,r)*inv)).magnitude;
                },ton);
            }
            void Rond(float x,float y,float r,Color ton)=>
                PeindreForme((p,q)=>r-Sqrt((p-x)*(p-x)+(q-y)*(q-y)),ton);
            if(ligne==0){
                Trait(-9,9,1,-9,new Color(.97f,.95f,.84f),3.9f);
                Trait(-2,9,8,-9,new Color(1,1,1),1.4f);
            }else if(ligne==1){
                Color gemme=Forme.C(Parure.Gemmes[option]);
                PeindreForme((x,y)=>14-Abs(x)-Abs(y),orFin);
                PeindreForme((x,y)=>12-Abs(x)-Abs(y),gemme*.72f);
                PeindreForme((x,y)=>Min(12-Abs(x)-Abs(y),-x*.37f-y),gemme);
                PeindreForme((x,y)=>6-Abs(x)-Abs(y),Color.Lerp(gemme,Color.white,.25f));
                Rond(-3,-4,2.1f,ivoire);
            }else if(option==3){
                Rond(0,0,9,fade);Rond(0,0,7,encre);
                Trait(-7,7,7,-7,fade);
            }else if(ligne==3&&option==0){
                Rond(0,0,12,orFin);Rond(0,0,10,encre);
                for(int h=-1;h<=1;h+=2)for(int v=-1;v<=1;v+=2){
                    Trait(0,v*10,h*3,v*3,orFin);
                    Trait(h*3,v*3,h*9,0,orFin);
                }
            }else if(option==1){
                Rond(-5,-6,6,orFin);Rond(-5,-6,3.7f,encre);
                Trait(-2,-3,10,9,orFin,3);Trait(6,5,3,8,orFin,3);Trait(9,8,5,12,orFin,3);
            }else{
                Rond(0,-8,4,orFin);Rond(0,-8,2,encre);
                Trait(-6,-2,6,-2,orFin);Trait(0,-4,0,10,orFin);
                for(int x=-1;x<=1;x+=2){Trait(0,10,10*x,3,orFin);Trait(10*x,3,6*x,3,orFin);}
            }
            var texture=new Texture2D(n,n,TextureFormat.RGBA32,true){name="Poinçon",wrapMode=TextureWrapMode.Clamp};
            texture.SetPixels32(pixels);texture.Apply(true,true);return texture;
        }
        void Poincon(Rect cadre,int ligne,int option,bool actif){
            if(ligne==0||ligne==4){
                var r=Int(cadre,6);
                Peindre(r,Forme.C(ligne==0?metaux[option]:tissus[option]),4);
                if(ligne==4){
                    Peindre(B(r.x+2,r.yMax-5,r.width-4,1.5f),medal,0);
                    Peindre(B(r.x+3,r.y+1,r.width-6,5),new Color(1,1,1,.12f),2);
                    return;
                }
            }
            if(ligne==2&&option<3){
                var ancien=GUI.color;
                GUI.color=actif?ivoire:clair;
                GUI.DrawTextureWithTexCoords(B(cadre.center.x-15, cadre.center.y-17,30,34),sceaux,
                    B(option/3f,.125f,1/3f,.75f),true);
                GUI.color=ancien;
                return;
            }
            if(!cachePoincons[ligne,option])cachePoincons[ligne,option]=Tailler(ligne,option);
            var c=cadre.center;
            Color couleur=ligne==0?new Color(1,1,1,.44f):actif?Color.white:new Color(1,.95f,.9f,.94f);
            GUI.DrawTexture(B(c.x-16,c.y-16,32,32),cachePoincons[ligne,option],ScaleMode.StretchToFill,true,0,couleur,0,0);
        }
        int Chevelure(bool garde,int coupe,int nuance){
            int action=0;
            float x=W-346,y=(H-592)*.5f;
            Cadre(B(x,y,318,503),15);
            Label(B(x+19,y+12,196,35),"Coiffure",25,ivoire,true);
            Rect effacer=B(x+220,y+16,82,28);
            Peindre(effacer,new Color(.2f,.28f,.34f,.71f),5);
            Label(effacer,"D’origine",14,clair,false,true);
            if(GUI.Button(effacer,GUIContent.none,GUIStyle.none))action=54;
            for(int i=0;i<Maelle.Coupes.Length;i++)
                if(Bouton(B(x+17,y+62+i*49,284,42),(i+1).ToString(),Maelle.Coupes[i],coupe==i))action=55+i;
            Peindre(B(x+17,y+220,284,1),new Color(.84f,.67f,.44f,.31f),0);
            Label(B(x+18,y+230,104,26),"Couleur",18,clair,true);
            int sur=nuance;
            for(int i=0;i<Maelle.Nuances.Length;i++){
                bool choisi=i==nuance;
                var r=B(x+17+58*i,y+265,51,47);
                bool actif=r.Contains(Event.current.mousePosition);
                if(actif)sur=i;
                Peindre(r,choisi?clair:actif?medal:Forme.C(0x50606d),9);
                Peindre(Int(r,choisi?3:1),Forme.C(0x202c37),8);
                var couleur=(Color)Forme.C(Maelle.Reflets[i]);
                Peindre(B(r.x+9,r.y+7,33,33),couleur*.7f,17);
                Peindre(B(r.x+10,r.y+7,30,29),couleur,15);
                Peindre(B(r.x+15,r.y+11,17,8),Color.Lerp(couleur,Color.white,.35f),6);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))action=60+i;
            }
            Label(B(x+139,y+230,181,26),Maelle.Nuances[sur],17,ivoire,false,true);
            Label(B(x+12,y+318,294,28),"Flèches pour changer la couleur",14,fade,false,true);
            Peindre(B(x+17,y+356,284,1),new Color(.84f,.67f,.44f,.31f),0);
            if(Bouton(B(x+17,y+370,138,38),"R","Visage"))action=51;
            if(Bouton(B(x+163,y+370,138,38),"N","Nuque"))action=52;
            if(Bouton(B(x+17,y+415,284,33),"F","En pied"))action=53;
            if(Bouton(B(x+17,y+455,284,33),"T",garde?"Tenue de route":"Revêtir l’armure"))action=17;
            return action;
        }
        int Joaillier(Parure parure,bool portrait){
            float x=W-346,y=(H-687)*.5f;
            int action=0;
            Cadre(B(x,y,318,598),15);
            Label(B(x+20,y+12,220,34),"The Vanguard",24,ivoire,true);
            Rect effacer=B(x+220,y+16,82,28);
            Peindre(effacer,new Color(.2f,.28f,.34f,.71f),5);
            Label(effacer,"D’origine",14,clair,false,true);
            if(GUI.Button(effacer,GUIContent.none,GUIStyle.none))action=20;
            if(Bouton(B(x+17,y+56,284,39),"T","Tenue de route"))action=17;
            for(int i=0;i<5;i++){
                float t=y+108+i*85;
                Peindre(B(x+17,t,284,1),new Color(.84f,.67f,.44f,.32f),0);
                Label(B(x+18,t+5,132,26),(i+1)+"   "+Parure.Rubriques[i],16,clair,true);
                var nom=B(x+150,t+5,150,26);
                var st=texte;st.fontSize=16;st.alignment=TextAnchor.MiddleRight;
                int montre=parure[i];
                int n=Parure.Noms[i].Length;
                for(int j=0;j<n;j++){
                    bool actif=j==parure[i];
                    var r=B(x+17+291f*j/n,t+35,291f/n-7,38);
                    bool survol=r.Contains(Event.current.mousePosition);
                    if(survol)montre=j;
                    Peindre(r,actif?clair:survol?medal:Forme.C(0x495559),7);
                    Peindre(Int(r,actif?2:1),actif?sel:Forme.C(0x20313c),6);
                    Poincon(r,i,j,actif);
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none))action=30+i*4+j;
                }
                st.normal.textColor=montre==parure[i]?ivoire:clair;
                GUI.Label(nom,Parure.Noms[i][montre],st);
            }
            if(Bouton(B(x+17,y+541,138,40),"F","En pied"))action=21;
            if(Bouton(B(x+163,y+541,138,40),"R",portrait?"En pied":"Visage",portrait))action=13;
            return action;
        }
        public bool BloqueMarche(Vector3 mouse,bool proche,bool stats){
            float facteur=Min(Screen.width/1360f,Screen.height/765f);
            float w=Screen.width/facteur,h=Screen.height/facteur;
            float x=mouse.x/facteur,y=(Screen.height-mouse.y)/facteur;
            bool bas=y>=h-68&&Abs(x-w*.5f)<455;
            bool message=proche?y>=h-137&&y<h-84&&Abs(x-w*.5f)<114:
                                 y>=h-104&&y<h-67&&Abs(x-w*.5f)<347;
            return bas||message||x<=255&&y<=(stats?143:102)||x>=w-320&&y<=102;
        }
        public bool Bloque(Vector3 mouse)=>mouse.y<sc*82||mouse.y>Screen.height-sc*110;
        public int Dessiner(Vue mode,bool garde,Parure parure,bool salon,int coupe,int nuance,int teinte,bool portrait,bool yeux,int vuePort,int couches,bool proche,bool lever,float voile,float signal,float z,bool pluie,bool soir,bool muet,int fps){
            if(texte==null){
                texte=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Normal,padding=new RectOffset(0,0,0,0)};
                titre=new GUIStyle(texte){font=face,fontStyle=FontStyle.Bold};
            }
            int action=0;
            float largeur=Screen.width,hauteur=Screen.height;
            sc=Min(largeur/1360f,hauteur/765f);W=largeur/sc;H=hauteur/sc;
            Matrix4x4 old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(sc,sc,1));
            Cadre(B(44,25,203,62),12);
            var med=B(19,17,78,78);Cadre(med,39);Peindre(Int(med,5),Color.white,34,photo);
            Label(B(108,29,145,27),"Maëlle",22,ivoire,true);
            string metier=mode==Vue.Marche?(yeux?"Vue subjective":"Le port des guildes"):mode==Vue.Tenue?"Garde-robe":"Construction";
            if(vuePort!=0)metier=vuePort==4?"Les primeurs":vuePort==1?"Vue du dessus":vuePort==2?"Les devantures":"Trois-quarts";
            if(vuePort==PortTest.VueRade)metier="La rade";
            if(vuePort>=5)metier=PortTest.detailsPort[vuePort-5].nom;
            Label(B(108,56,145,21),metier,14,clair);
            if(fps>=0){Cadre(B(24,103,112,32));Label(B(25,103,110,32),fps+" images/s",14,ivoire,false,true);}
            if(vuePort>=5){
                int n=vuePort-4,total=PortTest.detailsPort.Length;
                if(Bouton(B(W-259,22,234,48),"F6",n==total?"Fin de visite":$"Vue suivante   {n} / {total}",true))action=16;
                var notice=B(W*.5f-252,H-83,504,40);
                Peindre(notice,new Color(.028f,.047f,.092f,.87f),9);
                Label(notice,"Molette   Zoomer       P   Pluie       L   Couchant       F1   Interface",16,ivoire,false,true);
                if(Bouton(B(W-199,H-83,175,40),"R","Revenir au quai"))action=1;
                GUI.matrix=old;return action;
            }
            if(vuePort==4){
                string type=couches==0?"Couleurs du modèle":couches==1?"Matières Sunburst":"Matières et projections";
                if(Bouton(B(W-277,22,252,49),"F5",type,true))action=15;
                var notice=B(W*.5f-282,H-84,564,40);
                Peindre(notice,new Color(.028f,.047f,.092f,.87f),9);
                Label(notice,"Clic droit   Pivoter       Molette   Zoomer       P   Pluie       L   Couchant",16,ivoire,false,true);
                if(Bouton(B(W-211,H-84,187,40),"F4","Revenir au quai"))action=14;
                GUI.matrix=old;return action;
            }
            if(mode==Vue.Tenue&&salon)action=Chevelure(garde,coupe,nuance);
            else if(mode==Vue.Tenue&&garde)action=Joaillier(parure,portrait);
            else if(mode==Vue.Tenue){
                float x=W-286,y=H*.255f;
                Cadre(B(x,y,258,324));
                Label(B(x+18,y+15,226,33),garde?"The Vanguard":"The Messenger",23,ivoire,true);
                if(Bouton(B(x+14,y+56,230,43),"T",garde?"Tenue de route":"Revêtir l’armure",false))action=17;
                y+=56;
                Label(B(x+19,y+52,218,24),garde?"Cape et col":"Col et tabard",16,clair);
                for(int i=0;i<3;i++){
                    var r=B(x+14,y+88+i*47,230,40);
                    Peindre(r,i==teinte?sel:new Color(.2f,.28f,.34f,.7f),6);
                    Peindre(B(x+25,r.y+8,24,24),medal,12);
                    Peindre(B(x+27,r.y+10,20,20),Forme.C(i==0?0xcd1f3b:i==1?0x149993:0xffb131),10);
                    Label(B(x+60,r.y,172,40),i==0?"Rouge garance":i==1?"Bleu paon":"Safran",17,ivoire);
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none))action=10+i;
                }
                Label(B(x+20,y+229,226,28),"Flèches pour choisir la teinte",14,fade);
                if(Bouton(B(x,y+278,258,43),"R",portrait?"Voir la silhouette":"Voir le visage",portrait))action=13;
            } else {
                float x=W-314;
                Cadre(B(x,23,290,73),11);
                Label(B(x+17,31,259,27),mode==Vue.Construction?"Aménager le quai":lever?(voile>=.99f?"Grand-voile hissée":"La voile se lève"):"La voile de la guilde",19,ivoire,true);
                string phrase=mode==Vue.Construction?"Clic gauche pour poser la caisse":proche?"E   "+(lever?"Affaler":"Hisser")+" la voile":"Rejoindre le treuil du navire";
                Label(B(x+17,58,260,23),phrase,15,clair);
                Peindre(B(x+17,83,255,4),brun,2);
                Peindre(B(x+17,83,255*(lever||mode==Vue.Construction?1:Clamp01((z+5)/9.2f)),4),lever?sel:medal,2);
            }
            float bottom=H-63;
            if(mode==Vue.Marche&&proche){
                if(Bouton(B(W*.5f-108,bottom-69,216,43),"E",lever?"Affaler la voile":"Hisser la voile",true))action=7;
            }else{
                string aide=mode==Vue.Marche?"Clic au sol   Marcher ou courir     Maj + clic   Courir     Clic droit   Tourner     F2   Port     F6   Détails":
                    mode==Vue.Construction?"Clic droit   Retirer la caisse              Échap   Revenir au quai":"Clic droit   Pivoter       Molette   Zoomer       Échap   Retour";
                var info=B(W*.5f-391,bottom-37,782,29);
                Peindre(info,new Color(.028f,.047f,.092f,.77f),9);
                Label(info,aide,15,ivoire,false,true);
            }
            if(mode==Vue.Tenue&&Bouton(B(22,fps>=0?147:109,222,43),"H",salon?"Retour à la tenue":"Coiffure et couleur",salon))action=50;
            float left=W*.5f-385;
            if(mode==Vue.Marche){
                left-=62;
                bool large=vuePort==PortTest.VueRade;
                if(Bouton(B(left-2,bottom,118,43),"C",large?"Maëlle":"La rade",large))action=9;
                left+=124;
            }
            if(Bouton(B(left,bottom,156,43),"V",yeux&&mode==Vue.Marche?"Vue arrière":"Vue subjective",yeux&&mode==Vue.Marche))action=4;
            if(Bouton(B(left+162,bottom,141,43),"B","Construction",mode==Vue.Construction))action=2;
            if(Bouton(B(left+309,bottom,136,43),"G","Garde-robe",mode==Vue.Tenue))action=3;
            if(Bouton(B(left+451,bottom,95,43),"P","Pluie",pluie))action=5;
            if(Bouton(B(left+552,bottom,119,43),"L","Couchant",soir))action=6;
            if(Bouton(B(left+677,bottom,93,43),"M",muet?"Muet":"Son"))action=8;
            if(mode!=Vue.Marche&&GUI.Button(B(18,17,230,76),GUIContent.none,GUIStyle.none))action=1;
            GUI.matrix=old;return action;
        }
    }
}
