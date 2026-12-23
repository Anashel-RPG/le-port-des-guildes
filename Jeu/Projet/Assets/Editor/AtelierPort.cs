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
            Require(scene.IsValid()&&jeu!=null&&jeu.optique&&jeu.corps&&jeu.caisse&&jeu.apercu&&jeu.veste,"Références du contrôleur");
            return jeu;
        }
        [MenuItem("Atelier/Nouvelle variante du quai")]
        public static void Variante(){
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string chemin=AssetDatabase.GenerateUniqueAssetPath(Cible);
            Require(AssetDatabase.CopyAsset(Source,chemin),"Duplication de scène");
            var jeu=Charger(chemin);
            var profil=jeu.gameObject.AddComponent<ProfilAtelier>();
            Require(EditorSceneManager.SaveScene(jeu.gameObject.scene),"Sauvegarde de variante");
            Selection.activeGameObject=profil.gameObject;
            Debug.Log("Variante créée dans "+chemin);
        }
        public static void Preparer(){
            Require(Application.isBatchMode&&!File.Exists(Cible),"Créer une copie vierge de l’atelier");
            PlayerSettings.companyName="AtelierLocal";
            PlayerSettings.productName="AtelierDuPort";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"local.atelier.quai.pilote");
            Variante();
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Cible,true),new EditorBuildSettingsScene(Source,true)};
            AssetDatabase.SaveAssets();
            Verifier();
        }
        public static void Verifier(){
            Require(Application.isBatchMode,"Réservé au contrôle local dans une copie fermée.");
            var jeu=Charger(Cible);
            var profil=jeu.GetComponent<ProfilAtelier>();
            Require(profil!=null,"Profil attendu");
            string initial=profil.Nom;int initiale=profil.Couleur;
            jeu.PreparerProfil();
            Require(Parure.Gemmes[0]==profil.Couleur&&Parure.Noms[1][0]==profil.Nom&&jeu.DistanceAtelier==profil.distanceCourse,"Lecture du profil");
            Debug.Log("ATELIER profil="+profil.Nom+" #"+profil.Couleur.ToString("X6")+" course="+jeu.DistanceAtelier);
            profil.nomGemme="Essai";profil.pierre=new Color32(7,92,74,255);profil.distanceCourse=5;
            jeu.PreparerProfil();
            Require(jeu.DistanceAtelier==5&&Parure.Gemmes[0]==0x075c4a&&Parure.Noms[1][0]=="Essai","Modification du profil");
            jeu=Charger(Source);
            Require(jeu.GetComponent<ProfilAtelier>()==null,"Intégrité du témoin");
            jeu.PreparerProfil();
            Require(Parure.Gemmes[0]==0x12c9ca&&Parure.Noms[1][0]=="Turquoise"&&jeu.DistanceAtelier==3,"Retour au témoin");
            Require(Resources.Load<TextAsset>("ReplisGarde")&&Resources.Load<TextAsset>("Replis"),"Ombres précalculées");
            var tenue=new Parure();
            for(int i=0;i<Parure.Nombre;i++){tenue.Lire(i); Require(tenue.Code==i,"Code "+i);}
            jeu=Charger(Cible);
            jeu.PreparerProfil();
            Require(jeu.GetComponent<ProfilAtelier>().Nom==Parure.Noms[1][0]&&Parure.Noms[1][0]==initial&&Parure.Gemmes[0]==initiale,"Relecture depuis disque");
            Debug.Log("ATELIER OK • deux scènes • profil • témoin • ombres • "+Parure.Nombre+" tenues");
        }
    }
}
