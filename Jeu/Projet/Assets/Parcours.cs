#if PORT_ESSAI
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace Port {
 internal sealed partial class Maelle {
    internal bool CoiffureVisible(int coupe,int couleur){
        if(!EnScene||!mat.tissu||mat.tissu.GetFloat(Ramasse)!=(coupe==2?1:0)||mat.tissu.GetVector(Racine).w!=(couleur==0?0:1))return false;
        if((mat.tissu.GetVector(Meche)-(Vector4)(Color)Forme.C(Reflets[couleur])).sqrMagnitude>.00001f)return false;
        for(int k=1;k<attachesCoiffure.Length;k++){
            var t=attachesCoiffure[k];
            if((t&&t.gameObject.activeInHierarchy)!=(k==coupe))return false;
            if(!t)continue;
            Mesh m=t.GetComponent<MeshFilter>().sharedMesh;
            if(t.parent!=tete||m.vertexCount<1000||m.vertexCount!=m.uv2.Length||t.GetComponent<Renderer>().sharedMaterial!=mat.tissu)return false;
        }
        return true;
    }
    internal Vector4 AngleTeste=>mat.tissu.GetVector(AnglePortrait);
    internal bool OrigineCheveux=>V.Distance((V)mat.tissu.GetVector(CentreTete),tete.position)<.0001f;
    readonly V[] attaches=new V[5];
    readonly Quaternion[] repos=new Quaternion[5];
    readonly V[][] peauAuRepos=new V[2][];
    internal bool VerifierBoucles(bool course){
        if(meches.Length!=attaches.Length)return false;
        for(int j=0;j<meches.Length;j++){
            var m=meches[j];
            if(!m||m.parent!=tete||!m.GetComponent<MeshFilter>()?.sharedMesh)return false;
            if(!course){attaches[j]=m.localPosition;repos[j]=m.localRotation;}
            else if(m.localPosition!=attaches[j]||Quaternion.Angle(repos[j],m.localRotation)<.05f)return false;
        }
        return true;
    }
    // Le bassin a des échelles différentes sur ses trois axes. Ramener chaque os
    // dans le repère du maillage avant de comparer les coutures ou de relever la pose.
    static void Articuler(SkinnedMeshRenderer peau,V[] pts,V[] normales=null){
        var os=peau.bones;
        var liant=peau.sharedMesh.bindposes;
        var poids=peau.sharedMesh.boneWeights;
        var inverses=new Matrix4x4[os.Length];
        for(int k=0;k<os.Length;k++){
            liant[k]=peau.transform.worldToLocalMatrix*os[k].localToWorldMatrix*liant[k];
            inverses[k]=liant[k].inverse.transpose;
        }
        for(int k=0;k<pts.Length;k++){
            V somme=V.zero,n=V.zero;
            void Part(int j,float a){
                if(a<=0)return;
                somme+=a*liant[j].MultiplyPoint3x4(pts[k]);
                if(normales!=null)n+=a*inverses[j].MultiplyVector(normales[k]);
            }
            var b=poids[k];
            Part(b.boneIndex0,b.weight0); Part(b.boneIndex1,b.weight1);
            Part(b.boneIndex2,b.weight2); Part(b.boneIndex3,b.weight3);
            pts[k]=somme;
            if(normales!=null)normales[k]=n.normalized;
        }
    }
    // Copie de travail pour Blender, à partir de la pose du jeu en cours d'essai.
    internal void ReleverTenue(string fichier){
        using(var w=new BinaryWriter(File.Create(fichier))){
            var rendus=bassin.GetComponentsInChildren<Renderer>();
            w.Write(0x31444756);w.Write(rendus.Length);
            Matrix4x4 repere=bassin.parent.worldToLocalMatrix;
            foreach(var renduTenue in rendus){
                var peau=renduTenue as SkinnedMeshRenderer;
                var source=peau?peau.sharedMesh:renduTenue.GetComponent<MeshFilter>().sharedMesh;
                var m=repere*renduTenue.transform.localToWorldMatrix;
                var normal=m.inverse.transpose;
                var sommets=source.vertices;var normales=source.normals;
                if(peau)Articuler(peau,sommets,normales);
                var couleurs=source.colors32;var t=source.uv;var index=source.triangles;
                var nom=System.Text.Encoding.UTF8.GetBytes(renduTenue.name);
                w.Write(nom.Length);w.Write(nom);
                void Ecrire(V p){w.Write(p.x);w.Write(p.y);w.Write(p.z);}
                Ecrire(m.MultiplyPoint3x4(V.zero));
                w.Write(sommets.Length);w.Write(index.Length);
                for(int k=0;k<sommets.Length;k++){
                    Ecrire(m.MultiplyPoint3x4(sommets[k]));
                    Ecrire(normal.MultiplyVector(normales[k]).normalized);
                    var c=couleurs[k];w.Write(c.r);w.Write(c.g);w.Write(c.b);
                    w.Write((byte)RoundToInt(t[k].x));w.Write(t[k].y);
                }
                foreach(int i in index)w.Write(i);
            }
        }
    }
    internal bool ParureVisible(Parure choix){
        if(!garde||!EnScene||breloque!=choix[3])return false;
        for(int k=0;k<3;k++){
            if(pendants[k].gameObject.activeInHierarchy!=(choix[3]==k))return false;
        }
        Color c=Forme.C(Parure.Gemmes[choix[1]]);
        return mat.tissu.GetTexture(Sceaux)&&mat.tissu.GetTexture(PatineAcier)&&
               mat.tissu.GetFloat(Dessin)==choix[2]&&mat.tissu.GetVector(Finition)==aciers[choix[0]]&&
            ((Vector4)(mat.tissu.GetColor(PierreFine)-c)).sqrMagnitude<.0004f;
    }
    internal bool CoutureContinue(){
        float maxAngle=0;
        for(int j=0;j<=32;j++){
            float a=j/16f-1;
            V avant=CoupeCape(a,0);
            for(int i=1;i<=24;i++){
                V ici=CoupeCape(a,i*.012f);
                V apres=CoupeCape(a,(i+1)*.012f);
                maxAngle=Max(maxAngle,V.Angle(ici-avant,apres-ici));
                avant=ici;
            }
        }
        Debug.Log("Changement de tangente maximal à l’épaule en degrés "+maxAngle);
        return maxAngle<9;
    }
    internal bool EnScene=>bassin.gameObject.activeSelf;
    Vector3[] drapInitial;
    internal bool VerifierCape(bool course){
        var r=pan.GetComponent<SkinnedMeshRenderer>();
        bool Ecart(string raison){Debug.Log("Cape, anomalie "+raison);return false;}
        if(!r||!r.enabled||r.bones.Length!=plisCape.Length||pan.parent!=buste)return Ecart("montage "+pan+" / "+pan.parent+" / "+r?.bones.Length);
        for(int j=0;j<3;j++)if(plisCape[j].localPosition!=V.zero)return Ecart("os fixe "+j);
        var m=new Mesh();
        r.BakeMesh(m,false);
        var mesure=m.vertices;
        UnityEngine.Object.Destroy(m);
        var pts=r.sharedMesh.vertices;
        Articuler(r,pts);
        if(mesure.Length!=pts.Length||pts.Length==0||pts.Length!=r.sharedMesh.vertexCount)return Ecart("sommets "+pts.Length);
        if(!course)drapInitial=pts;
        if(drapInitial==null||drapInitial.Length!=pts.Length)return false;
        var patron=r.sharedMesh.vertices;
        var poids=r.sharedMesh.boneWeights;
        float amplitude=0;
        int bord=0;
        for(int j=0;j<pts.Length;j++){
            if(!r.localBounds.Contains(mesure[j])||!(pts[j].sqrMagnitude<4f)||!r.localBounds.Contains(pts[j]))return Ecart("limite "+j+" "+pts[j]+" "+r.localBounds);
            float delta=V.Distance(pts[j],drapInitial[j]);
            if(drapInitial[j].y<-.8f)amplitude=Max(amplitude,delta);
            // Les deux coutures se repèrent sur le patron avant déformation.
            if(patron[j].y>-.0001f&&Abs(patron[j].x)>.1729f){
                var attendu=buste.TransformPoint(new V(Sign(patron[j].x)*.173f,.508f,-.058f));
                var fixe=pan.TransformPoint(pts[j]);
                if(poids[j].boneIndex0>=3||poids[j].weight0<.9999f||V.Distance(attendu,fixe)>.0003f||delta>.0003f)
                    return Ecart("bord "+j+" "+delta+" "+pts[j]+" "+V.Distance(attendu,fixe));
                bord|=patron[j].x<0?1:2;
            }
        }
        Debug.Log($"Cape, deux coutures fixes {bord==3}, amplitude {amplitude:F4}");
        return bord==3&&(!course||amplitude>.065f);
    }
    internal bool VerifierCoudes(bool course){
        for(int i=0;i<2;i++){
            var r=bras[i].GetComponent<SkinnedMeshRenderer>();
            if(!r||!r.enabled||r.bones.Length!=2||r.bones[0]!=bras[i]||r.bones[1]!=avant[i])return false;
            var m=new Mesh();
            r.BakeMesh(m,false);
            var pts=m.vertices;
            UnityEngine.Object.Destroy(m);
            if(pts.Length==0||pts.Length!=r.sharedMesh.vertexCount)return false;
            if(!course)peauAuRepos[i]=pts;
            if(peauAuRepos[i]==null||peauAuRepos[i].Length!=pts.Length)return false;
            float mouvement=0;
            var volume=r.localBounds;
            for(int j=0;j<pts.Length;j++){
                if(!(pts[j].sqrMagnitude<1f)||!volume.Contains(pts[j]))return false;
                mouvement=Max(mouvement,V.Distance(pts[j],peauAuRepos[i][j]));
            }
            if(course&&mouvement<.012f)return false;
        }
        return true;
    }
 }
 public sealed partial class PortTest {
    string repertoire;
    bool ecran,essaiActif,film,boutique,details,littoral,galerie,matieres,assemblage,intro;
    V precedent;
    float mouvementMax,hauteurMin=float.MaxValue;
    int plan,erreurs;
    RenderTexture rendu;
    const int largeur=1440,hauteur=810;
    int[] jalons={0,30,63,106,134,199,225,266,296,346,365,436,475,546,598,652,710};
    bool Capturer(int n)=>film||Array.IndexOf(jalons,n)>=0;
    int fin=720;
    // Les temps de simulation sont fixes. Le chronomètre mural inclut les attentes
    // du moteur et du pilote, avec quatre lectures d'image hors chronométrage.
    bool chrono;
    long debutPlan,dureeAnime,octetsAnimes;
    static long Top()=>System.Diagnostics.Stopwatch.GetTimestamp();
    static double Millis(long delta)=>delta*1000.0/System.Diagnostics.Stopwatch.Frequency;
    void MesurerJeu(int f,float dt){
        int bloc=f/160,k=f%160;
        if(k==0){
            if(bloc==1||bloc==2)Action(9);
            if(bloc==2)Action(5);
            if(bloc==3)cap=79;
        }
        if(k==55){
            dureeAnime=octetsAnimes=0;debutPlan=Top();
        }
        V sens=bloc==0?(k<88?V.forward:V.back):V.zero;
        long octets=GC.GetAllocatedBytesForCurrentThread();
        long t=Top();
        Avance(sens,false,dt);
        dureeAnime+=Top()-t;octetsAnimes+=GC.GetAllocatedBytesForCurrentThread()-octets;
        optique.Render();
        if(k==154){
            double ms=Millis(Top()-debutPlan);
            Debug.Log(FormattableString.Invariant($"MESURE {bloc} mur={ms/100:F4} cpu={Millis(dureeAnime)/100:F5} octets={octetsAnimes}"));
            Prouver(ms>0&&rade.patine.Actif&&rade.patine.Ombres,"rendu actif au bloc "+bloc);
        }
        if(f==639){
            var reflets=optique.GetComponent<Reflets>();
            Debug.Log($"MIROIRS mer={reflets.vuesMer} pluie={reflets.vuesPluie} recadres={reflets.vuesRecadrees} pixels={reflets.pixelsMiroirs} evites={reflets.pixelsEconomises}");
        }
    }
    // Mêmes repères du quai et même focale pour comparer deux versions de Maëlle.
    // Série reproductible pour comparer la coupe, la broche et le repère au sol.
    bool retouche;
    void Retouche(int f,float dt){
        if(f==0){Changer(Vue.Tenue);Action(50);}
        if(f==29)Action(56);
        if(f==61)Action(57);
        if(f==144){Action(55);Action(50);Action(34);}
        if(f==182)Action(35);
        if(f==201)Action(36);
        if(f==222)Action(37);
        if(f==246){Action(34);Action(21);Action(5);}
        if(f==324)Action(5);
        if(f==355){
            corps.rotation=Quaternion.identity;
            Changer(Vue.Marche);Retirer();rotationY=21;cap=0;PlacerCamera();
            Prouver(Pointer(optique.WorldToScreenPoint(new V(1.7f,0,-2.99f)),false,8),"cible de proximité");
        }
        if(f==372)Prouver(!enCourse&&mouvement.magnitude>1.7f&&mouvement.magnitude<1.9f,"le trajet de deux mètres reste au pas");
        if(f==428)Prouver(enCourse&&mouvement.magnitude>4.4f,"le clic lointain déclenche la foulée de course");
        if(f==486)Prouver(restant==0&&!balise.gameObject.activeSelf&&V.Distance(corps.position,new V(-1.74f,0,3.85f))<.005f,"fin de course au point visé et retrait du repère");
        if(f==401){
            Prouver(restant==0&&V.Distance(corps.position,new V(1.7f,0,-2.99f))<.005f,"arrivée de proximité");
            cap=-12;rotationY=17;PlacerCamera();
            Prouver(Pointer(optique.WorldToScreenPoint(new V(-1.74f,0,3.85f)),false,11),"longue traversée");
        }
        Avance(V.zero,false,dt);ambiance.Piste();
        float L(int a,int b)=>SmoothStep(0,1,InverseLerp(a,b,f));
        void Viser(V cible,float angle,float hauteur,float rayon,float champ){
            optique.transform.position=cible+Quaternion.Euler(0,angle,0)*new V(0,hauteur,rayon);
            optique.transform.LookAt(cible);optique.fieldOfView=champ;
            rade.patine.FoyerTenue=rayon-.09f;
        }
        if(f<144){
            float angle=19-20*L(4,24)+17*L(34,56)+154*L(75,125);
            Viser(corps.position+V.up*1.586f,angle,.041f+.079f*L(78,130),1.26f,24.8f);
        }else if(f<246){
            float angle=-21+39*L(149,236);
            Viser(corps.position+V.up*1.316f,angle,.038f,1.21f,19.75f);
        }else if(f<355){
            if(f<304)Viser(corps.position+V.up*.914f,28+23*L(290,350),.092f,3.1f,37.6f);
            else{
                corps.rotation=Quaternion.Euler(0,164,0);
                Viser(corps.position+V.up*.914f,187+12*L(304,354),.092f,3.1f,37.6f);
            }
        }else if(f<400){
            var cible=new V(1.7f,.072f,-2.99f);
            optique.transform.position=cible+new V(1.6f,1.31f,-1.52f);
            optique.transform.LookAt(cible);
            optique.fieldOfView=34;
        }
        if(Capturer(f))optique.Render();
    }
    bool cheveux;
    void EssaiCheveux(int f,float dt){
        if(f==0){
            Prouver(maelle.CoiffureVisible(0,0),"boucles de départ");
            Changer(Vue.Tenue);Action(50);
            bool exact=true;
            for(int t=0;t<2;t++){
                for(int i=0;i<Maelle.Coupes.Length;i++)for(int j=0;j<Maelle.Nuances.Length;j++){
                    Action(55+i);Action(60+j);
                    if(!maelle.CoiffureVisible(i,j)||CodeCoiffure!=i+Maelle.Coupes.Length*j)exact=false;
                }
                ToucheT();
            }
            Prouver(exact,"trois coiffures et cinq couleurs sur chacune des deux tenues");
            LireCoiffure(-1);
            Prouver(CodeCoiffure==0&&maelle.CoiffureVisible(0,0),"repli si la sauvegarde est invalide");
            Action(50);Action(34);
        }
        if(f==31)Action(35);
        if(f==40)Action(39);
        if(f==68){Action(32);Action(36);Action(40);}
        if(f==106){Action(20);Action(50);}
        if(f==132)Prouver(salon&&vueTenue==1&&zoomBijou==0&&maelle.CoiffureVisible(0,0),"ouverture du salon sur le visage");
        if(f==147)Action(56);
        if(f==155)ViserPiece(180);
        if(f==175)Action(62);
        if(f==203)Action(52);
        if(f==237)Prouver(Abs(DeltaAngle(orbite,corps.eulerAngles.y))<5,"vue de nuque");
        if(f==247){Action(57);Action(61);}
        if(f==271)Action(51);
        if(f==311){Action(63);ViserPiece(170);}
        if(f==335){Action(64);ViserPiece(190);}
        if(f==364)ToucheT();
        if(f==378)Prouver(!maelle.garde&&maelle.CoiffureVisible(2,4),"même chignon en tenue de route");
        if(f==388){ToucheT();Action(50);Action(35);Action(39);}
        if(f==417){
            Changer(Vue.Marche);
            LireCoiffure(0);parure.Lire(0);ChargerParure();ChangerCouleur(0);
            Action(54);Action(50);
            Prouver(!salon&&parure[2]==1&&maelle.CoiffureVisible(2,4)&&CodeCoiffure==14,"sauvegarde et relecture isolées, verrouillage en marche");
            Changer(Vue.Tenue);Action(50);Action(54);
            Prouver(parure[2]==1&&maelle.CoiffureVisible(0,0),"retour aux boucles sans modifier les émaux");
            Action(56);Action(50);Action(20);
            Prouver(parure.Code==0&&maelle.CoiffureVisible(1,0),"retour aux émaux sans modifier la tresse");
            Action(50);Action(51);ViserPiece(180);
        }
        Avance(V.zero,false,dt);ambiance.Piste();
        if(!ecran&&Capturer(f))optique.Render();
    }
    bool orfevre;
    void Essayage(int f,float dt){
        if(f==0){
            Changer(Vue.Tenue);
            var essai=new Parure();bool exact=true;
            for(int i=0;i<Parure.Nombre;i++){
                essai.Lire(i);
                maelle.Personnaliser(essai);
                if(essai.Code!=i||!maelle.ParureVisible(essai))exact=false;
            }
            Prouver(exact,"sélection des pièces et décodage des 768 combinaisons");
            essai.Lire(Parure.Nombre);
            Prouver(essai.Code==0&&!essai.Choisir(4,3)&&!essai.Choisir(-1,1),"valeurs hors catalogue");
            Prouver(maelle.CoutureContinue(),"courbe continue du col aux omoplates");
            Action(20);
            Prouver(maelle.ParureVisible(parure)&&parure.Code==0,"tenue d’origine");
        }
        if(f==21)Action(34);
        if(f==46)Action(35);
        if(f==65)Action(39);
        if(f==91)Action(43);
        if(f==122)Action(31);
        if(f==147)Action(47);
        if(f==184)Action(21);
        if(f==223){Action(32);Action(36);Action(40);}
        if(f==248)Action(44);
        if(f==273)Action(48);
        if(f==309)Action(21);
        if(f==343){Action(33);Action(37);Action(38);Action(42);Action(21);}
        if(f==371){Action(41);Action(45);}
        if(f==397){
            Prouver(parure[2]==3&&parure[3]==3&&maelle.ParureVisible(parure),"rune et breloque retirées indépendamment");
            Action(20);
            Prouver(parure.Code==0&&etat.Teinte==0&&maelle.ParureVisible(parure),"retour aux cinq réglages d’origine");
            Action(31);Action(35);Action(39);Action(43);Action(47);Action(21);
        }
        if(f==424){ToucheT();Prouver(!maelle.garde&&!avantGarde.EnScene,"tenue de route sans ornement fantôme");}
        if(f==448){
            ToucheT();
            Prouver(parure.Code==341&&maelle.ParureVisible(parure)&&etat.Teinte==1,"conservation du choix après échange de tenue");
            Changer(Vue.Marche);
            parure.Lire(0);ChargerParure();ChangerCouleur(0);
            Prouver(parure.Code==341&&etat.Teinte==1&&maelle.ParureVisible(parure),"relecture des choix en mémoire isolée");
            Action(20);Prouver(parure.Code==341,"personnalisation verrouillée hors de la garde-robe");
            Changer(Vue.Tenue);Action(21);
        }
        if(f==470)Action(5);
        if(f==495){Action(5);Action(6);}
        if(f==531){Action(6);Action(20);Action(13);}
        Avance(V.zero,false,dt);ambiance.Piste();
        if(f==40||f==81||f==117||f==234||f==268||f==390){
            Prouver(zoomBijou>.99f&&maelle.ParureVisible(parure),"détail de la parure, image "+f);
        }
        if(f==180||f==305)Prouver(Abs(DeltaAngle(orbite,corps.eulerAngles.y))<12&&etat.Teinte==parure[4],"cape teinte et vue arrière");
        if(f==467)Prouver(zoomBijou==0&&vueTenue==0&&maelle.ParureVisible(parure),"ensemble personnalisé en pied");
        if(f==558)Prouver(vueTenue==1&&parure.Code==0,"cadrage visage intact");
        if(!ecran&&Capturer(f))optique.Render();
    }
    bool itineraire;
    float pointeEst;
    bool sansCollision=true;
    void EssaiMarche(int f,float dt){
        bool Clic(V but,float heure,bool vite=false)=>Pointer(optique.WorldToScreenPoint(but),vite,heure);
        V objectif=new V(0,0,3.91f);
        if(f==0){
            Changer(Vue.Marche);Retirer();
            Prouver(SurCase(0,0,true),"caisse posée entre Maëlle et le treuil");
            montrer=true;
            Prouver(!Pointer(new V(Screen.width*.5f,Screen.height*.05f),false,0)&&restant==0,"les commandes absorbent les clics");
            montrer=false;
            Prouver(!Clic(V.zero,0)&&!Clic(new V(6,0,4),0)&&restant==0,"caisse et eau exclues");
            Prouver(!Clic(objectif,.5f),"depuis la caméra basse la caisse cache la destination");
            rotationY=24;PlacerCamera();
            V testCourt=new V(2,0,-1.81f);
            Prouver(!AssezLoin(testCourt,Tracer(testCourt,testCourt+2.99f*V.forward))&&
                AssezLoin(testCourt,Tracer(testCourt,testCourt+3.01f*V.forward)),"seuil de course à trois mètres");
            V detour=V.back*1.25f;
            int coins=Tracer(detour,-detour);
            Prouver(coins==3&&AssezLoin(detour,coins),"le détour autour de la caisse fait courir sur 2,50 m à vol d’oiseau");
            V pres=corps.position+V.forward*1.17f;
            Prouver(Clic(pres,.6f)&&!enCourse&&restant==1,"clic court à pied");
            Prouver(Clic(pres,.74f)&&enCourse,"double clic à courte distance");
            Prouver(Clic(pres,1.22f)&&!enCourse,"un nouveau clic réévalue la distance");
            Prouver(Clic(pres,1.69f,true)&&enCourse,"Maj même à courte distance");
            Prouver(Clic(objectif,2.13f)&&restant==3&&enCourse&&balise.gameObject.activeSelf,"course automatique sur le trajet à deux virages");
            Prouver(lumiereBalise&&lumiereBalise.shader.isSupported&&tempsBalise==0&&balise.childCount==0,"repère lumineux unique au clic");
            Prouver(!Clic(new V(0,0,8),2.4f)&&restant==3,"un clic hors quai conserve la destination");
        }
        if(f==20)Prouver(corps.position.z>-2.48f&&mouvement.magnitude>4&&tempsBalise>.5f,"course dès le premier clic lointain");
        if(f==35)Prouver(Clic(objectif,3.3f)&&Clic(objectif,3.47f)&&enCourse,"double clic pour courir");
        if(f==114){
            Prouver(sansCollision&&pointeEst>.9f&&V.Distance(corps.position,objectif)<.005f&&
                 mouvement==V.zero&&restant==0&&!balise.gameObject.activeSelf,"contournement sans contact, arrivée exacte et arrêt");
            Retirer();BasculerRade();
            Prouver(Clic(new V(1.5f,0,-1),6)&&vuePort==VueRade,"destination dans la rade");
        }
        if(f==139)Prouver(restant==0&&mouvement.x<0,"une flèche reprend la main");
        if(f==145){
            ChangerVuePort();
            Prouver(vuePort==1&&optique.orthographic&&Clic(new V(-1.78f,0,-1.9f),7,true)&&enCourse,"la vue haute et Maj-clic");
        }
        if(f==196){
            Prouver(restant==0&&V.Distance(corps.position,new V(-1.78f,0,-1.9f))<.005f,"arrivée en vue du dessus");
            ChangerVuePort();
            Prouver(Clic(new V(.6f,0,1.7f),8),"vue latérale");
            Changer(Vue.Construction);
            Prouver(!Clic(V.zero,9)&&restant==0&&!balise.gameObject.activeSelf,"construction isolée");
            Changer(Vue.Tenue);
            Prouver(!Clic(V.zero,10)&&restant==0,"garde-robe isolée");
            Changer(Vue.Marche);
            yeux=true;PlacerCamera();
            Prouver(Clic(new V(.6f,0,2),11),"vue subjective");
            yeux=false;
            Changer(Vue.Marche);
            Prouver(restant==0,"fermer la vue interrompt la marche");
        }
        Avance(f>=136&&f<=140?V.left:V.zero,false,dt);
        if(f<114){pointeEst=Max(pointeEst,Abs(corps.position.x));sansCollision&=Libre(corps.position);}
        ambiance.Piste();
        if(Capturer(f))optique.Render();
    }
    bool armure;
    void Inspection(int f,float dt){
        if(f==0){
            Changer(Vue.Marche);
            Action(17);
            Prouver(maelle==avantGarde&&maelle.garde&&maelle.EnScene&&maelle.Pieces==25&&maelle.ReliefPret,"Vanguard au lancement, tenue verrouillée en marche");
            Changer(Vue.Tenue);
            Action(11);
            ToucheT();
            var ancienne=messagere;
            Prouver(ancienne==maelle&&maelle.EnScene&&!avantGarde.EnScene&&!maelle.garde&&maelle.Pieces==25&&maelle.ReliefPret,"Brise avec ses ombres, une seule silhouette visible");
            Action(17);
            ToucheT();
            ToucheT();
            Prouver(ancienne==messagere&&!messagere.EnScene&&maelle==avantGarde&&maelle.EnScene&&etat.Teinte==1,"alternance réversible, teinture et deux modèles conservés");
            Action(10);
        }
        if(f==420)Changer(Vue.Marche);
        Avance(f<438||f>=560?V.zero:V.forward,f>=462&&f<560,dt);
        ambiance.Piste();
        if(f==0&&!film)maelle.ReleverTenue(Path.Combine(repertoire,"Vanguard.bin"));
        if(f==22||f==488||f==519){
            Prouver(maelle.VerifierCape(f!=22),"deux coins de cape fixés et ourlet animé, image "+f);
            Prouver(maelle.VerifierCoudes(f!=22),"coudes sous les lames, image "+f);
        }
        if(f==555)Prouver(etat.Mode==Vue.Marche&&corps.position.z>1&&maelle==avantGarde,"course en armure sur le quai");
        void Viser(float azimut,float hauteur,float levee,float rayon,float angle){
            var cible=corps.position+V.up*hauteur;
            optique.transform.position=cible+Quaternion.Euler(0,azimut,0)*new V(0,levee,rayon);
            optique.transform.LookAt(cible);optique.fieldOfView=angle;
            if(etat.Mode==Vue.Tenue)rade.patine.FoyerTenue=rayon-.09f;
        }
        if(f<300){
            float u=f/299f;
            Viser(360f*(u-.068f*Sin(2*PI*u)),.921f,.061f,3.14f,36.4f);
        }else if(f<420){
            float u=SmoothStep(0,1,(f-300)/119f);
            Viser(-26+53*u,.354f+1.077f*u,.005f+.097f*Sin(PI*u),1.59f+.16f*u,29.4f);
        }else{
            float u=SmoothStep(0,1,(f-420)/159f);
            Viser(137+48*u,1.017f,.157f+.49f*u,2.826f+.92f*u,44);
        }
        if(Capturer(f))optique.Render();
    }
    bool portrait,visage,tourH;
    void Etude(int f,float dt){
        if(f==0){
            Changer(Vue.Tenue);
            var frontal=Maelle.PoidsPortrait(V.forward);
            var cote=Maelle.PoidsPortrait(V.right);
            var trois=Maelle.PoidsPortrait((V.right+V.forward).normalized);
            bool transition=frontal.x>.999f && cote.z>.999f && trois.y>.96f;
            var ancien=frontal;
            for(int i=1;i<=720;i++){
                var v=Quaternion.Euler(0,i*.25f,0)*V.forward;
                var a=Maelle.PoidsPortrait(v);
                var b=Maelle.PoidsPortrait(new V(-v.x,v.y,v.z));
                transition &= Abs(a.x-b.x)+Abs(a.y-b.y)+Abs(a.z-b.z)+Abs(a.w+b.w)<.001f
                         && (a-ancien).magnitude<.048f && a.x+a.y+a.z<=1.0001f;
                ancien=a;
            }
            Prouver(transition&&ancien.x+ancien.y+ancien.z<.001f,"face, trois quarts et profil, continuité des poids sur les deux côtés");
            Prouver(maelle.HabitPret,"matière du personnage active");
            Prouver(maelle.ReliefPret,$"occlusion sur {maelle.Pieces} pièces mobiles");
        }
        if(f==5||(!visage&&f==121))Action(13);
        if(visage&&!tourH){
            if(f==205||f==293)Action(6);
            if(f==313)Action(5);
        }
        if(f==507)Action(11);
        if(f==550)Action(12);
        if(f==593)Action(10);
        if(f==600)Changer(Vue.Marche);
        Avance(f<620||f>=682?V.zero:V.forward,f>=638,dt);
        ambiance.Piste();
        if(f==43){
            var icone=Resources.Load<Texture2D>("MaellePortrait");
            Prouver(icone&&icone.width==512&&icone.height==464,"médaillon H au format du portrait");
            Prouver(maelle.VerifierBoucles(false),"cinq boucles attachées à la tête");
            Prouver(maelle.VerifierCoudes(false),"deux coudes articulés au repos");
            bool appuis=true;
            for(int i=0;i<2;i++)appuis&=Abs(maelle.Appui(i).y-.01f)<.012f;
            Prouver(appuis,"semelles au niveau des pavés");
        }
        if(f==663){
            Prouver(maelle.VerifierBoucles(true),"cinq boucles en mouvement avec racines stables");
            Prouver(maelle.VerifierCoudes(true),"les deux coudes se plient en course");
        }
        if(f==45)Prouver(Abs(optique.fieldOfView-29)<.01f&&rade.patine.FoyerTenue>1.25f,"garde-robe, zoom sur le visage");
        if(!visage&&f==169)Prouver(Abs(optique.fieldOfView-42)<.01f&&rade.patine.FoyerTenue>2.9f,"garde-robe, retour en pied");
        if(f==601)Prouver(rade.patine.FoyerTenue==0,"mise au point de marche rétablie");
        if(ecran)return;
        float U(int a,int b)=>SmoothStep(0,1,InverseLerp(a,b,f));
        void Plan(float azimut,float hauteur,float levee,float rayon,float angle){
            var cible=corps.position+V.up*hauteur;
            optique.transform.position=cible+Quaternion.Euler(0,azimut,0)*new V(0,levee,rayon);
            optique.transform.LookAt(cible);optique.fieldOfView=angle;
            if(etat.Mode==Vue.Tenue)rade.patine.FoyerTenue=rayon-.09f;
        }
        if(tourH){
            // Tour continu en lumière de jour. La tête et les mèches restent animées.
            float u=f/(float)(fin-1);
            float azimut=39f+360f*(u-.068f*Sin(2*PI*u));
            Plan(azimut,1.636f,.018f,1.374f,26);
            if(Capturer(f)){
                optique.Render();
                if(f%60==0||f==fin-1){
                    var p=maelle.AngleTeste;
                    float poids=p.x+p.y+p.z;
                    bool dos=azimut>135&&azimut<224;
                    Prouver(maelle.OrigineCheveux&&(!dos||poids<.012f)&&!soir&&!averse,
                        $"tour de Maëlle à {azimut:F0} degrés, lumière et coiffure");
                }
            }
            return;
        }
        if(visage){
            // Un seul travelling, du profil droit à la joue gauche, puis retour à la lumière du quai.
            float azimut=83-167*U(0,202)+117*U(202,348);
            Plan(azimut,1.591f,.019f+.041f*Cos(f*.017f),1.29f+.074f*Cos(f*.025f),27);
            if(f==0){
                Prouver(Maelle.Expression(0,0).z==0&&Maelle.Expression(.62f,0).z==1
                      &&Maelle.Expression(.84f,0).z==0,"fermeture et réouverture des paupières");
                Prouver(Maelle.Expression(1,0).x< -1&&Maelle.Expression(3.42f,0).x>1,
                        "déplacement du regard vers les deux côtés");
            }
            if(f==101)Prouver(etat.Mode==Vue.Tenue&&Abs(azimut)<2,"visage de face");
            if(f==200)Prouver(azimut< -82,"profil opposé");
            if(f==279)Prouver(soir&&!averse,"portrait au couchant");
            if(f==359)Prouver(!soir&&averse&&rade.Pluie>.5f,"portrait sous la pluie");
            if(Capturer(f)){
                optique.Render();
                var pose=maelle.AngleTeste;
                if(f==0)Prouver(pose.z>.52f&&pose.w>.78f,"correction de profil droit appliquée au matériau");
                if(f==67)Prouver(pose.y>.43f&&maelle.OrigineCheveux,"trois quarts et origine commune des mèches");
                if(f==101)Prouver(pose.x>.60f,"correction frontale appliquée au matériau");
                if(f==199)Prouver(pose.z>.52f&&pose.w<-.78f,"correction de profil gauche appliquée au matériau");
            }
            return;
        }
        if(f<120){
            float k=U(0,119);
            Plan(49-50*k,1.495f+.082f*k,.065f-.112f*k,1.46f-.36f*k,30);
        }else if(f<360){
            float k=U(120,359);
            Plan(9+184*k,.929f,.116f+.154f*Sin(k*PI),3.3f,34);
        }else if(f<480){
            float k=U(360,479);
            Plan(163-42*k,1.33f-.554f*k,.19f-.11f*k,1.6f,33);
        }else if(f<600){
            float k=U(480,599);
            Plan(-61+94*k,1.062f+.14f*k,.186f,2.7f-.52f*k,36);
        }else{
            float k=U(600,719);
            Plan(151+29*k,1.036f,.118f+.52f*k,2.78f+.64f*k,44);
        }
        if(f==100)Prouver(etat.Mode==Vue.Tenue&&optique.fieldOfView==30,"portrait de face");
        if(f==358)Prouver(optique.transform.forward.z>.94f,"vue de dos et nuque dégagée");
        if(f==551)Prouver(etat.Teinte==2,"passage par les teintures");
        if(f==594)Prouver(etat.Teinte==0,"retour à la garance");
        if(f==708)Prouver(etat.Mode==Vue.Marche&&corps.position.z>1,"course vers le treuil");
        if(Capturer(f))optique.Render();
    }
    void DemarrerEssai(){
        repertoire=Environment.GetEnvironmentVariable("PORT_RENDU");
        if(string.IsNullOrEmpty(repertoire))return;
        film=Array.IndexOf(Environment.GetCommandLineArgs(),"--film")>=0;
        boutique=Array.IndexOf(Environment.GetCommandLineArgs(),"--boutique")>=0;
        details=Array.IndexOf(Environment.GetCommandLineArgs(),"--details")>=0;
        littoral=Array.IndexOf(Environment.GetCommandLineArgs(),"--littoral")>=0;
        galerie=Array.IndexOf(Environment.GetCommandLineArgs(),"--galerie")>=0;
        matieres=Array.IndexOf(Environment.GetCommandLineArgs(),"--matieres")>=0;
        intro=Array.IndexOf(Environment.GetCommandLineArgs(),"--intro")>=0;
        ecran=intro&&!Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"--ecran")>=0;
        if(intro)jalons=new[]{0,73,92,108,121,149,178,205,230,251,271,301,318,357,398,465,544,583,654,719};
        assemblage=Array.IndexOf(Environment.GetCommandLineArgs(),"--assemblage")>=0;
        if(matieres||assemblage)jalons=new[]{0,60,120,179,180,240,300,359,360,420,480,539,540,600,660,719};
        if(galerie)jalons=new[]{0,48,109,137,180,239,240,296,365,415,479,480,564,624,690,719};
        if(littoral){
            fin=1320;
            Sons.piste=new float[fin*800];
            jalons=new[]{0,70,119,144,179,215,254,308,367,405,461,510,569,627,682,734,786,837,890,943,1002,1041,1118,1174,1237,1319};
        }
        chrono=Array.IndexOf(Environment.GetCommandLineArgs(),"--chrono")>=0;
        if(chrono){fin=640;jalons=new[]{40,200,360,520};}
        portrait=Array.IndexOf(Environment.GetCommandLineArgs(),"--portrait")>=0;
        visage=Array.IndexOf(Environment.GetCommandLineArgs(),"--visage")>=0;
        if(visage){
            portrait=true;fin=360;
            Sons.piste=new float[fin*800];
            jalons=new[]{0,16,17,18,19,20,21,39,67,82,96,101,110,121,122,123,124,125,126,127,128,144,165,181,199,238,279,302,325,359};
        }else if(portrait){
            jalons=new[]{0,25,47,60,83,98,119,120,168,202,236,280,316,350,360,398,426,457,477,480,516,561,596,604,623,638,652,663,677,704,719};
            if(!Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"--ecran")>=0){
                ecran=true;fin=170;jalons=new[]{2,43,98,168};
            }
        }
        tourH=Array.IndexOf(Environment.GetCommandLineArgs(),"--tour-h")>=0;
        if(tourH){
            portrait=visage=true;
            fin=420;
            Sons.piste=new float[fin*800];
            jalons=new[]{0,30,60,90,120,150,180,210,240,270,300,330,360,390,419};
        }
        armure=Array.IndexOf(Environment.GetCommandLineArgs(),"--armure")>=0;
        if(armure){
            fin=580;Sons.piste=new float[fin*800];
            jalons=new[]{0,21,45,52,58,71,85,103,124,149,180,207,240,269,299,300,335,360,384,416,432,464,488,519,551,579};
        }
        itineraire=Array.IndexOf(Environment.GetCommandLineArgs(),"--itineraire")>=0;
        if(itineraire){
            fin=202;Sons.piste=new float[fin*800];jalons=new[]{0,20,40,56,68,91,111,128,158,191,199};
        }
        retouche=Array.IndexOf(Environment.GetCommandLineArgs(),"--retouche")>=0;
        if(retouche){
            fin=488;Sons.piste=new float[fin*800];
            jalons=new[]{4,24,33,56,64,74,96,111,133,150,176,191,216,238,280,309,349,355,359,368,380,385,393,403,413,429,455,479,487};
        }
        cheveux=Array.IndexOf(Environment.GetCommandLineArgs(),"--cheveux")>=0;
        if(cheveux){
            ecran=!Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"--ecran")>=0;
            fin=462;Sons.piste=new float[fin*800];
            jalons=new[]{25,62,100,138,168,197,217,241,265,287,306,328,355,382,410,459};
        }
        orfevre=Array.IndexOf(Environment.GetCommandLineArgs(),"--orfevre")>=0;
        if(orfevre){
            ecran=!Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"--ecran")>=0;
            fin=564;Sons.piste=new float[fin*800];
            jalons=new[]{15,40,63,81,117,142,180,218,243,268,305,338,365,390,417,438,467,493,527,558};
        }
        Directory.CreateDirectory(repertoire);
        AudioListener.volume=0;Application.runInBackground=true;
        Time.captureFramerate=30;QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
        essaiActif=true;horloge=0;
        if(ecran){
            Debug.Log($"Essai de la fenêtre {Screen.width}x{Screen.height}");
            StartCoroutine(Photographe());
            return;
        }
        rendu=new RenderTexture(largeur,hauteur,24,RenderTextureFormat.ARGB32){antiAliasing=4};
        rendu.Create();
        optique.targetTexture=rendu;
        optique.aspect=(float)largeur/hauteur;
        optique.enabled=false;
        Debug.Log("Essai visible "+largeur+"x"+hauteur+" sur "+SystemInfo.graphicsDeviceName);
        StartCoroutine(Photographe());
    }
    void Prouver(bool ok,string nom){
        if(!ok)erreurs++;
        Debug.Log((ok?"OK ":"ECHEC ")+nom);
    }
    void Visite(float dt){
        if(plan>=fin){if(++plan>fin+30)Application.Quit(4);return;}
        int f=plan++;
        float t=f/30f;
        Sons.index=f*800;
        float L(float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,t));
        montrer=ecran; // Conserver l’interface pour l’essai en fenêtre.
        if(chrono){MesurerJeu(f,dt);return;}
        if(retouche){Retouche(f,dt);return;}
        if(cheveux){EssaiCheveux(f,dt);return;}
        if(orfevre){Essayage(f,dt);return;}
        if(itineraire){EssaiMarche(f,dt);return;}
        if(armure){Inspection(f,dt);return;}
        if(portrait){Etude(f,dt);return;}
        if(intro){
            FilmOuverture(f,dt);
            return;
        }
        if(matieres||assemblage){
            Avance(V.zero,false,dt);
            ambiance.Piste();
            int vue=f/180;
            float u=SmoothStep(0,1,InverseLerp(9,171,f%180));
            var porte=detailsPort[2];
            (V oeil,V cible,float champ) debut,arrivee;
            if(assemblage){
                if(vue==0){
                    debut=(new V(1.8f,.35f,-2.84f),new V(2.02f,.01f,-1.91f),35);
                    arrivee=(new V(2.63f,.634f,-3.094f),new V(3.35f,.141f,-.915f),44);
                }else if(vue==1){
                    debut=(new V(6.871f,1.25f,-7.96f),new V(4.538f,.091f,-5.974f),38);
                    arrivee=(new V(6.52f,.867f,-4.942f),new V(4.973f,.043f,-3.71f),42);
                }else if(vue==2){
                    var a=detailsPort[9];var b=detailsPort[10];
                    debut=(a.oeil,a.cible,a.champ);
                    arrivee=(b.oeil,b.cible,b.champ);
                }else{
                    var c=detailsPort[11];
                    debut=(new V(2.229f,6.531f,4.122f),new V(-9.711f,8.043f,25.265f),41);
                    arrivee=(c.oeil,c.cible,c.champ);
                }
            }else if(vue==0){
                debut=(porte.oeil,porte.cible,porte.champ);
                arrivee=(new V(-3.83f,1.285f,6.991f),new V(-5.127f,1.065f,7.951f),38);
            }else if(vue==1){
                debut=(new V(-5.141f,1.723f,4.304f),new V(-6.373f,1.816f,4.74f),37);
                arrivee=(new V(-5.28f,1.972f,5.54f),new V(-6.35f,1.846f,5.01f),39);
            }else if(vue==2){
                debut=(new V(-5.16f,1.45f,6.073f),new V(-6.41f,1.426f,6.534f),41);
                arrivee=(new V(-5.461f,.953f,6.646f),new V(-6.397f,.892f,6.192f),39);
            }else{
                debut=(new V(-4.409f,.569f,6.658f),new V(-6.133f,.32f,6.391f),32);
                arrivee=(porte.oeil,porte.cible,porte.champ);
            }
            optique.transform.position=V.Lerp(debut.oeil,arrivee.oeil,u);
            optique.transform.LookAt(V.Lerp(debut.cible,arrivee.cible,u));
            optique.fieldOfView=Lerp(debut.champ,arrivee.champ,u);
            if(Capturer(f))optique.Render();
            if(f%180==0)Prouver(rade.patine.Actif&&rade.patine.Ombres&&rade.patine.Optique,"finition sur le plan "+(vue+1));
            return;
        }
        if(galerie){
            // Les trois poses de F6, puis un pas de côté sans changer le décor.
            int scene=f/240;
            float avance=L(18.1f,21.94f);
            Avance(avance>0&&avance<1?V.forward:V.zero, f>=574&&f<601,dt);
            ambiance.Piste();
            int image=f%240;
            float s=SmoothStep(0,1,InverseLerp(31,233,image));
            var cadre=detailsPort[scene==0?2:scene==1?4:8];
            V oeil=scene==0?new V(-3.86f,1.27f,7.01f):
                   scene==1?new V(-1.73f,2.95f,2.31f):new V(8.64f,1.61f,-4.83f);
            V point=scene==0?new V(-4.95f,.985f,7.752f):
                    scene==1?new V(-4.96f,3.57f,6.57f):new V(1.11f,1.96f,10.86f);
            optique.transform.position=V.Lerp(cadre.oeil,oeil,s);
            optique.transform.LookAt(V.Lerp(cadre.cible,point,s));
            optique.fieldOfView=Lerp(cadre.champ,scene==0?39:scene==1?51:56,s);
            if(image==0)Prouver(optique.transform.position==cadre.oeil&&Abs(optique.fieldOfView-cadre.champ)<.01f,"cadre F6 "+cadre.nom);
            if(Capturer(f))optique.Render();
            return;
        }
        if(littoral){
            if(f==923){Prouver(AuTreuil,"treuil dans la visite");Action(7);}
            if(f==1032)Action(5);
            if(f==1168){Action(5);Action(6);}
            bool aller=f>=120&&f<231,retour=f>=1067&&f<1163;
            Avance(aller?V.forward:retour?V.back:V.zero,f>=153&&f<178||f>=1103&&f<1129,dt);
            ambiance.Piste();
            if(f==1020)Prouver(lever&&voile>.999f,"voile sous le vent");
            if(f==1142)Prouver(rade.Pluie>.99f,"retour en averse");
            if(f==1318)Prouver(rade.Pluie<.01f&&soir,"éclaircie du soir");
            void Plan(V oeil,V vise,float champ){
                optique.transform.position=oeil;
                optique.transform.LookAt(vise);
                optique.fieldOfView=champ;
            }
            float s;
            if(t<4){
                s=L(0,4);
                Plan(new V(2.22f-.93f*s,.382f+.54f*s,-4.46f+2.68f*s),
                      new V(1.92f-1.33f*s,.008f+.11f*s,-3.41f+4.53f*s),41+4*s);
            }else if(t<8.5f){
                s=L(4,8.5f);
                Plan(corps.position+new V(.41f-.58f*s,1.4f+.235f*s,-2.26f-1.33f*s),
                      corps.position+new V(.081f-.17f*s,1.125f,0),40+9*s);
            }else if(t<13){
                s=L(8.5f,13);
                Plan(new V(-1.71f+1.04f*s,1.35f+.84f*s,-4.74f+4.49f*s),
                      new V(-5.26f,1.48f+1.30f*s,-.48f+5.92f*s),49+s*5);
            }else if(t<17.5f){
                s=L(13,17.5f);
                var a=detailsPort[1];var b=detailsPort[2];
                Plan(V.Lerp(a.oeil,b.oeil,s),V.Lerp(a.cible,b.cible,s),Lerp(a.champ,b.champ,s));
            }else if(t<21.5f){
                s=L(17.5f,21.5f);
                Plan(new V(-2.91f+1.46f*s,3.86f-.93f*s,3.54f-1.62f*s),
                     new V(-4.27f-.35f*s,3.75f-.42f*s,6.55f),47+4*s);
            }else if(t<25.5f){
                s=L(21.5f,25.5f);
                Plan(new V(-2.58f+1.09f*s,6.53f+1.86f*s,.33f+4.3f*s),
                     new V(-6.77f,5.14f+.281f*s,3.54f+3.31f*s),47);
            }else if(t<30.5f){
                s=L(25.5f,30.5f);
                Plan(new V(8.18f+1.24f*s,.536f+1.83f*s,7.85f-5.7f*s),
                     new V(5.62f-1.19f*s,-.31f+.647f*s,5.37f-.81f*s),47+4*s);
            }else if(t<34.5f){
                s=L(30.5f,34.5f);
                Plan(new V(3.95f-1.18f*s,1.36f+.59f*s,-3.37f+5.43f*s),
                     new V(9.78f-4.17f*s,1.08f+2.42f*s,6.85f+10.47f*s),54-9*s);
            }else if(t<39){
                s=L(34.5f,39);
                Plan(corps.position+new V(1.15f-1.58f*s,.381f+.96f*s,-3.85f),
                     corps.position+new V(1.03f-.92f*s,.21f+.88f*s,0),45+s*3);
            }else{
                s=L(39,44);
                Plan(new V(9.08f+2.72f*s,1.78f+2.74f*s,-8.51f-2.76f*s),
                     new V(-1.39f-.13f*s,1.61f+.51f*s,5.67f+2.21f*s),53-s*4);
            }
            if(Capturer(f))optique.Render();
            return;
        }
        if(details){
            if(f==538)Action(5);
            bool aller=f>=120&&f<231,retour=f>=576&&f<700;
            Avance(aller?V.forward:retour?V.back:V.zero,f>=153&&f<178||f>=620&&f<642,dt);
            ambiance.Piste();
            void Suivi(V oeil,V vise,float champ){
                optique.transform.position=oeil;
                optique.transform.LookAt(vise);
                optique.fieldOfView=champ;
            }
            if(f<120){
                float s=L(0,4);
                Suivi(new V(2.24f-.98f*s,.365f+.54f*s,-4.8f+2.74f*s),
                      new V(1.94f-1.49f*s,.006f+.128f*s,-3.81f+4.34f*s),41+3*s);
            }else if(f<252){
                float s=L(4,8.4f);
                Suivi(corps.position+new V(.49f-.66f*s,1.37f+.27f*s,-1.91f-1.74f*s),
                      corps.position+new V(.081f-.17f*s,1.18f,0),39+10*s);
            }else if(f<390){
                float s=L(8.4f,13);
                Suivi(new V(-1.71f+1.02f*s,1.39f+.84f*s,-4.74f+4.49f*s),
                      new V(-5.26f,1.64f+1.49f*s,-.48f+5.92f*s),50+s*6);
            }else if(f<540){
                float s=L(13,18);
                Suivi(new V(-2.91f+1.46f*s,3.86f-.93f*s,3.54f-1.62f*s),
                      new V(-4.27f-.35f*s,3.75f-.42f*s,6.55f),47+4*s);
            }else{
                float s=L(18,24);
                Suivi(corps.position+new V(1.22f-1.68f*s,.381f+1.04f*s,-3.85f),
                      corps.position+new V(1.03f-.92f*s,.21f+.88f*s,0),45+s*3);
            }
            if(f==225)Prouver(corps.position.z>3,"défilé des boutiques");
            if(f==655)Prouver(rade.Pluie>.99f,"pavage mouillé");
            if(Capturer(f))optique.Render();
            return;
        }
        if(boutique){
            if(f==0)Action(14);
            if(f==82)Action(15);
            if(f==141)Action(15);
            if(f==200)Action(15);
            if(f==424)Action(5);
            if(f==508){Action(5);Action(6);}
            if(f==598)Action(6);
            angleEtal=-38+38*L(0,2.55f)+44*L(7.4f,12.9f)-73*L(13.6f,20.9f);
            distEtal=5.6f-.96f*L(0,2.55f)-1.08f*L(7.5f,9)+2.54f*L(9,13.2f)-.9f*L(17,22);
            hausse=1.88f-.42f*L(7.6f,9.5f)+1.22f*L(9.55f,12)-.85f*L(13.7f,17.4f);
            Avance(V.zero,false,dt);ambiance.Piste();
            if(f==100||f==155||f==219)Prouver(couches==(f==100?0:f==155?1:2),"étape de finition "+couches);
            if(Capturer(f))optique.Render();
            return;
        }
        if(f==132){Prouver(AuTreuil,"arrivée au treuil");Action(7);}
        if(f==214)Prouver(lever&&voile>.999f,"grand-voile hissée");
        if(f==216)Action(3);
        if(f==248)Action(11);
        if(f==275)Action(12);
        if(f==302){Action(1);Prouver(etat.Mode==Vue.Marche&&etat.Teinte==2,"teinte conservée en marche");Action(3);Action(10);}
        if(f==314){Action(1);Action(2);Prouver(optique.orthographic,"construction");Prouver(!SurCase(0,5,true),"emplacement de Maëlle protégé");}
        if(f==331)Prouver(SurCase(0,1,true)&&caisse.gameObject.activeSelf&&!Libre(new V(0,0,1)),"caisse posée et solide");
        if(f==355)Prouver(SurCase(-1,2,true)&&Libre(new V(0,0,1)),"caisse déplacée");
        if(f==379){Retirer();Prouver(!caisse.gameObject.activeSelf,"caisse retirée");}
        if(f==395){Action(1);Action(5);Prouver(!optique.orthographic,"retour de la caméra");}
        if(f==490){Prouver(rade.Pluie>.99f&&corps.position.z<-3,"retour sous la pluie");Action(5);}
        if(f==506)Action(6);
        if(f==551){Action(4);Prouver(yeux,"vue subjective");}
        if(f==623){Action(4);Prouver(!yeux,"retour en poursuite");}
        cap=13*L(3.42f,6.9f)-13*L(10,11)-9*L(13.6f,15.6f)+9*L(15.8f,17.4f)+13*L(18.4f,20.3f)-13*L(20.8f,23.8f);
        rotationY=-7*L(4.5f,7)+7*L(9,10)-5*L(17.8f,20)+5*L(20.7f,22);
        if(etat.Mode==Vue.Tenue)orbite=145+78*L(7.2f,10.46f);
        V dir=(f>=18&&f<123||f>=512&&f<679)?V.forward:f>=398&&f<490?V.back:V.zero;
        Avance(dir,(f>=49&&f<92)||(f>=411&&f<472)||(f>=627&&f<656),dt);
        ambiance.Piste();
        if(f==0)References(true);
        if(f==63)References(false);
        if(f==712){
            Action(14);Action(15);
            Prouver(vuePort==4&&couches==0,"atelier sans texture");
            Action(14);Prouver(vuePort==0&&couches==2,"retour avec la peinture complète");
            bool visites=true;
            for(int i=0;i<detailsPort.Length;i++){
                Action(16);
                visites&=vuePort==5+i&&!optique.orthographic&&V.Distance(optique.transform.position,detailsPort[i].oeil)<.001f;
            }
            Action(16);
            Prouver(visites&&detailsPort.Length==12&&vuePort==0&&etat.Mode==Vue.Marche,
                $"F6, {detailsPort.Length} cadrages et retour en promenade");
            Action(14);Action(15);Action(16);ChangerVuePort();
            Prouver(couches==2&&vuePort==1&&optique.orthographic,"F4 vers F6 puis F2");
            V position=corps.position;
            Titre();Ouverture(dt,false,true);
            Prouver(phase==Phase.Jeu&&vuePort==0&&corps.position==position&&!enseigne.enabled,"Échap au titre conserve la position");
            Titre();Ouverture(dt,true,false);Ouverture(dt,true,false);
            Prouver(phase==Phase.Jeu&&!enseigne.enabled&&corps.position==position,"deuxième clic pour passer l’approche");
            Action(9);Action(4);
            Prouver(yeux&&vuePort==0&&Abs(optique.fieldOfView-68)<.01f,"vue subjective depuis la rade");
            Action(9);
            bool cadre=true;
            foreach(float x in new[]{-3.74f,3.74f})foreach(float z in new[]{-5.53f,5.53f}){
                corps.position=new V(x,0,z);
                PlacerCamera();
                V bas=optique.WorldToViewportPoint(corps.position);
                V haut=optique.WorldToViewportPoint(corps.position+V.up*2.04f);
                cadre&=bas.x>.14f&&bas.x<.86f&&bas.y>.207f&&haut.y<.85f&&haut.z>0;
            }
            corps.position=position;
            Prouver(cadre,"tête et pieds dans le cadre aux quatre coins du quai");
            ChangerVuePort();
            Prouver(!yeux&&vuePort==1&&optique.orthographic,"F2 après la rade");
            for(int i=0;i<9;i++)Action(16);
            bool retour=VueAvecMaelle;
            Action(9);
            Prouver(retour&&vuePort==0&&corps.position==position,"retour direct depuis La rade de F6");
            Changer(Vue.Marche);
        }
        if(f==1){
            int contacts=0;
            for(int i=-1;i<=1;i+=2)for(int j=0;j<48;j++){
                if(Physics.Raycast(new V(i*3.74f,2,-5.875f+.25f*j),V.down,out var touche,3)&&Abs(touche.point.y)<.01f)contacts++;
            }
            Prouver(contacts==96,"nouveaux côtés du quai "+contacts+" / 96");
            Prouver(rade.VerifierVol(out var preuve),preuve);
            Prouver(rade.fruitsSurBois==198&&rade.fruitsEmpiles==81,$"Marché, {rade.fruitsSurBois} fruits sur le bois et {rade.fruitsEmpiles} sur la couche inférieure");
            Prouver(rade.poches>190&&rade.corollesQuai>221&&rade.fissuresFleuries>27,
                $"Dallage, {rade.poches} groupes de plantain, {rade.fissuresFleuries} joints fleuris, {rade.corollesQuai} fleurs avec le parapet");
            Prouver(rade.hauteurPassage>0&&rade.hauteurPassage<.075f,
                $"Plantain de l’allée, sommets sous {rade.hauteurPassage*100:F1} cm");
            var crochet=GameObject.Find("La rade/Maison des primeurs/Crochet du fanal");
            Prouver(crochet&&V.Distance(crochet.transform.position,new V(-5.736f,2.558f,1.964f))<.001f,
                "Primeurs, point de suspension de la lanterne dans le jeu compilé");
            Prouver(rade.tours==7&&rade.assises>=72&&rade.courtines==6&&rade.maisonsHautes==5,
                $"Citadelle, {rade.tours} tours, {rade.assises} rangs de couverture et {rade.courtines} courtines. {rade.maisonsHautes} maisons sur les coteaux");
        }
        if(Capturer(f))optique.Render();
    }
    void FilmOuverture(int f,float dt){
        V depart=new V(0,0,-4.23f);
        if(f==0)Prouver(phase==Phase.Titre&&enseigne&&enseigne.Disponible&&enseigne.enabled,
            "écusson et écran titre sur la caméra du jeu");
        if(f==89)Prouver(corps.position==depart&&phase==Phase.Titre&&optique.transform.position.x>11,
            "attente sur la rade, Maëlle sur le quai");
        if(f<330){
            if(phase==Phase.Jeu)Avance(V.zero,false,dt);
            else Ouverture(dt,f==90,false);
            if(f==90)Prouver(phase==Phase.Approche&&enseigne.enabled,"clic vers Maëlle depuis la pose courante");
            if(f==130)Prouver(phase==Phase.Approche&&!enseigne.enabled,"titre fondu pendant le trajet");
            if(f>=90){
                var point=optique.transform.position;
                mouvementMax=Max(mouvementMax,V.Distance(point,precedent));
                hauteurMin=Min(hauteurMin,point.y);
            }
            if(f==329){
                V but=depart+new V(0,1.49f,-3.55f);
                Prouver(phase==Phase.Jeu&&corps.position==depart&&V.Distance(optique.transform.position,but)<.001f&&
                    Abs(optique.fieldOfView-49)<.01f,"raccord à la caméra de marche, Maëlle immobile");
                Prouver(mouvementMax<.17f&&hauteurMin>1.47f,
                    $"trajet continu, pas maxi {mouvementMax:F3} m à 30 Hz, caméra à {hauteurMin:F2} m ou plus");
            }
            precedent=optique.transform.position;
        }else{
            if(f==380)Action(9);
            if(f==412){
                V ecran=optique.WorldToScreenPoint(corps.position+V.up);
                Prouver(vuePort==VueRade&&corps.position.z>0&&ClicSurMaelle(ecran)&&!ClicSurMaelle(V.zero),
                    "caméra latérale jouable et clic sur Maëlle");
            }
            if(f==496){
                Action(9);
                Prouver(vuePort==0&&etat.Mode==Vue.Marche&&!yeux,"clic ramenant à la caméra de marche");
            }
            if(f>=496){
                cap=79+102*SmoothStep(0,1,InverseLerp(580,650,f));
                rotationY=7-8*SmoothStep(0,1,InverseLerp(580,650,f));
            }
            V trajet=f>=342&&f<405?V.forward:f>=409&&f<472?V.back:V.zero;
            if(f>=469&&f<481)trajet=V.right;
            Avance(trajet,f>=350&&f<399||f>=417&&f<466,dt);
        }
        ambiance.Piste();
        if(!ecran&&Capturer(f))optique.Render();
    }
    void References(bool retour){
        var im=new Texture2D(largeur,hauteur,TextureFormat.RGB24,false);
        void Photo(string nom,bool autreVue=true){
            if(autreVue)ChangerVuePort();
            optique.Render();
            RenderTexture.active=rendu;im.ReadPixels(new Rect(0,0,largeur,hauteur),0,0,false);
            RenderTexture.active=null;
            File.WriteAllBytes(Path.Combine(repertoire,nom+".jpg"),im.EncodeToJPG(95));
        }
        if(retour){
            // Les deux contrechamps avec la même focale et le même départ que dans le jeu.
            var rotation=corps.rotation;
            cap=79;rotationY=7;
            corps.rotation=Quaternion.Euler(0,cap,0);
            PlacerCamera();Photo("Phare",false);
            cap=181;rotationY=-1;
            corps.rotation=Quaternion.identity;
            PlacerCamera();Photo("Rue",false);
            cap=rotationY=0;corps.rotation=rotation;
            Destroy(im);PlacerCamera();
            return;
        }
        Photo("Dessus");Photo("Gauche");Photo("Trois-quarts");
        ChangerVuePort();
        Prouver(vuePort==0&&!optique.orthographic&&Abs(optique.fieldOfView-49)<.01f,"tour des trois vues du port");
        // Même cadrage, mêmes ombres et même texture couleur, une seule variable.
        var relief=rade.pigment.GetTexture("_Relief");
        var couleur=rade.pigment.GetTexture("_Paves");
        Prouver(relief&&couleur&&relief.width==1024&&couleur.width==1024,"deux textures de Blender chargées");
        var plane=new Texture2D(1,1,TextureFormat.RGBA32,false,true);
        plane.SetPixel(0,0,new Color(.5f,.5f,1,1));plane.Apply();
        optique.transform.position=corps.position+new V(1.31f,.55f,-1.56f);
        optique.transform.LookAt(corps.position+new V(1.06f,.02f,.12f));
        optique.fieldOfView=37;
        var grain=rade.pierre.GetTexture("_FailleCalcaire");
        rade.pierre.SetTexture("_FailleCalcaire",plane);
        rade.pigment.SetTexture("_Relief",plane);Photo("Couleur",false);
        rade.pierre.SetTexture("_FailleCalcaire",grain);
        rade.pigment.SetTexture("_Relief",relief);Photo("Relief",false);
        void Detail(string nom,V oeil,V vise,float fov){
            optique.transform.position=oeil;
            optique.transform.LookAt(vise);
            optique.fieldOfView=fov;
            Photo(nom,false);
        }
        Detail("Amarres",new V(-2.68f,1.14f,.08f),new V(-4.59f,.62f,1.49f),39);
        Detail("Primeurs",new V(-1.29f,1.48f,-4.88f),new V(-5.03f,1.19f,-.53f),49);
        Detail("Fleurs",new V(-3.21f,.83f,-3.74f),new V(-4.47f,.64f,-1.41f),37);
        Detail("Linotte",new V(1.71f,1.31f,5.1f),new V(5.52f,3.51f,19.94f),40);
        Detail("Ruelle",new V(-2.48f,1.48f,4.3f),new V(-3.47f,2.74f,19.24f),46);
        Detail("Rive",new V(2.36f,1.09f,-3.88f),new V(4.47f,.73f,-.99f),38);
        Prouver(rade.pierre.GetTexture("_GrainCalcaire")&&grain&&rade.pierre.shader.isSupported,"pierre Meshy");
        Prouver(rade.pierre.GetTexture("_Veine")&&Shader.GetGlobalTexture("_PortAtelier")&&Shader.GetGlobalTexture("_PortEtoffes"),"trois textures Sunburst chargées");
        Detail("Joints",new V(1.8f,.35f,-2.84f),new V(2.02f,.01f,-1.91f),35);
        Detail("Pavage",new V(.88f,2.81f,-4.24f),new V(.89f,0,-2.18f),52);
        Detail("Seuil",new V(-4.27f,.545f,6.645f),new V(-6.31f,.38f,6.415f),32);
        Detail("Porte",new V(-2.98f,1.33f,6.919f),new V(-6.27f,1.32f,6.44f),48);
        var patine=rade.patine;
        int passages=patine.Passages;
        Prouver(patine.Actif&&passages>0&&Shader.GetGlobalTexture("_Pigments")?.width==1024,"brosse de pigments et contacts sur la caméra");
        patine.Temoin(true);
        Photo("Modele",false);
        Prouver(patine.Passages==passages&&Shader.GetGlobalFloat("_Temoin")>.5f,"F7 suspend les finitions");
        patine.Temoin(false);
        patine.Optique=false;
        Photo("Net",false);
        patine.Ombres=false;
        Photo("SansOmbre",false);
        patine.Ombres=true;
        patine.Optique=true;
        Photo("Retour",false);
        Prouver(patine.Passages==passages+2&&Shader.GetGlobalFloat("_Temoin")==0,"retour du contact et du foyer");
        Detail("Cruches",new V(-5.28f,1.972f,5.54f),new V(-6.35f,1.846f,5.01f),39);
        patine.Temoin(true);
        Photo("CruchesBrutes",false);
        patine.Temoin(false);
        Detail("Ferrure",new V(-5.41f,.96f,6.415f),new V(-6.38f,.996f,6.313f),38);
        Detail("Contrechamp",new V(-3.78f,1.461f,7.184f),new V(-6.107f,1.287f,6.011f),57);
        Detail("Tuiles",new V(-2.32f,7.19f,1.18f),new V(-6.67f,5.31f,4.48f),46);
        Detail("Halle",new V(-2.18f,6.96f,-2.612f),new V(-6.473f,5.282f,.18f),42);
        for(int k=9;k<detailsPort.Length;k++){
            var detail=detailsPort[k];
            Detail(k==9?"Vitres":k==10?"Terrasses":"Crete",detail.oeil,detail.cible,detail.champ);
        }
        Detail("Estacade",new V(6.871f,1.25f,-7.96f),new V(4.538f,.091f,-5.974f),38);
        Detail("Fleurettes",new V(1.753f,.486f,-3.819f),new V(2.391f,.092f,-2.19f),35);
        Detail("Etals",new V(-2.26f,1.25f,2.35f),new V(-5.52f,1.23f,4.55f),42);
        Detail("Mur",new V(11.41f,1.62f,-2.18f),new V(4.49f,.55f,1.56f),46);
        Detail("Large",new V(3.84f,1.61f,-3.12f),new V(9.11f,1.27f,6.15f),55);
        Detail("Ecume",new V(6.31f,1.62f,-4.11f),new V(5.51f,-.47f,-1.45f),49);
        Detail("Cote",new V(11.38f,3.71f,-10.56f),new V(-1.26f,1.85f,7.99f),49);
        var eau=GameObject.Find("Eau").GetComponent<Renderer>();
        var reflet=eau.sharedMaterial.GetTexture("_RefletMarin") as RenderTexture;
        Prouver(eau.sharedMaterial.shader.isSupported&&!eau.forceRenderingOff&&reflet&&reflet.IsCreated()
            &&eau.sharedMaterial.GetFloat("_VerreMarin")>.99f,"reflet de la jetée et retour à la caméra de jeu");
        Detail("Escalier",new V(8.29f,.94f,7.65f),new V(5.41f,-.272f,5.29f),46);
        Detail("Passage",new V(-3.77f,.74f,1.087f),new V(-6.15f,.69f,1.31f),51);
        Detail("Cordage",new V(3.49f,1.01f,-3.89f),new V(4.98f,.48f,-2.14f),39);
        Detail("Banniere",new V(-1.32f,2.12f,1.6f),new V(-4.72f,3.39f,6.38f),44);
        Detail("Halles",new V(1.2f,1.98f,-2.52f),new V(-5.71f,2.42f,6.1f),54);
        Detail("Maison",new V(-1.12f,3.0f,.094f),new V(-5.72f,2.949f,.094f),60);
        Detail("Etoffe",new V(-2.61f,3.59f,3.28f),new V(-4.18f,3.772f,6.61f),47);
        Prouver(Shader.Find("Port/Banniere")&&Shader.Find("Port/Banniere").isSupported,"matière des franges et du blason");
        Detail("Course",corps.position+new V(.58f,1.41f,-1.97f),corps.position+new V(.03f,1.15f,0),37);
        Destroy(plane);Destroy(im);
        PlacerCamera();
    }
    IEnumerator Photographe(){
        Texture2D x=null;

        for(;;){
            yield return new WaitForEndOfFrame();
            if(plan<1)continue;
            int n=plan-1;
            if(ecran&&Capturer(n)){
                var photo=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(repertoire,n.ToString("D4")+".jpg"),photo.EncodeToJPG(96));
                Destroy(photo);
            }else if(Capturer(n)){
                RenderTexture.active=rendu;
                if(!x)x=new Texture2D(largeur,hauteur,TextureFormat.RGB24,false);
                x.ReadPixels(new Rect(0,0,x.width,x.height),0,0,false);
                RenderTexture.active=null;
                File.WriteAllBytes(Path.Combine(repertoire,n.ToString("D4")+".jpg"),x.EncodeToJPG(93));
            }
            if(plan>=fin){
                byte[] bytes=new byte[4*Sons.piste.Length];
                Buffer.BlockCopy(Sons.piste,0,bytes,0,bytes.Length);
                File.WriteAllBytes(Path.Combine(repertoire,"sons.f32"),bytes);
                Debug.Log("Parcours terminé, erreurs "+erreurs);Application.Quit(erreurs==0?0:3);yield break;
            }
        }
    }
 }
}
#endif
