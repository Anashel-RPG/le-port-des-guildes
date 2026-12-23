using System;
using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace Port {
    public sealed partial class PortTest:MonoBehaviour {
        // Conserver les références de la scène d'origine et les identifiants des composants.
        public Transform corps,caisse,apercu;
        public Renderer veste;
        public Camera optique;
        readonly ReglesQuai etat=new ReglesQuai();
        static readonly Color[] tons={Forme.C(0xb12437),Forme.C(0x2e9ea7),Forme.C(0xffae2c)};
        float cap,camDistance=3.55f,orbite=165f,compteur,frequence,horloge,rotationY,voile,signal;
        int images,vuePort,couches=2;
        float zoomDetail=1,vueTenue,cibleTenue,margeCoiffe;
        void BasculerPortrait(){
            approcheBijou=0;
            if(etat.Mode==Vue.Tenue&&maelle.garde&&Abs(DeltaAngle(orbite,corps.eulerAngles.y))<99)ViserPiece(201);
            if(etat.Mode==Vue.Tenue)cibleTenue=cibleTenue>.5f?0:1;
        }
        internal static readonly (string nom,V oeil,V cible,float champ)[] detailsPort={
            ("Les pavés",new V(2.08f,.501f,-3.71f),new V(1.96f,.04f,-2.17f),38),
            ("Le seuil",new V(-4.27f,.545f,6.645f),new V(-6.31f,.38f,6.415f),32),
            ("Les pentures",new V(-2.98f,1.33f,6.919f),new V(-6.27f,1.32f,6.44f),48),
            ("Les toits",new V(-2.32f,7.19f,1.18f),new V(-6.67f,5.31f,4.48f),46),
            ("La bannière",new V(-2.61f,3.59f,3.28f),new V(-4.18f,3.772f,6.61f),47),
            ("Les amarres",new V(3.49f,1.01f,-3.89f),new V(4.98f,.48f,-2.14f),39),
            ("La cale",new V(8.29f,.94f,7.65f),new V(5.41f,-.272f,5.29f),46),
            ("Le large",new V(3.84f,1.61f,-3.12f),new V(9.11f,1.27f,6.15f),55),
            ("La rade",new V(11.38f,3.71f,-10.56f),new V(-1.26f,1.85f,7.99f),49),
            ("Les jardinières",new V(-3.483f,4.331f,4.714f),new V(-6.06f,4.084f,5.264f),39),
            ("Les tuiles",new V(-1.65f,7.324f,1.171f),new V(-6.278f,5.935f,7.614f),41),
            ("Le château",new V(-1.39f,8.06f,12.335f),new V(-9.815f,10.418f,27.75f),37)
        };
        float angleEtal,distEtal,hausse;
        bool montrer=true,stats,averse,soir,yeux,lever,ok,muet;
        Rade rade; Maelle maelle; Panneau hud; Sons ambiance; Grain grain;
        Maelle avantGarde,messagere;
        Vector3 mouvement;
        void Equiper(bool garde){
            if(etat.Mode!=Vue.Tenue || maelle.garde==garde)return;
            approcheBijou=zoomBijou=0;cadrerPiece=false;
            maelle.Visible(false);
            if(garde)maelle=avantGarde;
            else maelle=messagere??=new Maelle(corps,rade.pigment);
            maelle.Coiffer(coupe,nuance);
            maelle.Visible(true);
            maelle.Teindre(tons[etat.Teinte]);
            maelle.Pas(horloge,0,0);
        }
        bool AuTreuil=>corps.position.z>4.18f && Abs(corps.position.x-1.78f)<2.15f;
        public void ApercuTechnique(int heure){
            if(rade==null){rade=new Rade(optique,caisse);maelle=avantGarde=new Maelle(corps,rade.pigment,armure:true);}
            maelle.Pas(1,.08f,0);
            rade.Animer(1.1f,2f,.76f,heure==2,heure==1);
        }
        // La caméra principale définit la pose avant les passes de lumière et d’ombre.
        // La caméra du reflet ne doit pas modifier le visage entre ces passes.
        void OnEnable(){Camera.onPreCull+=PreparerPortrait;}
        void OnDisable(){Camera.onPreCull-=PreparerPortrait;}
        void PreparerPortrait(Camera camera){
            if(camera!=optique)return;
            Shader.SetGlobalVector("_ZoneMaelle",Vector4.zero);
            maelle?.PoserPortrait(camera);
        }
        // La scène témoin garde sa palette, y compris sans rechargement du domaine.
        internal void PreparerProfil(){
            var profil=GetComponent<ProfilAtelier>();
            Parure.Gemmes[0]=profil!=null?profil.Couleur:0x12c9ca;
            Parure.Noms[1][0]=profil!=null?profil.Nom:"Turquoise";
            SeuilCourse=profil!=null?Mathf.Clamp(profil.distanceCourse,1f,8f):3f;
        }
        internal float DistanceAtelier => SeuilCourse;
        void Start(){
            PreparerProfil();
#if PORT_ESSAI
            long debutPort=Top(),avantPort=GC.GetAllocatedBytesForCurrentThread();
#endif
            ApercuTechnique(0);
#if PORT_ESSAI
            Debug.Log(FormattableString.Invariant($"DECOR ms={Millis(Top()-debutPort):F3} octets={GC.GetAllocatedBytesForCurrentThread()-avantPort}"));
#endif
            voile=0;
            corps.position=new V(0,0,-4.23f);
            hud=new Panneau();
            grain=new Grain(optique);
            ambiance=Sons.Creer(optique);
            ChargerParure();ChangerCouleur(0);PlacerCamera();
#if PORT_ESSAI
            DemarrerEssai();
            if(essaiActif&&!intro)return;
#endif
            Titre();
        }
        void ChangerCouleur(int s){
            etat.Decaler(s);
            if(parure[4]!=etat.Teinte){parure.Choisir(4,etat.Teinte);aSauver=true;}
            rade.pigment.SetColor("_Teinte",tons[etat.Teinte]);
            maelle.Teindre(tons[etat.Teinte]);
        }
        void Changer(Vue v){
            if(etat.Mode==Vue.Tenue)SauverParure();
            salon=false;
            approcheBijou=zoomBijou=0;cadrerPiece=false;
            AnnulerMarche();
            if(vuePort==4){couches=2;rade.Finition(couches);}
            vuePort=0;etat.Changer(v);
            mouvement=V.zero;apercu.gameObject.SetActive(false);
            vueTenue=cibleTenue=0;
            if(etat.Mode==Vue.Tenue)orbite=corps.eulerAngles.y+215;
            maelle.Visible(!yeux||etat.Mode!=Vue.Marche);
            PlacerCamera();
        }
        void Hisse(){
            if(!AuTreuil||etat.Mode!=Vue.Marche||vuePort>=4)return;
            lever=!lever;
            if(!muet)ambiance?.Cloche();
            signal=1.6f;
        }
        void Action(int bouton){
            if(bouton==1)Changer(Vue.Marche);
            if(bouton==2)Changer(Vue.Construction);
            if(bouton==3)Changer(Vue.Tenue);
            if(bouton==4){yeux=!yeux;Changer(Vue.Marche);}
            if(bouton==5)averse=!averse;
            if(bouton==6)soir=!soir;
            if(bouton==7)Hisse();
            if(bouton==8)muet=!muet;
            if(bouton==9)BasculerRade();
            if(bouton==70||bouton==71)AllerAuTreuil(bouton==71);
            if(bouton==13)BasculerPortrait();
            if(bouton>=50&&bouton<65)Coiffure(bouton);
            if(bouton==17)Equiper(!maelle.garde);
            if(bouton==20||bouton==21||bouton>=30&&bouton<=48)Orfevrerie(bouton);
            if(bouton==14)VoirEtal();
            if(bouton==16)DetailSuivant();
            if(bouton==15&&vuePort==4){couches=(couches+1)%3;rade.Finition(couches);}
            if(bouton>=10&&bouton<=12)ChangerCouleur(bouton-10-etat.Teinte);
        }
        void ToucheT(){
            if(etat.Mode==Vue.Tenue)Action(17);
            else Titre();
        }
        void Update(){
            float dt=Min(.064f,Time.deltaTime);horloge+=dt;
#if PORT_ESSAI
            if(essaiActif){Visite(dt);return;}
#endif
            if(Input.GetKeyDown(KeyCode.F10))StartCoroutine(Photo());
            if(Input.GetKeyDown(KeyCode.M))Action(8);
            if(phase!=Phase.Jeu){
                bool clicTitre=Input.GetMouseButtonDown(0);
                if(ToucherLangues(clicTitre))clicTitre=false;
                bool jouer=clicTitre||Input.GetKeyDown(KeyCode.Return)||
                           Input.GetKeyDown(KeyCode.KeypadEnter)||Input.GetKeyDown(KeyCode.Space);
                Ouverture(dt,jouer,Input.GetKeyDown(KeyCode.Escape));
                return;
            }
            if(Input.GetKeyDown(KeyCode.T)){
                ToucheT();
                if(phase!=Phase.Jeu)return;
            }
            bool clic=Input.GetMouseButtonDown(0);
            if(Input.GetKeyDown(KeyCode.C)||(clic&&VueAvecMaelle&&
               (!montrer||!hud.BloqueMarche(Input.mousePosition,AuTreuil,stats))&&ClicSurMaelle(Input.mousePosition))){
                clic=false;Action(9);
            }
            if(Input.GetKeyDown(KeyCode.F1))montrer=!montrer;
            if(Input.GetKeyDown(KeyCode.F2))ChangerVuePort();
            if(Input.GetKeyDown(KeyCode.F4))Action(14);
            if(Input.GetKeyDown(KeyCode.F5))Action(15);
            if(Input.GetKeyDown(KeyCode.F6))Action(16);
            bool temoin=Input.GetKey(KeyCode.F7);
            if(temoin==rade.patine.Ombres)rade.patine.Temoin(temoin);
            if(Input.GetKeyDown(KeyCode.F3))stats=!stats;
            if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.B))Changer(Vue.Construction);
            else if(Input.GetKeyDown(KeyCode.G))Changer(Vue.Tenue);
            else if(Input.GetKeyDown(KeyCode.Escape)){
                if(etat.Mode==Vue.Marche)yeux=false;
                Changer(Vue.Marche);
            }
            TouchesDeBarre();
            if(Input.GetKeyDown(KeyCode.V))Action(4);
            if(Input.GetKeyDown(KeyCode.P))Action(5);
            if(Input.GetKeyDown(KeyCode.L))Action(6);
            if(Input.GetKeyDown(KeyCode.E))Action(7);
            bool main=Input.GetMouseButton(1);
            float dx=main?Input.GetAxisRaw("Mouse X")*3:0;
            if(vuePort>=5){
                if(Input.GetKeyDown(KeyCode.R))Changer(Vue.Marche);
                zoomDetail=Clamp(zoomDetail-.055f*Input.mouseScrollDelta.y,.48f,1.31f);
                Avance(V.zero,false,dt);
                return;
            }
            if(etat.Mode==Vue.Tenue){
                if(!salon&&Input.GetKeyDown(KeyCode.LeftArrow))ChangerCouleur(-1);
                if(!salon&&Input.GetKeyDown(KeyCode.RightArrow))ChangerCouleur(1);
                RaccourcisBijoux();
                if(main)cadrerPiece=false;
                orbite+=dx;
                if(Input.mouseScrollDelta.y!=0)approcheBijou=0;
                if(Input.GetKeyDown(KeyCode.R))Action(salon?51:13);
                cibleTenue=Clamp01(cibleTenue+.145f*Input.mouseScrollDelta.y);
            }
            if(vuePort==4){
                angleEtal=Clamp(angleEtal+dx,-62,62);
                if(main)hausse=Clamp(hausse+Input.GetAxisRaw("Mouse Y")*.067f,1.04f,4.8f);
                distEtal=Clamp(distEtal-Input.mouseScrollDelta.y*.3f,3.18f,8.3f);
                Avance(V.zero,false,dt);
                return;
            }
            V d=V.zero;
            if(etat.Mode==Vue.Marche){
                if(main&&vuePort!=0)vuePort=0;
                cap+=dx;
                if(main)rotationY=Clamp(rotationY-Input.GetAxisRaw("Mouse Y")*2.1f,-28,33);
                if(Input.GetKeyDown(KeyCode.R)){vuePort=0;cap=rotationY=0;camDistance=3.55f;}
                camDistance=Clamp(camDistance-Input.mouseScrollDelta.y*.25f,2.05f,5.36f);
                float x=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-
                    (Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.Q)||Input.GetKey(KeyCode.LeftArrow)?1:0);
                float z=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.Z)||Input.GetKey(KeyCode.UpArrow)?1:0)-
                    (Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
                d=Quaternion.Euler(0,cap,0)*new V(x,0,z).normalized;
            }
            bool courir=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
            if(clic&&!main&&d==V.zero)Pointer(Input.mousePosition,courir,Time.unscaledTime);
            Avance(d,courir,dt);
            if(etat.Mode==Vue.Construction){
                Ray r=optique.ScreenPointToRay(Input.mousePosition);
                var sol=new Plane(V.up,V.zero);float distance;
                bool hit=sol.Raycast(r,out distance);
                V p=r.GetPoint(distance);
                ok=hit&&SurCase(Round(p.x),Round(p.z),Input.GetMouseButtonDown(0)&&(!montrer||!hud.Bloque(Input.mousePosition)));
                apercu.gameObject.SetActive(ok);
                if(Input.GetMouseButtonDown(1)||Input.GetKeyDown(KeyCode.Backspace))Retirer();
            }
        }
        void Retirer()=>caisse.gameObject.SetActive(false);
        bool SurCase(float x,float z,bool poser){
            if(!ReglesQuai.Emplacement(x,z,corps.position.x,corps.position.z))return false;
            apercu.position=new V(x,.05f,z);
            if(poser){caisse.position=new V(x,.37f,z);caisse.gameObject.SetActive(true);if(!muet)ambiance?.Pose();}
            return true;
        }
        bool Libre(V p)=>!caisse.gameObject.activeSelf||ReglesQuai.Emplacement(caisse.position.x,caisse.position.z,p.x,p.z);
        void Avance(V dir,bool course,float dt){
            if(etat.Mode!=Vue.Marche)dir=V.zero;
            if(etat.Mode==Vue.Tenue){
                margeCoiffe=MoveTowards(margeCoiffe,coupe==2?1:0,dt*4);
                vueTenue=MoveTowards(vueTenue,cibleTenue,dt*2.12f);
                if(cadrerPiece){
                    orbite=MoveTowardsAngle(orbite,butOrbite,dt*Max(42,Min(289,Abs(DeltaAngle(orbite,butOrbite))*8)));
                    if(Abs(DeltaAngle(orbite,butOrbite))<.01f)cadrerPiece=false;
                }
                zoomBijou=MoveTowards(zoomBijou,approcheBijou,dt*2.78f);
                hauteurBijou=MoveTowards(hauteurBijou,objectifBijou,dt*1.98f);
            }
            if(restant>0&&(dir!=V.zero||etat.Mode!=Vue.Marche||vuePort>=4))AnnulerMarche();
            V old=corps.position,p;
            if(restant>0)p=PasVersCible(ref dir,course,dt,old);
            else{
                mouvement=V.MoveTowards(mouvement,dir*(course?4.48f:1.83f),dt*(dir==V.zero?19:13));
                p=old+mouvement*dt;
            }
            p.x=Clamp(p.x,-LimiteX,LimiteX);p.z=Clamp(p.z,-LimiteZ,LimiteZ);
            if(!Libre(p)){
                AnnulerMarche();
                if(Libre(new V(old.x,0,p.z)))p.x=old.x;
                else if(Libre(new V(p.x,0,old.z)))p.z=old.z;else p=old;
            }
            corps.position=p;
            SuivreDemande();
            Shader.SetGlobalVector("_Joueuse",p);
            if(dir.sqrMagnitude>.01f)corps.rotation=Quaternion.RotateTowards(corps.rotation,Quaternion.LookRotation(dir),610*dt);
            float vitesse=V.Distance(old,p)/Max(.0001f,dt);
            bool frappe=maelle.Pas(horloge,dt,vitesse);
            rade.pierre.SetVector("_PiedG",maelle.Appui(0));
            rade.pierre.SetVector("_PiedD",maelle.Appui(1));
            V charge=caisse.position;
            rade.pierre.SetVector("_CaissePosee",new Vector4(charge.x,0,charge.z,caisse.gameObject.activeSelf?1:0));
            if(frappe&&!muet)ambiance?.Pas(vitesse);
            voile=MoveTowards(voile,lever?1:0,dt*.68f);signal=Max(0,signal-dt);
            rade.Animer(horloge,dt,SmoothStep(0,1,voile),averse,soir);
            if(ambiance)ambiance.Ambiance(rade.Pluie,muet);
            PlacerCamera();grain.Animer(dt,rade.Pluie,etat.Mode==Vue.Construction);
            compteur+=Time.unscaledDeltaTime;images++;
            if(compteur>=.75f){frequence=images/compteur;compteur=0;images=0;}
        }
        void VoirEtal(){
            bool entrer=vuePort!=4;
            yeux=false;Changer(Vue.Marche);
            if(!entrer)return;
            vuePort=4;maelle.Visible(false);
            angleEtal=-27;distEtal=5.06f;hausse=1.872f;
            PlacerCamera();
        }
        void DetailSuivant(){
            int n=vuePort>=5?vuePort+1:5;
            yeux=false;Changer(Vue.Marche);
            if(n-5>=detailsPort.Length)return;
            zoomDetail=1;vuePort=n;maelle.Visible(n-5==8);
            PlacerCamera();
        }
        void ChangerVuePort(){
            if(vuePort>=4||vuePort==VueRade)Changer(Vue.Marche);
            int suivante=(vuePort+1)%4;
            yeux=false;
            if(etat.Mode!=Vue.Marche)Changer(Vue.Marche);
            maelle.Visible(true);vuePort=suivante;
            cap=rotationY=0;
            PlacerCamera();
        }
        void PlacerCamera(){
            rade.patine.FoyerTenue=0;
            if(vuePort!=0){
                optique.orthographic=vuePort==1;
                var t=optique.transform;
                if(vuePort==VueRade){CadrerRade();return;}
                if(vuePort>=5){
                    var cadrage=detailsPort[vuePort-5];
                    optique.fieldOfView=cadrage.champ*zoomDetail;
                    t.position=cadrage.oeil;t.LookAt(cadrage.cible);
                }else if(vuePort==4){
                    float a=angleEtal*Deg2Rad;
                    optique.fieldOfView=47;
                    t.position=new V(-5.45f+distEtal*Cos(a),1.59f,distEtal*Sin(a));
                    t.LookAt(new V(-5.45f,hausse,0));
                }else if(vuePort==1){
                    optique.orthographicSize=Max(14.64f,17.2f/Max(.1f,optique.aspect));
                    t.position=new V(-1.62f,27,9.5f);t.LookAt(new V(-1.62f,0,9.5f),V.forward);
                }else if(vuePort==2){
                    optique.fieldOfView=37;
                    t.position=new V(13.31f,1.88f,corps.position.z);t.LookAt(new V(-3,1.02f,corps.position.z));
                }else{
                    optique.fieldOfView=38;
                    t.position=new V(9.4f,5.49f,-12.3f);t.LookAt(new V(1.54f,1.77f,7.2f));
                }
                return;
            }
            optique.orthographic=etat.Mode==Vue.Construction;
            if(optique.orthographic){
                optique.orthographicSize=Max(7.56f,7.92f/Max(.1f,optique.aspect));
                optique.transform.position=new V(9,14,-4.7f);optique.transform.LookAt(V.zero);
                return;
            }
            bool tenue=etat.Mode==Vue.Tenue;
            if(yeux&&!tenue){
                optique.fieldOfView=68;
                optique.transform.position=corps.position+V.up*1.547f;
                optique.transform.rotation=Quaternion.Euler(rotationY,cap,0);
                return;
            }
            float k=SmoothStep(0,1,vueTenue);
            float detail=tenue?SmoothStep(0,1,zoomBijou):0;
            optique.fieldOfView=tenue?Lerp(Lerp(42,29,k),28,detail):49;
            V centre=corps.position+V.up*(tenue?Lerp(Lerp(.91f,1.515f+.023f*SmoothStep(0,1,margeCoiffe),k),hauteurBijou,detail):1.20f);
            float angle=tenue?orbite:cap;
            V offset=Quaternion.Euler(tenue?0:Clamp(rotationY,-11,28),angle,0)*
                new V(0,tenue?Lerp(Lerp(.164f,.048f,k),.061f,detail):.29f,tenue?Lerp(Lerp(-3.06f,-1.43f,k),-1.553f,detail):-camDistance);
            V pos=centre+offset;
            if(pos.x < -3.91f){
                float delta=-3.91f-pos.x;
                pos.x=-3.91f;
                pos.y+=delta*(tenue?.65f:1.05f);
                pos.z+=delta*Sign(offset.z)*.38f;
            }
            if(caisse.gameObject.activeSelf&&pos.y<1.05f&&V.Distance(pos,caisse.position)<1.05f)pos.y=1.1f;
            pos.y=Max(.77f,pos.y);
            if(phase!=Phase.Jeu){CadrerOuverture(pos,centre);return;}
            optique.transform.position=pos;optique.transform.LookAt(centre);
            if(tenue)rade.patine.FoyerTenue=V.Distance(pos,centre)-.09f;
        }
        void OnGUI(){
            if(phase==Phase.Titre&&hud!=null)hud.ChoisirLangue(CentreTitre,Panneau.LangueSous(Input.mousePosition,CentreTitre));
            if(phase!=Phase.Jeu||!montrer||hud==null)return;
            RenseignerTableau();
            Action(hud.Dessiner(etat.Mode,maelle.garde,parure,salon,coupe,nuance,etat.Teinte,cibleTenue>.5f,yeux,vuePort,couches,AuTreuil,lever,voile,signal,corps.position.z,averse,soir,muet,stats?RoundToInt(frequence):-1));
        }
        IEnumerator Photo(){
            yield return new WaitForEndOfFrame();
            string chemin=System.IO.Path.Combine(Application.persistentDataPath,"Quai-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+".png");
            ScreenCapture.CaptureScreenshot(chemin);Debug.Log(chemin);
        }
    }
}
