using UnityEditor;
using UnityEngine;

namespace Port {
    // La boutique regroupe la façade et la lanterne dans un seul maillage.
    // Découper la lanterne à l'import évite une copie lisible du FBX dans le jeu.
    sealed class FanalPrimeurs:AssetPostprocessor {
        public override uint GetVersion()=>1;

        void OnPostprocessModel(GameObject maison){
            if(assetPath!="Assets/Resources/Primeurs.fbx")return;
            var filtre=maison.GetComponent<MeshFilter>();
            if(!filtre||!filtre.sharedMesh)return;
            var m=filtre.sharedMesh;
            if(m.subMeshCount!=1)return;
            var pts=m.vertices;var uv=m.uv;var index=m.triangles;
            if(uv.Length!=pts.Length)return;

            // Coordonnées locales de la cage sous la potence. Conserver le bois et les ferrures voisines.
            bool DansFanal(int i){
                int famille=Mathf.RoundToInt(uv[i].x);
                if(famille!=3&&famille!=9)return false;
                var p=pts[i];
                return p.x> -2.43222f&&p.x< -1.94333f&&p.y>1.755f&&p.y<2.523f&&p.z>.63f&&p.z<1.08f;
            }
            int n=0,vitres=0;
            for(int j=0;j<index.Length;j+=3){
                if(DansFanal(index[j])&&DansFanal(index[j+1])&&DansFanal(index[j+2])){
                    if(Mathf.RoundToInt(uv[index[j]].x)==9)vitres++;
                    continue;
                }
                for(int k=0;k<3;k++)index[n++]=index[j+k];
            }
            // Une autre version de la façade garde sa propre lanterne.
            if(index.Length-n!=209*3||vitres!=20){
                context.LogImportWarning($"Primeurs : lanterne conservée ({(index.Length-n)/3} triangles, dont {vitres} de verre).");
                return;
            }
            m.SetTriangles(index,0,n,0,false);
            var crochet=new GameObject("Crochet du fanal").transform;
            crochet.SetParent(maison.transform,false);
            crochet.localPosition=new Vector3(-1.964f/.9f,2.558f,.854f);
        }
    }
}
