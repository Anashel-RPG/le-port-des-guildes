using UnityEditor;
namespace Port {
    sealed class TexturesPort:AssetPostprocessor {
        void OnPreprocessTexture(){
            if(assetPath=="Assets/Resources/Matieres.jpg"||assetPath=="Assets/Resources/Facade.jpg"){
                var map=(TextureImporter)assetImporter;
                map.sRGBTexture=true;map.mipmapEnabled=true;map.anisoLevel=8;
                map.npotScale=TextureImporterNPOTScale.None;map.maxTextureSize=2048;
                map.textureCompression=TextureImporterCompression.CompressedHQ;
                map.filterMode=UnityEngine.FilterMode.Trilinear;map.wrapMode=UnityEngine.TextureWrapMode.Clamp;
                return;
            }
            bool relief=assetPath=="Assets/Resources/Relief.png";
            if(!relief&&assetPath!="Assets/Resources/Paves.png")return;
            var t=(TextureImporter)assetImporter;
            t.sRGBTexture=!relief;
            t.mipmapEnabled=true;t.anisoLevel=8;
            t.wrapMode=UnityEngine.TextureWrapMode.Repeat;
            t.filterMode=UnityEngine.FilterMode.Trilinear;
            t.textureCompression=TextureImporterCompression.CompressedHQ;
        }
    }
}
