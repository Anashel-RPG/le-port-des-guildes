using System.Collections.Generic;
using UnityEngine;
namespace Port {
    // Language of the on-screen text. The table is Resources/Langues.txt, one column per language.
    // The French text in the code is the key. A missing entry is shown as written.
    internal static class Langue {
        internal static readonly string[] Codes={"en","fr","es","pt","de","ko","ja","zh"};
        internal static readonly string[] Noms={"English","Français","Español","Português","Deutsch","한국어","日本語","简体中文"};
        const string Cle="Langue";
        static readonly Dictionary<string,string> mots=new Dictionary<string,string>();
        static readonly Font[] polices=new Font[8];
        static int choix=-1;
        internal static int Choix{
            get{
                if(choix<0)Lire(Mathf.Max(0,System.Array.IndexOf(Codes,PlayerPrefs.GetString(Cle,"en"))));
                return choix;
            }
            set{
                if(value==choix)return;
                Lire(value);
                PlayerPrefs.SetString(Cle,Codes[value]);PlayerPrefs.Save();
            }
        }
        internal static bool Origine=>Codes[Choix]=="fr";
        static void Lire(int langue){
            choix=langue;mots.Clear();
            var table=Resources.Load<TextAsset>("Langues");
            if(!table)return;
            var lignes=table.text.Replace("\r","").Split('\n');
            int colonne=System.Array.IndexOf(lignes[0].Split('\t'),Codes[langue]);
            if(colonne<=0)return;
            for(int i=1;i<lignes.Length;i++){
                var c=lignes[i].Split('\t');
                if(c.Length>colonne&&c[colonne].Length>0)mots[c[0]]=c[colonne];
            }
        }
        internal static string T(string texte){
            _=Choix;
            return texte!=null&&mots.TryGetValue(texte,out var mot)?mot:texte;
        }
        // Painted text has one picture per language. French keeps the original.
        internal static Texture2D Image(string nom){
            var t=Origine?null:Resources.Load<Texture2D>("Langues/"+nom+"-"+Codes[Choix]);
            return t?t:Resources.Load<Texture2D>(nom);
        }
        // Korean, Japanese and Chinese need a system font that has their characters.
        internal static Font Police(int langue){
            string[] noms=Codes[langue]=="ko"?new[]{"Apple SD Gothic Neo","Malgun Gothic","Noto Sans CJK KR","Noto Sans KR"}:
                Codes[langue]=="ja"?new[]{"Hiragino Sans","Yu Gothic","Meiryo","Noto Sans CJK JP","Noto Sans JP"}:
                Codes[langue]=="zh"?new[]{"PingFang SC","Microsoft YaHei","Hiragino Sans GB","Noto Sans CJK SC","Noto Sans SC"}:null;
            if(noms==null)return null;
            return polices[langue]?polices[langue]:polices[langue]=Font.CreateDynamicFontFromOSFont(noms,32);
        }
    }
}
