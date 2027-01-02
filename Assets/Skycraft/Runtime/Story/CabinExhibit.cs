using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        string CabinSite(string part)=>part switch {
            "H01"=>Say("مہر • شیشہ اور پولیمر لیب","Mehr · Glass & Polymer Lab"),
            "H06"=>Say("مہر • سپلائی کاؤنٹر","Mehr · Supply Depot"),
            _=>Say("مہر • کیبن ورکس","Mehr · Cabin Works")
        };

        string CabinObservation(string part)=>part switch {
            "H01"=>Say("دونوں کھڑکیوں کے پیچھے پہاڑ ہے۔ شفاف نمونے میں چوٹی صاف دکھائی دیتی ہے۔",
                "Both windows face the mountain. Only the clear sample reveals its peak."),
            "H02"=>Say("کپڑا خم دار نشست پر بیٹھتا ہے۔ اس کا کنارہ سنہری سانچے سے ملاؤ۔",
                "The fabric bends over the seat. Compare its edge with the gold mould."),
            "H03"=>Say("کھلونا نشست پر پٹے کا نشان دیکھو۔ دونوں لکیریں حفاظتی نشان تک جاتی ہیں۔",
                "Follow the bands on the toy seat. Both lead to the safety badge."),
            "H05"=>Say("تازہ ہوا کے تیر جالی سے کیبن کی طرف جاتے ہیں۔",
                "The fresh air arrows travel through the grille into the cabin."),
            _=>Say("نیلے صندوق کے چھوٹے لیبل کو اسی شکل والے خانے سے ملاؤ۔",
                "Follow the small label from the blue chest to the bin with the matching shape.")
        };

        string CabinQuestion(string part)=>part switch {
            "H01"=>Say("کس نمونے سے چوٹی نظر آتی ہے؟","Which sample reveals the peak?"),
            "H02"=>Say("کون سا نمونہ نشست پر مڑتا ہے؟","Which sample bends around the seat?"),
            "H03"=>Say("پٹے کے بیچ کون سا نشان ہے؟","What symbol appears between the bands?"),
            "H05"=>Say("ہوا کے تیر کہاں جاتے ہیں؟","Where do the airflow arrows lead?"),
            _=>Say("ننھے لیبل کا خانہ کون سا ہے؟","Which bin matches the small label?")
        };

        string CabinChoice(string part,bool correct)=>part switch {
            "H01"=>correct?Say("شفاف کھڑکی","Clear window"):Say("ڈھکی کھڑکی","Covered window"),
            "H02"=>correct?Say("کپڑا","Fabric"):Say("شیشہ","Glass"),
            "H03"=>correct?Say("درست کا نشان","Check mark"):Say("ستارہ","Star"),
            "H05"=>correct?Say("کیبن کے اندر","Into the cabin"):Say("کیبن سے باہر","Out of the cabin"),
            _=>correct?Say("ہیرا • چھوٹے لوازمات","Diamond · small supplies"):Say("مثلث • بڑی اشیا","Triangle · large items")
        };

        static void DrawCabin(string part,float t,Vector2 origin,float scale)
        {
            Vector2 P(float x,float y)=>origin+new Vector2(x,y)*scale;
            void Line(float x,float y,float u,float v,Paint ink,float width=.2f)=>
                MapInk.Line(P(x,y),P(u,v),Mathf.Max(1,width*scale),ink);
            void Box(float x,float y,float w,float h,Paint ink)
            {
                var rect=new Rect(P(x,y),new Vector2(w,h)*scale);
                Fill(rect,ink);
                MapInk.Frame(rect);
            }
            float f=Mathf.SmoothStep(0,1,t);
            if(part=="H01")
            {
                for(int i=0;i<2;i++)
                {
                    float x=i==0?-5:5;
                    Box(x-3.5f,-3,7,6,Paint.Sky);
                    Line(x-3,2,x,-2,Paint.Pine,.48f);
                    Line(x,-2,x+3,2,Paint.Pine,.48f);
                    Line(x-.75f,-1,x,-2,Paint.Snow,.45f);
                    Line(x,-2,x+.75f,-1,Paint.Snow,.45f);
                    float cover=(i==0?1-f:1)*5.8f;
                    if(cover>0) Fill(new Rect(P(x-3.4f,-2.9f),new Vector2(6.8f,cover)*scale),Paint.Slate);
                    Line(x-3,-2,x-2,-2.6f,Paint.Cream);
                }
                return;
            }
            if(part=="H02")
            {
                Line(-4,-3,-2,2,Paint.Gold,.5f);
                Line(-2,2,5,2,Paint.Gold,.5f);
                Line(-1,2,-1,3.6f,Paint.Slate,.6f);
                Line(4,2,4,3.6f,Paint.Slate,.6f);
                float y=Mathf.Lerp(-3.4f,1.6f,f);
                Line(-3.6f,-3.4f,-1.7f,y,Paint.Sea,.55f);
                Line(-1.7f,y,5,y,Paint.Sea,.55f);
                for(int i=0;i<6;i++) Line(i-1,y-.3f,i-.6f,y-.3f,Paint.Cream,.12f);
                return;
            }
            if(part=="H03")
            {
                Box(-3,-4,6,8,Paint.Slate);
                for(int side=-1;side<=1;side+=2)
                    Line(side*2.5f,-3,side*Mathf.Lerp(2.5f,0,f),Mathf.Lerp(-3,1,f),Paint.Sky,.58f);
                if(t>=.75f)
                {
                    Box(-1,0,2,2,Paint.Pine);
                    Line(-.6f,1,-.15f,1.5f,Paint.Snow);
                    Line(-.15f,1.5f,.65f,.5f,Paint.Snow);
                }
                return;
            }
            if(part=="H05")
            {
                Box(-4,-3.6f,13,7.2f,Paint.Slate);
                for(int i=-3;i<=3;i++) Line(-5,i,-3,i,Paint.Cream);
                for(int row=-1;row<=1;row++)
                {
                    float x=-7+14*f,y=row*(1.1f+f);
                    Line(x-2,y,x,y,Paint.Sky,.28f);
                    Line(x-.7f,y-.55f,x,y,Paint.Snow);
                    Line(x-.7f,y+.55f,x,y,Paint.Snow);
                }
                return;
            }
            void Diamond(float x,float y,float radius,Paint ink)
            {
                Line(x-radius,y,x,y-radius,ink);
                Line(x,y-radius,x+radius,y,ink);
                Line(x+radius,y,x,y+radius,ink);
                Line(x,y+radius,x-radius,y,ink);
            }
            Box(-9,0,5,3.5f,Paint.Sky);
            Line(-9,1,-4,1,Paint.Ink);
            Box(0,0,4,3.5f,Paint.Sea);
            Box(5,0,5,3.5f,Paint.Slate);
            Diamond(2,1.8f,1.2f,Paint.Cream);
            Line(6.3f,2.8f,7.5f,.6f,Paint.Cream);
            Line(7.5f,.6f,8.7f,2.8f,Paint.Cream);
            Line(8.7f,2.8f,6.3f,2.8f,Paint.Cream);
            Diamond(Mathf.Lerp(-6.5f,2,f),1.8f-5*Mathf.Sin(f*Mathf.PI),.6f,Paint.Gold);
        }
    }
}
