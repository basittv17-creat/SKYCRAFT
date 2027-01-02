using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Only the selected pack is retained. The English originals supply all
        // identifiers, rewards, draw routines and semantic answer positions.
        Translation activeTranslation;
        string translationCode;

        Translation ForLanguage(string code)
        {
            if(code==translationCode) return activeTranslation;
            activeTranslation=code switch
            {
                "ar"=>new Translation(pack=>pack.Arabic()),
                "hi"=>new Translation(pack=>pack.Hindi()),
                "bn"=>new Translation(pack=>pack.Bengali()),
                "zh-Hans"=>new Translation(pack=>pack.Chinese()),
                "es"=>new Translation(pack=>pack.Spanish()),
                "fr"=>new Translation(pack=>pack.French()),
                "de"=>new Translation(pack=>pack.German()),
                "ru"=>new Translation(pack=>pack.Russian()),
                "pt-BR"=>new Translation(pack=>pack.PortugueseBrazil()),
                "ja"=>new Translation(pack=>pack.Japanese()),
                "ko"=>new Translation(pack=>pack.Korean()),
                "id"=>new Translation(pack=>pack.Indonesian()),
                "tr"=>new Translation(pack=>pack.Turkish()),
                "fa"=>new Translation(pack=>pack.Persian()),
                _=>null
            };
            translationCode=code;
            return activeTranslation;
        }

        Translation CurrentText=>ForLanguage(State.locale);
        string Say(string ur,string en)=>UrduPartsSelected?ur:CurrentText?.Word(en)??en;

        sealed partial class Translation
        {
            readonly Dictionary<string,string> words=new Dictionary<string,string>(1024);
            public readonly IReadOnlyDictionary<string,string> Names;
            public readonly string[] Functions,Zones,Sites,Demonstrations;
            public readonly string[,] Materials,Properties;
            public readonly Dictionary<string,LessonCard> Cards=new Dictionary<string,LessonCard>(EnglishCards);
            public readonly Dictionary<string,StudyNote> Notes=new Dictionary<string,StudyNote>(StudyNotes);

            public Translation(System.Action<Translation> populate)
            {
                populate(this);
                var names=new Dictionary<string,string>(Catalog.Parts.Count);
                foreach(var part in Catalog.Parts) names.Add(part.Key,Word(part.Value));
                Names=new ReadOnlyDictionary<string,string>(names);
                Functions=Translate(EnglishFunctions);
                Zones=Translate(EnglishZones);
                Sites=Translate(EnglishSites);
                Demonstrations=Translate(EnglishDemonstrations);
                Materials=Translate(EnglishMaterials);
                Properties=Translate(EnglishProperties);
            }

            public string Word(string original)=>original!=null && words.TryGetValue(original,out var local)
                && !string.IsNullOrWhiteSpace(local)?local:original;

            string[] Translate(string[] source)=>System.Array.ConvertAll(source,Word);

            string[,] Translate(string[,] source)
            {
                var result=new string[source.GetLength(0),source.GetLength(1)];
                for(int g=0;g<result.GetLength(0);g++)
                    for(int n=0;n<result.GetLength(1);n++) result[g,n]=Word(source[g,n]);
                return result;
            }

            void Lesson(string id,string prompt,string correct,string contrast,string reason,string hint,
                string misconception,string everyday)=>Lesson(id,prompt,correct,contrast,reason,hint,null,null,misconception,everyday);

            void Lesson(string id,string prompt,string correct,string contrast,string reason,string hint,
                string third,string fourth,string misconception,string everyday)
            {
                var source=EnglishCards[id];
                var set=source.Sorting;
                var sorting=set==null?null:new SortingSet(Translate(set.Targets),Translate(set.Tiles));
                Cards[id]=new LessonCard(source.Site,source.Second,prompt,correct,contrast,reason,hint,
                    third??source.Third,fourth??source.Fourth,source.Draw,source.IllustrateAnswers,sorting);
                Notes[id]=new StudyNote(misconception,everyday);
            }
        }
    }
}
