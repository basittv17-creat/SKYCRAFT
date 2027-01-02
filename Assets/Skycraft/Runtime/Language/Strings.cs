using System;
using System.Globalization;
using System.Collections.Generic;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        static readonly Dictionary<string,string[]> Words = new Dictionary<string,string[]>
        {
            ["language"] = new [] { "زبان","Language" },
            ["map"] = new [] { "نقشہ", "Map" },
            ["list"] = new [] { "فہرست", "List" },
            ["clearPin"] = new [] { "نشان ہٹائیں", "Clear pin" },
            ["placePin"] = new [] { "نشان لگانے کے لیے نقشہ چھوئیں", "Tap map to pin" },
            ["mirror"] = new [] { "بٹنوں کی جگہ بدلیں", "Swap controls" },
            ["tap"] = new [] { "زمین چھو کر چلیں", "Tap to walk" },
            ["reduce"] = new [] { "کم حرکت", "Reduce motion" },
            ["continue"] = new [] { "جاری رکھیں","Continue","متابعة","जारी रखें","চালিয়ে যান",
                "继续","Continuar","Continuar","Continuer","Weiter","Продолжить","続ける","계속",
                "Lanjutkan","Devam","ادامه" },
            ["profile"] = new [] { "پروفائل","Profile","ملف","प्रोफ़ाइल","প্রোফাইল","档案","Perfil",
                "Perfil","Profil","Profil","Профиль","プロフィール","프로필","Profil","Profil","نمایه" },
            ["save.newer"] = new [] { "یہ سیو نئے ورژن کی ہے۔", "This save needs a newer version." },
            ["save.unreadable"] = new [] { "محفوظ ریکارڈ نہیں پڑھ سکے۔", "Unable to read this profile." },
            ["save.space"] = new [] { "جگہ کم ہے۔ تبدیلی محفوظ نہیں ہوئی۔ جگہ خالی کرکے دوبارہ کوشش کریں۔",
                "Not enough storage. The change was not saved. Free some space and retry." },
            ["save.write"] = new [] { "محفوظ نہیں ہوا۔ جگہ خالی کرکے دوبارہ کوشش کریں۔",
                "Could not save. Free some space and retry." },
            ["roam"] = new [] { "آزاد سفر","Free roam","تجول حر","मुक्त यात्रा","মুক্ত ভ্রমণ","自由探索",
                "Exploración libre","Explorar","Exploration libre","Freies Spiel","Свободный режим",
                "自由探索","자유 탐험","Jelajah bebas","Serbest dolaşım","گشت آزاد" },
            ["story"] = new [] { "کہانی","Story","القصة","कहानी","গল্প","故事","Historia","História",
                "Histoire","Geschichte","История","物語","스토리","Cerita","Hikâye","داستان" }
        };

        public string TextFor(string key, string language = null)
        {
            if (string.IsNullOrEmpty(key)) key="save.write";
            if (!Words.TryGetValue(key, out var row)) return key.Replace('.', ' ');
            int i = Array.IndexOf(Codes, language ?? State.locale);
            if(i>=0 && i<row.Length && !string.IsNullOrWhiteSpace(row[i])) return row[i];
            return ForLanguage(language??State.locale)?.Word(row[1])??row[1];
        }

        public string Number(long value)
        {
            CultureInfo culture;
            try { culture = CultureInfo.GetCultureInfo(State.locale ?? "en"); }
            catch (CultureNotFoundException) { culture = CultureInfo.InvariantCulture; }
            string digits = value.ToString("N0",culture);
            string alphabet = State.locale switch
            {
                "ar" => "٠١٢٣٤٥٦٧٨٩",
                "fa" or "ur-PK" => "۰۱۲۳۴۵۶۷۸۹",
                "bn" => "০১২৩৪৫৬৭৮৯",
                _ => null
            };
            if (alphabet == null) return digits;
            var chars = digits.ToCharArray();
            for (int k=0;k<chars.Length;k++)
                if (chars[k] >= '0' && chars[k] <= '9') chars[k] = alphabet[chars[k]-'0'];
            return new string(chars);
        }
    }
}
