namespace Skycraft
{
    public sealed partial class SkySession
    {
        // Keep catalogue IDs and map coordinates stable across language changes.
        string PersonName(string id)=>WorldLabel(Catalog.People[id]);
        string RideName(string id)=>WorldLabel(Catalog.Vehicles[id]);
        string RegionGuide(int index)=>WorldLabel(Interests[index]);

        string WorldLabel(string title)=>Say(title switch
        {
            "Ayaan"=>"ایان","Zara"=>"زارا","Ustad Rahim"=>"استاد رحیم","Mehr"=>"مہر",
            "Bilal"=>"بلال","Dr Hina"=>"ڈاکٹر حنا","Sameer"=>"سمیر",
            "Bicycle"=>"سائیکل","Buggy"=>"بگی","Boat"=>"کشتی","Ferry"=>"فیری",
            "Van"=>"وین","Train"=>"ریل","Bus"=>"بس","Pickup"=>"پک اپ",
            "Shuttle"=>"شٹل","Club plane"=>"کلب کا جہاز","Personal plane"=>"اپنا جہاز",
            "Workshop"=>"ورکشاپ","Cedar bridge"=>"دیودار کا پل","Village"=>"گاؤں",
            "Airfield"=>"ہوائی میدان","Science fair"=>"سائنس میلہ","Desk"=>"میز",
            "Bench"=>"کام کی میز","Rack"=>"ریک","Pier"=>"گھاٹ","Warehouse"=>"گودام",
            "Market"=>"بازار","Farm"=>"کھیت","Station"=>"اسٹیشن","Mirror bridge"=>"آئینے والا پل",
            "Observatory"=>"رصد گاہ","West track"=>"مغربی راستہ","South turn"=>"جنوبی موڑ",
            "East track"=>"مشرقی راستہ","Boathouse"=>"کشتی گھر","Rock arch"=>"چٹانی محراب",
            "Jetty"=>"کشتی کا گھاٹ","Lighthouse"=>"روشنی کا مینار","Ice"=>"برف",
            "Fjord club"=>"شمالی خلیج کا کلب",
            "A–D · Workshop · Metal · Wind · Wheels"=>"A–D · ورکشاپ · دھات · ہوا · پہیے",
            "E–H · Museum · Circuits · Avionics · Cabin"=>"E–H · میوزیم · سرکٹ · ہوائی آلات · کیبن",
            "Rail · Farm · Baskets"=>"ریل · کھیت · ٹوکریاں",
            "Buggy park · Stars"=>"بگی پارک · ستارے",
            "Boat · Buoys · Reefs"=>"کشتی · تیرتے نشان · مرجانی چٹانیں",
            "Lighthouse · Ice · Aurora"=>"روشنی کا مینار · برف · شمالی روشنیاں",
            _=>title
        },title);
    }
}
