using UnityEngine;
using static UnityEngine.Mathf;
namespace Port {
    // Le tableau de bord du briefing. Chaque jauge et chaque case suit un état du jeu.
    internal sealed partial class Panneau {
        internal Vector3 joueuse,repere;
        internal float direction;
        float debutAide=-1;
        // Les pièces viennent de l'image du briefing. Elles gardent leur place et leur taille.
        const float U=1360f/1672;
        readonly Texture2D barre=Resources.Load<Texture2D>("HudBarre"),carte=Resources.Load<Texture2D>("HudCarte"),
            gauche=Resources.Load<Texture2D>("HudGauche"),quete=Resources.Load<Texture2D>("HudQuete"),queteFinie=Resources.Load<Texture2D>("HudQueteFinie"),
            fleche=Resources.Load<Texture2D>("HudFleche"),marteau=Resources.Load<Texture2D>("HudMarteau");
        // Bords des huit cases dans la gravure, large de 1664 pixels.
        static readonly int[] cases={66,262,274,452,466,643,656,833,846,1024,1036,1214,1226,1404,1416,1594};
        static readonly int[] actions={2,3,70,16,71,8,14,9};
        const float EchelleBarre=U*.5f;
        internal static int ActionDeCase(int i)=>actions[i];
        Rect CadreBarre=>B(W*.5f-411*U,H-116*U,832*U,116*U);
        Rect Droite(float x,float y,float w,float h)=>B(W-(1672-x)*U,y*U,w*U,h*U);
        Rect Case(int i){
            var b=CadreBarre;
            return B(b.x+cases[2*i]*EchelleBarre,b.y+26*EchelleBarre,(cases[2*i+1]-cases[2*i])*EchelleBarre,192*EchelleBarre);
        }
        static void Image(Rect r,Texture2D t,float opacite=1)=>GUI.DrawTexture(r,t,ScaleMode.StretchToFill,true,0,new Color(1,1,1,opacite),0,0);
        void Identite(string lieu){
            Image(B(0,0,420*U,310*U),gauche);
            if(lieu==null)return;
            var r=B(W*.5f-135,20,270,42);
            Cadre(r);Label(r,lieu,21,ivoire,true,true);
        }
        // La rue peinte tourne entre les maisons. La flèche en suit le milieu.
        static readonly Vector3[] rue={new Vector3(1569,139,-5.53f),new Vector3(1565,125,-4.23f),new Vector3(1537,94,0),new Vector3(1541,60,5.53f)};
        void PetiteCarte(){
            Image(Droite(1436,0,236,234),carte);
            int i=joueuse.z<rue[1].z?0:joueuse.z<rue[2].z?1:2;
            var p=Vector3.Lerp(rue[i],rue[i+1],InverseLerp(rue[i].z,rue[i+1].z,joueuse.z));
            var avant=GUI.matrix;
            GUI.matrix=avant*Matrix4x4.TRS(new Vector3(W-(1672-p.x-joueuse.x*1.6f)*U,p.y*U,0),Quaternion.Euler(0,0,direction),Vector3.one);
            Image(B(-25*U,-25*U,50*U,50*U),fleche);
            GUI.matrix=avant;
        }
        // Deux des trois voiles sont déjà hautes. Le treuil lève la dernière.
        void Quete(bool lever,float voile)=>Image(Droite(1410,228,262,82),lever&&voile>=.99f?queteFinie:quete);
        // Le marteau flotte au-dessus du treuil jusqu'à ce que la voile soit levée.
        void Reperer(bool lever){
            if(lever||repere.z<=0)return;
            float x=repere.x/sc,y=(Screen.height-repere.y)/sc+3*Sin(Time.unscaledTime*2.6f);
            if(x<140||x>W-270||y<130||y>H-200)return;
            Image(B(x-35.5f*U,y-80*U,70*U,88*U),marteau);
        }
        string NomCase(int i,Vue mode,int vuePort,bool lever,bool muet)=>
            i==0?(mode==Vue.Construction?"Quitter la construction":"Construction"):i==1?"Garde-robe":i==2?"Aller au treuil":
            i==3?"Visiter les détails du port":i==4?(lever?"Affaler la voile":"Hisser la voile"):i==5?(muet?"Remettre le son":"Couper le son"):
            i==6?"Voir le marché":vuePort==PortTest.VueRade?"Revenir à Maëlle":"Voir la rade";
        int Tableau(Vue mode,bool yeux,int vuePort,bool proche,bool lever,float voile,bool muet){
            int action=0,survol=-1;
            Reperer(lever||proche||mode!=Vue.Marche);
            Quete(lever,voile);
            Image(CadreBarre,barre);
            for(int i=0;i<8;i++){
                var r=Case(i);
                bool actif=i==0&&mode==Vue.Construction||i==4&&lever||i==5&&muet||i==7&&vuePort==PortTest.VueRade;
                if(actif){
                    GUI.DrawTexture(Int(r,5),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(.2f,.7f,1,.2f),0,4);
                    GUI.DrawTexture(Int(r,3),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(.75f,.94f,1,.95f),3,5);
                }
                if(r.Contains(Event.current.mousePosition)){
                    survol=i;
                    GUI.DrawTexture(Int(r,4),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(1,.87f,.5f,.2f),0,4);
                }
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))action=actions[i];
            }
            if(debutAide<0)debutAide=Time.unscaledTime;
            string aide=survol>=0?(survol+1)+"   "+NomCase(survol,mode,vuePort,lever,muet):
                mode==Vue.Construction?"Clic gauche   Poser       Clic droit   Retirer       Échap   Revenir au quai":
                Time.unscaledTime-debutAide<14&&!proche?"Clic   Marcher     Clic droit   Tourner     V   Vue subjective     P   Pluie     L   Couchant     F2   Vues du port     F1   Interface":null;
            if(aide!=null){
                float l=survol>=0?270:910;
                var info=B(W*.5f-l*.5f,H-140,l,30);
                Peindre(info,new Color(.028f,.047f,.092f,.85f),9);
                Label(info,aide,16,ivoire,false,true);
            }else if(mode==Vue.Marche&&proche&&!lever&&
                Bouton(B(W*.5f-108,H-151,216,43),"E","Hisser la voile",true))action=7;
            // La flèche tourne la matrice. Elle passe après les boutons.
            PetiteCarte();
            return action;
        }
        public bool BloqueMarche(Vector3 souris,bool proche,bool stats){
            float f=Min(Screen.width/1360f,Screen.height/765f),w=Screen.width/f,h=Screen.height/f;
            float x=souris.x/f,y=(Screen.height-souris.y)/f;
            bool bas=y>=h-105*U&&Abs(x-w*.5f-5*U)<400*U;
            bool message=proche&&y>=h-152&&y<h-90&&Abs(x-w*.5f)<112;
            bool identite=y<=116*U&&x<=400*U||y<=307*U&&x<=217*U;
            return bas||message||identite||stats&&x<=140&&y<=300||x>=w-(1672-1414)*U&&y<=307*U;
        }
    }
}
