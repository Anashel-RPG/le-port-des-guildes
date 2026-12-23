using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
namespace Port {
    // Construit une copie jouable en ligne de commande. Voir Outils/atelier.py construire.
    public static class Livrer {
        static string Lire(string cle){
            var v=Environment.GetEnvironmentVariable(cle);
            if(string.IsNullOrEmpty(v))throw new Exception("Missing setting "+cle);
            return v;
        }
        public static void Jeu(){
            if(!Application.isBatchMode)throw new Exception("Run this through Outils/atelier.py construire");
            try{
                string scene=Lire("ATELIER_SCENE"),sortie=Lire("ATELIER_JEU"),nom=Lire("ATELIER_NOM");
                bool mac=Lire("ATELIER_CIBLE")=="mac";
                var cible=mac?BuildTarget.StandaloneOSX:BuildTarget.StandaloneWindows64;
                if(!File.Exists(scene))throw new Exception("Scene not found: "+scene);
                if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,cible))throw new Exception("Build module missing for "+cible);
                var std=NamedBuildTarget.Standalone;
                PlayerSettings.productName=nom;
                PlayerSettings.defaultIsNativeResolution=true;
                PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;PlayerSettings.resizableWindow=true;
                PlayerSettings.SetApplicationIdentifier(std,"local.atelier.port");
                // Le chemin du dossier, et donc le nom du compte, reste hors du jeu
                PlayerSettings.SetAdditionalCompilerArguments(std,new[]{"-pathmap:\""+Directory.GetCurrentDirectory()+"\"=."});
                if(mac)EditorUserBuildSettings.SetPlatformSettings("Standalone","OSXUniversal","Architecture","x64ARM64");
                var icone=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Editor/Icone.png");
                if(icone){
                    var tailles=PlayerSettings.GetIconSizes(std,IconKind.Application);
                    var icones=new Texture2D[tailles.Length];
                    for(int i=0;i<icones.Length;i++)icones[i]=icone;
                    PlayerSettings.SetIcons(std,icones,IconKind.Application);
                }
                var r=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{scene},locationPathName=sortie,target=cible,targetGroup=BuildTargetGroup.Standalone,options=BuildOptions.None});
                if(r.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed for "+cible);
                Debug.Log("ATELIER JEU OK");
                EditorApplication.Exit(0);
            }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(2);}
        }
    }
}
