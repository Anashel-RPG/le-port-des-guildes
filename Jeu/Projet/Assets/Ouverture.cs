using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace Port {
 public sealed partial class PortTest {
    enum Phase { Jeu, Titre, Approche }
    Phase phase;
    internal const int VueRade=-1;
    const float dureeApproche=7.6f;
    Enseigne enseigne;
    float attente,approche;
    V departOeil,departCible;
    void Titre(){
        yeux=false;cap=rotationY=0;camDistance=3.55f;
        Changer(Vue.Marche);
        if(!enseigne)enseigne=optique.gameObject.AddComponent<Enseigne>();
        if(!enseigne.Disponible){enseigne.enabled=false;return;}
        rade.patine.Temoin(false);
        attente=approche=0;
        phase=Phase.Titre;
        PlacerCamera();
    }
    float CentreTitre=>Enseigne.Centre((float)Screen.width/Screen.height)*Screen.height;
    // The arrows or a click choose the language. A click there does not start the game.
    bool ToucherLangues(bool clic){
        if(phase!=Phase.Titre)return false;
        int n=Langue.Codes.Length,sens=(Input.GetKeyDown(KeyCode.RightArrow)?1:0)-(Input.GetKeyDown(KeyCode.LeftArrow)?1:0);
        int choisie=Panneau.LangueSous(Input.mousePosition,CentreTitre);
        if(sens!=0)Traduire((Langue.Choix+sens+n)%n);
        else if(clic&&choisie>=0)Traduire(choisie);
        return clic&&choisie>=0;
    }
    void Traduire(int langue){Langue.Choix=langue;enseigne.Traduire();}
    void LancerApproche(){
        phase=Phase.Approche;
        approche=0;
        if(!muet)ambiance?.Prelude();
    }
    void Arriver(){
        phase=Phase.Jeu;
        enseigne.enabled=false;
        PlacerCamera();
    }
    void Ouverture(float dt,bool entrer,bool passer){
        if(passer||entrer&&phase==Phase.Approche)Arriver();
        else if(phase==Phase.Titre){
            if(entrer)LancerApproche();
            else attente+=dt;
        }else{
            approche=Min(dureeApproche,approche+dt);
            if(approche>=dureeApproche)Arriver();
        }
        Avance(V.zero,false,dt);
    }
    // Le plan d'attente respire au-dessus de l'eau. Le clic fixe sa position
    // exacte comme origine de la courbe, quelle que soit la durée d'attente.
    void CadrerOuverture(V oeilJeu,V centreJeu){
        var plan=detailsPort[8];
        if(phase==Phase.Titre){
            float souffle=Sin(attente*.26f);
            departOeil=plan.oeil+new V(1.15f+.62f*souffle,.67f+.174f*Sin(attente*.38f),-2.24f+.53f*Cos(attente*.26f));
            departCible=plan.cible+new V(-2.41f+.17f*souffle,.25f,0);
        }
        float u=SmoothStep(0,1,approche/dureeApproche);
        float s=1-u;
        V large=departOeil+new V(-.47f,-1.87f,4.96f);
        V allee=oeilJeu+new V(2.27f,1.42f,-2.58f);
        V point=s*s*s*departOeil+3*u*s*s*large+3*s*u*u*allee+u*u*u*oeilJeu;
        V vise=V.Lerp(departCible,centreJeu,SmoothStep(0,1,InverseLerp(.025f,.94f,u)));
        optique.transform.position=point;
        optique.transform.LookAt(vise);
        optique.fieldOfView=49-3.5f*Sin(u*PI);
        var m=Input.mousePosition;
        enseigne.Montrer(attente+approche,1-SmoothStep(0,1,approche/.92f),optique.aspect,
                          new Vector2(m.x/Max(1,Screen.width),m.y/Max(1,Screen.height)));
    }
    // F6 montre aussi Maëlle sur son neuvième plan. Le même clic fonctionne là.
    bool VueAvecMaelle=>vuePort==VueRade||vuePort==5+8;
    void BasculerRade(){
        bool entrer=!VueAvecMaelle;
        yeux=false;cap=rotationY=0;camDistance=3.55f;
        Changer(Vue.Marche);
        if(entrer){vuePort=VueRade;PlacerCamera();}
    }
    void CadrerRade(){
        var plan=detailsPort[8];
        optique.fieldOfView=plan.champ;
        var t=optique.transform;
        t.position=plan.oeil;
        t.LookAt(plan.cible);
        // Garder Maëlle dans le cadre même dans le coin sud-ouest du quai.
        V sol=corps.position;
        V local=t.InverseTransformPoint(sol);
        float demi=Tan(.5f*plan.champ*Deg2Rad)*local.z;
        float bord=.632f*demi*optique.aspect;
        float gauche=local.x-Clamp(local.x,-bord,bord);
        float bas=Min(0,local.y+.507f*demi);
        t.position+=t.right*gauche+t.up*bas;
    }
    bool ClicSurMaelle(Vector3 position){
        V pied=optique.WorldToScreenPoint(corps.position);
        V tete=optique.WorldToScreenPoint(corps.position+V.up*2.08f);
        float rayon=Max(16,(tete.y-pied.y)*.36f);
        return pied.z>0&&position.y>=pied.y-6&&position.y<=tete.y+6&&Abs(position.x-pied.x)<rayon;
    }
 }
}
