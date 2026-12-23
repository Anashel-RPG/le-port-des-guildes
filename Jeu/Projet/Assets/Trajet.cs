using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 public sealed partial class PortTest {
    const float LimiteX=3.74f,LimiteZ=5.53f;
    // Le quai est un rectangle avec au plus une caisse mobile. Les quatre
    // coins dégagés de la caisse suffisent pour trouver le plus court détour.
    readonly V[] sommetsQuai=new V[6], trajet=new V[5];
    readonly float[] cout=new float[6];
    readonly int[] origine=new int[6];
    readonly bool[] traite=new bool[6];
    int restant;
    float SeuilCourse=3f;
    bool enCourse;
    float tempsBalise;
    Material lumiereBalise;
    static readonly int SignalBalise=Shader.PropertyToID("_Signal");
    Transform balise;
    V dernierClic;
    float tempsClic=-9;
    static bool SurPaves(V p)=>Abs(p.x)<=LimiteX&&Abs(p.z)<=LimiteZ;
    bool SegmentLibre(V depart,V fin){
        if(!caisse.gameObject.activeSelf)return true;
        V a=depart-caisse.position,b=fin-depart;
        float min=0,max=1;
        bool Coupe(float x,float v){
            const float r=ReglesQuai.Degagement;
            if(Abs(v)<.000001f)return Abs(x)<=r;
            float m=(-r-x)/v,n=(r-x)/v;
            min=Max(min,Min(m,n));max=Min(max,Max(m,n));
            return min<=max;
        }
        return !(Coupe(a.x,b.x)&&Coupe(a.z,b.z));
    }
    int Tracer(V debut,V but){
        if(!SurPaves(but)||!Libre(but))return 0;
        if(SegmentLibre(debut,but)){trajet[0]=but;return 1;}
        sommetsQuai[0]=debut;sommetsQuai[1]=but;
        for(int i=0;i<4;i++){
            float ecart=ReglesQuai.Degagement+.052f;
            sommetsQuai[i+2]=P(caisse.position.x+((i&1)==0?-ecart:ecart),0,
                                caisse.position.z+((i&2)==0?-ecart:ecart));
        }
        for(int i=0;i<6;i++){
            traite[i]=!SurPaves(sommetsQuai[i]);
            cout[i]=i==0?0:float.PositiveInfinity;
            origine[i]=-1;
        }
        for(int etape=0;etape<6;etape++){
            int u=-1;
            for(int i=0;i<6;i++)if(!traite[i]&&(u<0||cout[i]<cout[u]))u=i;
            if(u<0||float.IsInfinity(cout[u]))return 0;
            if(u==1)break;
            traite[u]=true;
            for(int j=1;j<6;j++){
                if(traite[j]||!SegmentLibre(sommetsQuai[u],sommetsQuai[j]))continue;
                float d=cout[u]+V.Distance(sommetsQuai[u],sommetsQuai[j]);
                if(d<cout[j]){cout[j]=d;origine[j]=u;}
            }
        }
        if(origine[1]<0)return 0;
        int n=0;
        for(int i=1;i>0;i=origine[i])trajet[n++]=sommetsQuai[i];
        return n;
    }
    void AnnulerMarche(){
        if(restant>0)mouvement=V.zero;
        restant=0;enCourse=false;tempsClic=-9;hisserArrivee=false;
        if(balise)balise.gameObject.SetActive(false);
    }
    Transform CreerBalise(){
        var f=new Forme();
        // Deux plans partagent un seul matériau. L'anneau reste sur la dalle,
        // le losange se tourne vers la caméra même en vue du dessus.
        const float d=.49f;
        f.Face(P(-d,0,-d),P(-d,0,d),P(d,0,d),P(d,0,-d),0xffffff,0);
        f.Face(P(-.31f,-.21f,0),P(-.31f,.33f,0),P(.31f,.33f,0),P(.31f,-.21f,0),0xffffff,1);
        lumiereBalise=new Material(Resources.Load<Shader>("Repere")){hideFlags=HideFlags.HideAndDontSave};
        var repere=f.Finish("Rose des vents",null,lumiereBalise,V.zero,false);
        repere.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(V.up*.24f,V.one*1.38f);
        return repere;
    }
    void OnDestroy(){
        if(balise){
            Destroy(balise.GetComponent<MeshFilter>().sharedMesh);
            Destroy(balise.gameObject);
        }
        if(lumiereBalise)Destroy(lumiereBalise);
    }
    void EclairerBalise(float dt,float distance){
        tempsBalise+=dt;
        float taille=optique.orthographic?1.71f:
            Clamp(V.Distance(optique.transform.position,balise.position)*.205f,1,2.13f);
        balise.localScale=V.one*taille;
        float y=.204f+.022f*Sin(5.1f*tempsBalise)-.044f*Exp(-10*tempsBalise);
        float opacite=SmoothStep(0,1,InverseLerp(.032f,.54f,distance));
        lumiereBalise.SetVector(SignalBalise,new Vector4(tempsBalise,opacite,y,0));
    }
    bool AssezLoin(V debut,int n){
        // La caisse compte dans le trajet. La décision se prend une fois par clic.
        float chemin=0;
        for(int k=n-1;k>=0;k--){
            chemin+=V.Distance(debut,trajet[k]);
            debut=trajet[k];
        }
        return chemin>=SeuilCourse;
    }
    bool Pointer(V souris,bool rapide,float maintenant){
        if(phase!=Phase.Jeu||etat.Mode!=Vue.Marche||vuePort>=4||
           (montrer&&hud.BloqueMarche(souris,AuTreuil,stats)))return false;
        Ray r=optique.ScreenPointToRay(souris);
        if(!new Plane(V.up,V.zero).Raycast(r,out float d))return false;
        V but=r.GetPoint(d);but.y=0;
        if(caisse.gameObject.activeSelf){
            var boite=new Bounds(caisse.position,new V(.91f,.8f,.91f));
            if(boite.IntersectRay(r,out float entree)&&entree<d)return false;
        }
        int n=Tracer(corps.position,but);
        if(n==0)return false;
        bool doubleClic=maintenant-tempsClic<=.34f&&(dernierClic-but).sqrMagnitude<.16f;
        hisserArrivee=false;restant=n;enCourse=rapide||doubleClic||AssezLoin(corps.position,n);tempsClic=maintenant;dernierClic=but;
        if(!balise)balise=CreerBalise();
        balise.gameObject.SetActive(true);
        balise.position=but+.057f*V.up;
        tempsBalise=0;
        EclairerBalise(0,V.Distance(corps.position,but));
        return true;
    }
    V PasVersCible(ref V dir,bool course,float dt,V depart){
        V delta=trajet[restant-1]-depart;
        float distance=delta.magnitude;
        dir=delta.normalized;
        float vitesse=(enCourse||course)?4.48f:1.83f;
        if(restant==1)vitesse=Min(vitesse,Sqrt(38*distance));
        float pas=MoveTowards(mouvement.magnitude,vitesse,17*dt);
        mouvement=dir*pas;
        EclairerBalise(dt,V.Distance(depart,trajet[0]));
        if(distance>pas*dt+.00001f)return depart+mouvement*dt;
        V atteint=trajet[--restant];
        if(restant==0){mouvement=V.zero;balise.gameObject.SetActive(false);}
        return atteint;
    }
 }
}
