#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
namespace Port {
    public sealed partial class PortTest {
        [Serializable] private class DonneesImage{
            public string version,scene,nom,pierre,pose;
            public Vector3 position,rotation;
            public float champVertical;
            public int largeur,hauteur,graine;
        }
        public static void PhotoDeControle() {
            if (!Application.isBatchMode)throw new InvalidOperationException();
            string dossier=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Atelier/Essais",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+"-broche"));
            dossier=Environment.GetEnvironmentVariable("ATELIER_SORTIE")??dossier;
            foreach(string f in new[]{"temoin.jpg","temoin.json","variante.jpg","variante.json"})
                if(File.Exists(Path.Combine(dossier,f)))throw new IOException("Choisir un nouveau dossier");
            Directory.CreateDirectory(dossier);
            foreach(bool essai in new[]{false,true}){
                EditorSceneManager.OpenScene(essai?"Assets/MonJeu/Atelier.unity":"Assets/Depart/Quai.unity");
                var j=UnityEngine.Object.FindAnyObjectByType<PortTest>();
                j.PreparerProfil();
                UnityEngine.Random.InitState(125);
                j.ApercuTechnique(0);
                j.avantGarde.Personnaliser(j.parure);
                j.corps.position=new Vector3(0,0,-4.23f);
                j.corps.rotation=Quaternion.identity;
                var c=j.optique;
                var point=j.corps.position+new Vector3(0,1.245f,0);
                c.transform.position=point+new Vector3(.20f,.053f,1.49f);
                c.transform.LookAt(point);c.fieldOfView=29;c.aspect=16f/9;
                RenderTexture rt=RenderTexture.GetTemporary(1600,900,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
                var old=RenderTexture.active;
                try{
                    c.targetTexture=rt;
                    j.PreparerPortrait(c);c.Render();RenderTexture.active=rt;
                    var t=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);t.Apply();
                    File.WriteAllBytes(Path.Combine(dossier,essai?"variante.jpg":"temoin.jpg"),t.EncodeToJPG(96));
                    UnityEngine.Object.DestroyImmediate(t);
                    File.WriteAllText(Path.Combine(dossier,essai?"variante.json":"temoin.json"),JsonUtility.ToJson(new DonneesImage{
                        version=Application.unityVersion,scene=j.gameObject.scene.path,nom=Parure.Noms[1][0],
                        pierre=Parure.Gemmes[0].ToString("X6"),position=c.transform.position,rotation=c.transform.eulerAngles,champVertical=c.fieldOfView,
                        largeur=rt.width,hauteur=rt.height,graine=125,pose="ApercuTechnique(0)"
                    },true));
                    Debug.Log("ATELIER image "+Parure.Noms[1][0]+" "+dossier);
                }finally{c.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}
            }
        }
    }
}
#endif
