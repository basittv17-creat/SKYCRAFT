using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        void ReflectionGame()
        {
            Readout(Say("پانی میں پل کا الٹا عکس مکمل کریں۔","Complete the bridge reflected in the water."));
            var r=GUILayoutUtility.GetRect(120,TouchHeight*2,GUILayout.ExpandWidth(true));
            float span=Mathf.Min(r.width*.26f,r.height*.81f);
            float left=r.center.x-1.5f*span;
            Fill(new Rect(left,r.center.y,span*3,r.height*.49f),Paint.Sea);
            MapInk.Line(new Vector2(left,r.center.y),new Vector2(left+span*3,r.center.y),2,Paint.Snow);
            void Arch(int j,float y,float sign)
            {
                Vector2 Point(float u)
                {
                    float h=.11f+.39f*Mathf.Sin((j+u)*Mathf.PI/3);
                    return new Vector2(left+(j+u)*span,y+sign*h*span);
                }
                for(int k=1;k<=8;k++) MapInk.Line(Point((k-1)/8f),Point(k/8f),4,Paint.Gold);
                var mid=Point(.5f);
                MapInk.Line(mid,new Vector2(mid.x,y),3,Paint.Cream);
            }
            for(int j=0;j<3;j++)
            {
                Arch(j,r.center.y,-1);
                if(j<stage) Arch(j,r.center.y,1);
            }
            MapInk.Frame(new Rect(left+stage*span,r.center.y,span,r.height*.48f));
            Readout(Say("عکس میں اگلا حصہ کس طرف جاتا ہے؟","Which way does the next reflected span go?"));
            GUILayout.BeginHorizontal();
            for(int j=0;j<3;j++)
            {
                int piece=(j+2)%3;
                if(!ActionButton(piece==0?"╲":piece==1?"∪":"╱")) continue;
                if(piece!=stage) Caption(Say("اوپر اور نیچے بدلتے ہیں، دائیں بائیں نہیں۔","Water swaps up and down. Left stays left."),3);
                else if(stage==2) Award();
                else stage++;
                break;
            }
            GUILayout.EndHorizontal();
        }

        void Baskets()
        {
            Readout(Say("صرف دو اسٹاپ میں پھول اور چائے پہنچائیں۔","Deliver flowers and tea in just two stops."));
            Readout(stage==0?Say("کھیت • دونوں ٹوکریاں ایک ساتھ لیں۔","Farm · Take both baskets together."):
                Say("پھول اور چائے • اسٹیشن پہنچائیں۔","Flowers and tea · Deliver to the station."));
            if((walker.transform.position-flags[stage]).sqrMagnitude>7)
            {
                if(ActionButton("◎ "+TextFor("map"))) Pin(flags[stage]);
                return;
            }
            if(stage==1)
            {
                if(ActionButton("2/2 · "+Say("دونوں اتاریں","Unload both"))) Award();
                return;
            }
            for(int i=0;i<3;i++)
            {
                string load=i==0?Say("پھول","Flowers"):i==1?Say("چائے","Tea"):Say("پھول اور چائے","Flowers + tea");
                if(!ActionButton(load)) continue;
                if(i==2) stage=1;
                else Caption(Say("دوسرا چکر تیسرا اسٹاپ بن جائے گا۔","A second pickup would need a third stop."),3);
                return;
            }
        }
    }
}
