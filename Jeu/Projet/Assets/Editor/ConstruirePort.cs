using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
namespace Port {
    public static class ConstruirePort {
        static readonly string basePath=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        static string dossier;
        static GameObject Objet(PrimitiveType type, string nom, Vector3 pos, Vector3 taille, Material mat, Transform parent=null){
            GameObject o=GameObject.CreatePrimitive(type);o.name=nom;o.transform.SetParent(parent,false);
            o.transform.localPosition=pos;o.transform.localScale=taille;o.GetComponent<Renderer>().sharedMaterial=mat;
            o.GetComponent<Collider>().enabled=false;
            return o;
        }
        static Material Mat(string id, string code) {
            Color teinte;
            if(!ColorUtility.TryParseHtmlString(code,out teinte))throw new Exception("Couleur "+code);
            var m=new Material(Shader.Find("Standard")){color=teinte};m.SetFloat("_Glossiness",.23f);
            AssetDatabase.CreateAsset(m,dossier+"/"+id+".mat");
            return m;
        }
        static string Creer(string id,out int contacts){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Quai.fbx");
            if(!prefab)throw new InvalidOperationException("Quai.fbx absent");
            dossier="Assets/Essai_"+id;
            if(Directory.Exists(dossier))throw new IOException("Ce dossier existe déjà.");
            AssetDatabase.CreateFolder("Assets","Essai_"+id);
            var quai=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var bois=Mat("Bois","#ae7443");
            foreach(var m in quai.GetComponentsInChildren<MeshRenderer>())m.sharedMaterial=bois;
            var rendus=quai.GetComponentsInChildren<MeshRenderer>();
            var limites=rendus[0].bounds;
            foreach(var m in rendus)limites.Encapsulate(m.bounds);
            if(Mathf.Abs(limites.size.x-4.02f)>.06f||Mathf.Abs(limites.size.z-12f)>.06f)throw new Exception("Vérifier les unités du modèle");
            foreach(var f in quai.GetComponentsInChildren<MeshFilter>())f.gameObject.AddComponent<MeshCollider>().sharedMesh=f.sharedMesh;
            Physics.SyncTransforms();contacts=0;
            for(int n=0;n<48;n++){
                RaycastHit hit;
                if(Physics.Raycast(new Vector3(.6f,3,-5.875f+.25f*n),Vector3.down,out hit,4.5f)&&Mathf.Abs(hit.point.y)<.01f)contacts++;
            }
            if(contacts!=48)throw new Exception("Vérifier la collision du quai");
            Objet(PrimitiveType.Cube,"Eau",new Vector3(0,-.91f,0),new Vector3(250,.12f,250),Mat("Eau","#138eac"));
            var joueur=new GameObject("Gabarit").transform;
            joueur.position=new Vector3(0,0,-3);
            var sombre=Mat("Cuir","#35273c");
            var peau=Mat("Visage","#cf8356");
            var haut=Mat("Veste","#c92715");
            var metal=Mat("Laiton","#d79536");
            foreach(int sens in new[]{-1,1}){
                Objet(PrimitiveType.Capsule,"Botte",new Vector3(.147f*sens,.41f,0),new Vector3(.255f,.41f,.29f),sombre,joueur);
                Objet(PrimitiveType.Capsule,"Manche",new Vector3(.348f*sens,1.03f,0),new Vector3(.19f,.315f,.20f),haut,joueur);
                Objet(PrimitiveType.Sphere,"Epaule",new Vector3(.326f*sens,1.277f,0),new Vector3(.28f,.23f,.29f),metal,joueur);
            }
            var veste=Objet(PrimitiveType.Capsule,"Veste",new Vector3(0,1f,0),new Vector3(.56f,.46f,.42f),haut,joueur);
            Objet(PrimitiveType.Sphere,"Tete",new Vector3(0,1.575f,0),new Vector3(.394f,.425f,.395f),peau,joueur);
            Objet(PrimitiveType.Sphere,"Coiffe",new Vector3(0,1.685f,-.05f),new Vector3(.408f,.271f,.401f),Mat("Cuivre","#b24921"),joueur);
            var cam=new GameObject("Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.fieldOfView=53;
            cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.29f,.73f,.97f);
            cam.transform.position=new Vector3(0,2.52f,-7.2f);cam.transform.LookAt(joueur.position+Vector3.up);
            var jour=new GameObject("Soleil").AddComponent<Light>();jour.type=LightType.Directional;jour.intensity=1.25f;
            jour.transform.rotation=Quaternion.Euler(50,125,0);jour.shadows=LightShadows.Soft;
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.54f,.57f,.62f);
            var jeu=joueur.gameObject.AddComponent<PortTest>();
            jeu.optique=cam;jeu.corps=joueur;jeu.veste=veste.GetComponent<Renderer>();
            jeu.caisse=Objet(PrimitiveType.Cube,"Caisse",Vector3.zero,Vector3.one*.74f,Mat("Caisse","#774021")).transform;
            jeu.apercu=Objet(PrimitiveType.Cube,"Emplacement",Vector3.zero,new Vector3(.81f,.05f,.81f),Mat("Apercu","#36f4cb")).transform;
            jeu.caisse.gameObject.SetActive(false);jeu.apercu.gameObject.SetActive(false);
            string sceneFile=dossier+"/Quai.unity";AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene,sceneFile))throw new Exception("Sauvegarde");
            var relu=EditorSceneManager.OpenScene(sceneFile,OpenSceneMode.Single);
            var controle=GameObject.Find("Gabarit").GetComponent<PortTest>();
            if(!relu.isLoaded||!controle||!controle.veste||!controle.optique||!controle.apercu||!controle.caisse||!controle.corps)throw new Exception("Relecture");
            return sceneFile;
        }
        static void Executer(bool produire, BuildTarget cible=BuildTarget.StandaloneWindows64,bool epreuve=false){
            string id=DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff",CultureInfo.InvariantCulture);
            string sortie=Path.Combine(basePath,"Sorties",id);
            Directory.CreateDirectory(sortie);
            try{
                if(Application.unityVersion!="6000.7.1f1")throw new Exception("Ouvrir avec Unity 6000.7.1f1");
                int contacts;
                string scene=Creer(id,out contacts);
                var resultat="Unity "+Application.unityVersion+"\nScène "+scene+"\nContacts "+contacts+" / 48\n";
                if(produire){
                    if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,cible)||EditorUserBuildSettings.activeBuildTarget!=cible)
                        throw new Exception("Module ou cible à vérifier : "+cible);
                    bool mac=cible==BuildTarget.StandaloneOSX;
                    PlayerSettings.companyName="AtelierLocal";
                    PlayerSettings.productName="AtelierDuPort";
                    PlayerSettings.defaultScreenWidth=1360;
                    PlayerSettings.defaultScreenHeight=765;
                    PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
                    PlayerSettings.resizableWindow=true;
                    PlayerSettings.runInBackground=false;
                    PlayerSettings.bundleVersion="0.2.22";
                    PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"local.atelier.quai.pilote");
                    if(mac)PlayerSettings.SetArchitecture(UnityEditor.Build.NamedBuildTarget.Standalone,1);
                    string dest=mac?"Mac/Le port des guildes.app":"PC/Quai.exe";
                    string livrable=Path.Combine(sortie,dest);
                    var opts=new BuildPlayerOptions{scenes=new[]{scene},locationPathName=livrable,target=cible,options=BuildOptions.None};
                    if(epreuve)opts.extraScriptingDefines=new[]{"PORT_ESSAI"};
                    var report=BuildPipeline.BuildPlayer(opts);
                    if(report.summary.result!=BuildResult.Succeeded||!(mac?Directory.Exists(livrable):File.Exists(livrable)))throw new Exception("Compilation à revoir "+cible);
                    resultat+="Exécutable "+dest+"\n";
                }
                File.WriteAllText(Path.Combine(sortie,"controle.txt"),resultat);
                Debug.Log(resultat);
                if(Application.isBatchMode)EditorApplication.Exit(0);
            }catch(Exception e){Debug.LogException(e);if(Application.isBatchMode)EditorApplication.Exit(2);else throw;}
        }
        [MenuItem("Port/Créer la scène de contrôle")]
        public static void Verifier(){
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            Executer(false);
        }
        public static void Epreuve(){if(!Application.isBatchMode)throw new Exception("Essai par le lanceur");Executer(true,BuildTarget.StandaloneOSX,true);}
        public static void EpreuveWindows(){if(!Application.isBatchMode)throw new Exception("Essai par le lanceur");Executer(true,BuildTarget.StandaloneWindows64,true);}
        public static void CompilerMac(){if(!Application.isBatchMode)throw new Exception("Utiliser le lanceur");Executer(true,BuildTarget.StandaloneOSX);}
        public static void CompilerWindows(){Compiler();}
        public static void Compiler(){if(!Application.isBatchMode)throw new Exception("Utiliser le lanceur");Executer(true);}
    }
}
