using UnityEngine;
using System.Collections.Generic;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        static bool RightToLeft(string code) => code=="ar" || code=="fa" || code=="ur-PK";
        readonly Dictionary<string,bool> scriptSupport=new Dictionary<string,bool>();
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass typeEngine;
        AndroidJavaClass TextEngine => typeEngine ??= new AndroidJavaClass("skycraft.com.SkyText");
#endif
        bool Readable(int index)
        {
            if(index<0 || index>=Codes.Length) return false;
            string code=Codes[index];
            if(scriptSupport.TryGetValue(code,out bool supported)) return supported;
            supported=true;
#if UNITY_ANDROID && !UNITY_EDITOR
            string sample=Names[index]+TextFor("continue",code)+(code switch
            {
                "ur-PK"=>"پچڈڑژگںھہےٹکی۰۱۲۳۴۵۶۷۸۹",
                "hi"=>"अआइईउऊऋएऐओऔकखगघचछजझटठडढणतथदधनपफबभमयरलवशषसह",
                "ar"=>"أإآؤئيةى٠١٢٣٤٥٦٧٨٩",
                "fa"=>"پچژگکی۰۱۲۳۴۵۶۷۸۹",
                "bn"=>"অআইঈউঊঋএঐওঔকখগঘঙচছজঝটঠডঢণতথদধনপফবভমযরলশষসহ০১২৩৪৫৬৭৮৯",
                "es"=>"¿¡áéíóúüñÁÉÍÓÚÜÑ",
                "pt-BR"=>"áàâãéêíóôõúüçÁÀÂÃÉÊÍÓÔÕÚÜÇ",
                "fr"=>"éèêëàâäùûüôöîïçÉÈÊËÀÂÄÙÛÜÔÖÎÏÇœŒæÆ",
                "de"=>"äöüßÄÖÜẞ",
                "ru"=>"АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя",
                "ja"=>"あいうえおアイウエオ飛行機操縦翼日誌方向部品",
                "ko"=>"가나다라마바사아자차카타파하비행기날개조종학습",
                "id"=>"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz",
                "tr"=>"ÇĞİÖŞÜçğıöşüâîû",
                "zh-Hans"=>"飞行员机翼控制舱导航仪表零件制造装配记录路线图",
                _=>""
            });
            try { supported=TextEngine.CallStatic<bool>("readable",code,sample); }
            catch(AndroidJavaException) { supported=code=="en"; }
#endif
            scriptSupport.Add(code,supported);
            return supported;
        }

        // Cache just the coverage channel. The platform does shaping and line layout.
        readonly Dictionary<(string,string,int,int),Texture2D> labels=new Dictionary<(string,string,int,int),Texture2D>();
        // Evict only the least recently used labels. Refreshing a distance
        // readout should not discard an entire journal page on every tick.
        readonly LinkedList<(string,string,int,int)> labelOrder=new LinkedList<(string,string,int,int)>();
        readonly Dictionary<(string,string,int,int),LinkedListNode<(string,string,int,int)>> labelNodes=
            new Dictionary<(string,string,int,int),LinkedListNode<(string,string,int,int)>>();
        int glyphBytes;
        void ClearText()
        {
            foreach(var texture in labels.Values) Destroy(texture);
            labels.Clear();
            labelNodes.Clear();
            labelOrder.Clear();
            glyphBytes=0;
#if UNITY_ANDROID && !UNITY_EDITOR
            typeEngine?.Dispose();
            typeEngine=null;
#endif
        }

        Texture2D Glyphs(string value,string code,int size,int width)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            width=Mathf.Clamp(width,32,2048);
            size=Mathf.Clamp(size,12,96);
            var key=(value,code,size,width);
            if(labels.TryGetValue(key,out var existing))
            {
                var node=labelNodes[key];
                if(node!=labelOrder.First)
                {
                    labelOrder.Remove(node);
                    labelOrder.AddFirst(node);
                }
                return existing;
            }
            try
            {
                int[] data=TextEngine.CallStatic<int[]>("label",value,code,size,width,RightToLeft(code));
                if(data==null || data.Length<3) return null;
                int w=data[0],h=data[1];
                var alpha=new byte[w*h];
                for(int y=0;y<h;y++)
                    for(int x=0;x<w;x++)
                        alpha[(h-y-1)*w+x]=(byte)((uint)data[2+y*w+x]>>24);
                int budget=TextBudget;
                while(labelOrder.Count>0 && (glyphBytes+alpha.Length>budget || labels.Count>=128))
                {
                    var last=labelOrder.Last.Value;
                    var stale=labels[last];
                    glyphBytes-=stale.width*stale.height;
                    labelOrder.RemoveLast();
                    labelNodes.Remove(last);
                    labels.Remove(last);
                    Destroy(stale);
                }
                var result=new Texture2D(w,h,TextureFormat.Alpha8,false);
                result.wrapMode=TextureWrapMode.Clamp;
                result.LoadRawTextureData(alpha);
                result.Apply(false,true);
                labels.Add(key,result);
                labelNodes.Add(key,labelOrder.AddFirst(key));
                glyphBytes+=alpha.Length;
                return result;
            }
            catch(AndroidJavaException) { return null; }
#endif
            return null;
        }

        bool LanguageButton(string text,string code,GUIStyle style,float width,float height)
        {
            var ink=Glyphs(RightToLeft(code)?IsolateRuns(text):text,code,style.fontSize,(int)width-24);
            if(ink) height=Mathf.Max(height,ink.height+12);
            var rect=GUILayoutUtility.GetRect(width,height,GUILayout.Width(width),GUILayout.Height(height));
            bool hit=GUI.Button(rect,ink?"":text,style);
            if(ink && Event.current.type==EventType.Repaint)
                GUI.DrawTexture(new Rect(rect.center.x-ink.width*.5f,rect.center.y-ink.height*.5f,
                    ink.width,ink.height),ink);
            return hit;
        }
    }
}
