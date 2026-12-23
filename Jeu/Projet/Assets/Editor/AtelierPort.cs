using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Port {
    public static class AtelierPort {
        const string Source="Assets/Depart/Quai.unity";
        const string Cible="Assets/MonJeu/Atelier.unity";
        static void Require(bool val,string msg){ if(!val)throw new Exception(msg); }
        static PortTest Charger(string chemin){
            var scene=EditorSceneManager.OpenScene(chemin,OpenSceneMode.Single);
            var jeu=UnityEngine.Object.FindAnyObjectByType<PortTest>();
            Require(scene.IsValid()&&jeu!=null&&jeu.optique&&jeu.corps&&jeu.caisse&&jeu.apercu&&jeu.veste,"Controller references");
            return jeu;
        }
        [MenuItem("Atelier/New quay variant")]
        public static void Variante(){
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string chemin=AssetDatabase.GenerateUniqueAssetPath(Cible);
            Require(AssetDatabase.CopyAsset(Source,chemin),"Scene copy");
            var jeu=Charger(chemin);
            var profil=jeu.gameObject.AddComponent<ProfilAtelier>();
            Require(EditorSceneManager.SaveScene(jeu.gameObject.scene),"Saving the variant");
            Selection.activeGameObject=profil.gameObject;
            Debug.Log("Variant created in "+chemin);
        }
        public static void Preparer(){
            Require(Application.isBatchMode&&!File.Exists(Cible),"Create a fresh copy of the project");
            PlayerSettings.companyName="AtelierLocal";
            PlayerSettings.productName="AtelierDuPort";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"local.atelier.quai.pilote");
            Variante();
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Cible,true),new EditorBuildSettingsScene(Source,true)};
            AssetDatabase.SaveAssets();
            Verifier();
        }
        public static void Verifier(){
            Require(Application.isBatchMode,"Reserved for the local check in a closed copy.");
            var jeu=Charger(Cible);
            var profil=jeu.GetComponent<ProfilAtelier>();
            Require(profil!=null,"Profile expected");
            string initial=profil.Nom;int initiale=profil.Couleur;
            jeu.PreparerProfil();
            Require(Parure.Gemmes[0]==profil.Couleur&&Parure.Noms[1][0]==profil.Nom&&jeu.DistanceAtelier==profil.distanceCourse,"Reading the profile");
            Debug.Log("ATELIER profil="+profil.Nom+" #"+profil.Couleur.ToString("X6")+" course="+jeu.DistanceAtelier);
            profil.nomGemme="Essai";profil.pierre=new Color32(7,92,74,255);profil.distanceCourse=5;
            jeu.PreparerProfil();
            Require(jeu.DistanceAtelier==5&&Parure.Gemmes[0]==0x075c4a&&Parure.Noms[1][0]=="Essai","Changing the profile");
            jeu=Charger(Source);
            Require(jeu.GetComponent<ProfilAtelier>()==null,"Reference scene intact");
            jeu.PreparerProfil();
            Require(Parure.Gemmes[0]==0x12c9ca&&Parure.Noms[1][0]=="Turquoise"&&jeu.DistanceAtelier==3,"Return to the reference scene");
            Require(Resources.Load<TextAsset>("ReplisGarde")&&Resources.Load<TextAsset>("Replis"),"Precalculated shadows");
            var tenue=new Parure();
            for(int i=0;i<Parure.Nombre;i++){tenue.Lire(i); Require(tenue.Code==i,"Code "+i);}
            jeu=Charger(Cible);
            jeu.PreparerProfil();
            Require(jeu.GetComponent<ProfilAtelier>().Nom==Parure.Noms[1][0]&&Parure.Noms[1][0]==initial&&Parure.Gemmes[0]==initiale,"Reading back from disk");
            Debug.Log("ATELIER OK • two scenes • profile • reference • shadows • "+Parure.Nombre+" outfits");
        }
    }
}
