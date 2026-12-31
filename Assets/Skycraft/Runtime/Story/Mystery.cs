using UnityEngine;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        readonly string[] evidence={"Sameer's receipt","Half kite","Port record","Second receipt",
            "Save the paper!","Kite photograph","Locker 3","Blue chest"};
        int GroupCount(int i,System.Collections.Generic.List<string> list)
        {
            int n=0;
            foreach(string id in list) if(id.Length==3 && id[0]=='A'+i) n++;
            return n;
        }
        void Mystery(GUIStyle s)
        {
            int count=0;
            for(int i=0;i<8;i++)
                if(GroupCount(i,State.received)==6)
                {
                    count++;
                    GUILayout.Label(((char)('A'+i))+" · "+evidence[i],s);
                }
            if(State.pageRecovered)
            {
                GUILayout.Label(Say("سمیر نے بھیگا صفحہ بچایا تھا۔ پشت پر تین دائرے ہیں۔","Sameer rescued the wet page. Three rings are drawn on its back."),s);
                return;
            }
            if(count!=8) return;
            if(State.region!="W2") { GUILayout.Label("→ W2",s); return; }
            GUILayout.Label(Say("سمیر: رسید والا صندوق کھولو۔","Sameer: Match the chest to the receipt."),s);
            foreach(string chest in new[]{"Bird •••","Wing ••","Wing •••"})
                if(GUILayout.Button(chest,s))
                {
                    if(chest=="Wing •••") RecordChange(()=>State.pageRecovered=true);
                    else Caption("Mehr → Wing •••",3);
                    return;
                }
        }
    }
}