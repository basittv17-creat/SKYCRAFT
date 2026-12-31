#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
using System.Threading;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        int nativeBusy, accepted = -1, unavailable;
        AndroidJavaObject dialogue;
        Click action, confirm;

        sealed class Click : AndroidJavaProxy
        {
            readonly System.Action<int> clicked;
            public Click(System.Action<int> handler) : base("android.content.DialogInterface$OnClickListener")
                => clicked = handler;
            [UnityEngine.Scripting.Preserve]
            public void onClick(AndroidJavaObject dialog, int index) => clicked(index);
        }

        static string Isolate(string value) => "\u2068" + value + "\u2069";
        static bool RightToLeft(string code) => code == "ar" || code == "fa" || code == "ur-PK";

        bool NativePicker()
        {
            int picked = Interlocked.Exchange(ref accepted,-1);
            if (picked >= 0)
            {
                choice = picked;
                string old = State.locale;
                State.locale = Codes[picked];
                if (Save()) { choosing = false; Caption(Names[choice],2f); return true; }
                State.locale = old;
                unavailable = 1;
            }
            if (Volatile.Read(ref unavailable) != 0) return false;
            if (Interlocked.CompareExchange(ref nativeBusy,1,0) != 0) return true;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                int selected = choice;
                activity.Call("runOnUiThread",new AndroidJavaRunnable(() =>
                {
                    try
                    {
                        var labels = new string[Names.Length];
                        for (int i=0;i<labels.Length;i++)
                            labels[i] = Isolate(Names[i]) + "  ·  " + Isolate(Codes[i]);
                        using var builder = new AndroidJavaObject("android.app.AlertDialog$Builder",activity);
                        action = new Click(i =>
                        {
                            if (i < 0 || i >= Codes.Length) return;
                            selected = i;
                            using var button = dialogue.Call<AndroidJavaObject>("getButton",-1);
                            button.Call("setText", TextFor("continue", Codes[i]));
                            button.Call("setTextDirection", RightToLeft(Codes[i]) ? 4 : 3);
                        });
                        confirm = new Click(_ =>
                        {
                            Interlocked.Exchange(ref accepted,selected);
                            Volatile.Write(ref nativeBusy,0);
                        });
                        builder.Call<AndroidJavaObject>("setTitle","SKYCRAFT · Language").Dispose();
                        builder.Call<AndroidJavaObject>("setCancelable",false).Dispose();
                        builder.Call<AndroidJavaObject>("setSingleChoiceItems",(object)labels,selected,action).Dispose();
                        builder.Call<AndroidJavaObject>("setPositiveButton",TextFor("continue",Codes[selected]),confirm).Dispose();
                        dialogue?.Dispose();
                        dialogue = builder.Call<AndroidJavaObject>("show");
                    }
                    catch (System.Exception) { Volatile.Write(ref unavailable,1); }
                    finally { activity.Dispose(); }
                }));
            }
            catch (System.Exception) { Volatile.Write(ref unavailable,1); }
            return unavailable == 0;
        }
    }
}
#endif
