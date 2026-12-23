using UnityEngine;
using V=UnityEngine.Vector3;
namespace Port {
 // Les commandes du tableau de bord qui déplacent Maëlle.
 public sealed partial class PortTest {
    static readonly V treuil=new V(1.8f,1.3f,6f);
    static readonly V[] abords={new V(1.78f,0,4.75f),new V(.35f,0,4.75f),new V(3.1f,0,4.75f)};
    bool hisserArrivee;
    void AllerAuTreuil(bool hisser){
        if(etat.Mode!=Vue.Marche||vuePort>=4)Changer(Vue.Marche);
        if(AuTreuil){if(hisser)Hisse();return;}
        foreach(var but in abords){
            int n=Tracer(corps.position,but);
            if(n==0)continue;
            AnnulerMarche();
            restant=n;enCourse=AssezLoin(corps.position,n);
            if(!balise)balise=CreerBalise();
            balise.gameObject.SetActive(true);balise.position=but+.057f*V.up;tempsBalise=0;
            EclairerBalise(0,V.Distance(corps.position,but));
            hisserArrivee=hisser;
            return;
        }
    }
    // Un autre déplacement ou un changement de vue annule la demande.
    void SuivreDemande(){
        if(!hisserArrivee||restant>0)return;
        hisserArrivee=false;
        if(AuTreuil&&!lever)Hisse();
    }
    void TouchesDeBarre(){
        if(etat.Mode==Vue.Tenue)return;
        for(int i=0;i<8;i++)
            if(Input.GetKeyDown(KeyCode.Alpha1+i)||Input.GetKeyDown(KeyCode.Keypad1+i)){Action(Panneau.ActionDeCase(i));return;}
    }
    float virage;
    void RenseignerTableau(){
        hud.joueuse=corps.position;hud.direction=Mathf.SmoothDampAngle(hud.direction,corps.eulerAngles.y,ref virage,.12f);
        hud.repere=optique.WorldToScreenPoint(treuil);
    }
 }
}
