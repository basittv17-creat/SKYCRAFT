using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        // The case lives outside every district. Its single camera draws only the
        // exhibit layer. No prefabs, captured images or saved render targets.
        const int DisplayLayer = 30;
        GameObject display;
        Transform turntable, exhibit, movingPart;
        Camera displayCamera;
        RenderTexture displayTarget;
        Mesh displaySphere, displayBlock, displayDisc;
        Paints displayPaint;
        string displayId;
        bool installedView, wasFitted, lightCase;
        bool compareBefore, displayFitted, caseZoom;
        Transform studySet;
        int displaySlot;

        // Preview switches never change the saved rack or fitted IDs.
        void SetFitPreview(bool before)
        {
            compareBefore=before;
            exhibit.gameObject.SetActive(!before);
            snapTime=before ? -10 : Time.unscaledTime;
        }
        int lastDisplayFrame, caseChangedFrame, caseHandle;
        void EndCaseDrag()
        {
            if(caseHandle!=0 && Event.current!=null && GUIUtility.hotControl==caseHandle) GUIUtility.hotControl=0;
            caseHandle=0;
        }
        float elevation = 12;
        Vector3 restingPoint;
        Quaternion restingRotation;
        float snapTime = -10;

        void ReleaseCase()
        {
            EndCaseDrag();
            if (displayCamera) displayCamera.targetTexture = null;
            if (display) { display.SetActive(false); Destroy(display); }
            if (displayTarget) { displayTarget.Release(); Destroy(displayTarget); }
            if (displaySphere) Destroy(displaySphere);
            if (displayDisc) Destroy(displayDisc);
            if (displayBlock) Destroy(displayBlock);
            displayPaint?.Dispose();
            displayPaint = null;
            display = null;
            displayId = null;
            movingPart = null;
        }

        Transform DisplayNode(Transform parent, string title, Vector3 point)
        {
            var node = new GameObject(title) { layer = DisplayLayer }.transform;
            node.SetParent(parent, false);
            node.localPosition = point;
            return node;
        }

        Transform Solid(Transform parent, Mesh mesh, Paint paint, Vector3 point, Vector3 scale)
        {
            var t = DisplayNode(parent, paint.ToString(), point);
            t.localScale = scale;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = displayPaint.Shared(paint);
            return t;
        }

        Transform Bar(Transform t, Paint p, float x,float y,float z,float w,float h,float d, float angle=0)
        {
            var b = Solid(t,displayBlock,p,new Vector3(x,y,z),new Vector3(w,h,d));
            b.localRotation = Quaternion.Euler(0,0,angle);
            return b;
        }

        Transform Ellipsoid(Transform t, Paint p, float x,float y,float z,float w,float h,float d) =>
            Solid(t,displaySphere,p,new Vector3(x,y,z),new Vector3(w,h,d));

        Transform Disc(Transform t, Paint p, float x,float y,float z,float radius,float depth)
        {
            var d = Solid(t,displayDisc,p,new Vector3(x,y,z),new Vector3(radius,depth,radius));
            d.localRotation = Quaternion.Euler(90,0,0);
            return d;
        }

        void CreateCase()
        {
            lightCase = SystemInfo.systemMemorySize <= 2048;
            display = new GameObject("Club gallery") { layer = DisplayLayer };
            display.transform.SetParent(transform,false);
            display.transform.localPosition = Vector3.down * 400;
            var eye = DisplayNode(display.transform,"Case camera",Vector3.back*5);
            displayCamera = eye.gameObject.AddComponent<Camera>();
            displayCamera.clearFlags = CameraClearFlags.SolidColor;
            displayCamera.backgroundColor = Paints.Tint(Paint.Ink);
            displayCamera.cullingMask = 1 << DisplayLayer;
            displayCamera.allowHDR = displayCamera.allowMSAA = false;
            displayCamera.orthographic = true;
            displayCamera.orthographicSize = 1.65f;
            displayCamera.nearClipPlane = .1f;
            displayCamera.farClipPlane = 9;
            displayCamera.depth = -10;
            int side = lightCase ? 256 : 512;
            displayTarget = new RenderTexture(side,side,16,RenderTextureFormat.ARGB32);
            displayCamera.targetTexture = displayTarget;
            displayPaint = new Paints();
            displayBlock = Cube();
            displaySphere = Surfaces.Oval(Vector3.one,lightCase?8:20);
            displayDisc = Surfaces.Revolve("Medallion",lightCase?10:24,3,t=>
                new Vector2(t==0 || t==1 ? 0 : 1,t<.5f?-.5f:.5f));
            turntable = DisplayNode(display.transform,"Turntable",Vector3.zero);
            Ellipsoid(turntable,Paint.Slate,0,-1.25f,0,1.18f,.025f,.84f);
        }

        void UpdateCase()
        {
            if (!display) return;
            if (Time.frameCount-lastDisplayFrame>2 || !InWorld || !journal || (!storeOpen && inspectionPage!=InspectionPage.Study))
            {
                ReleaseCase();
                return;
            }
            bool close=caseZoom && wasFitted;
            displayCamera.orthographicSize=close?.67f:1.65f;
            if(studySet) studySet.localPosition=close?-restingPoint:Vector3.zero;
            turntable.localRotation = Quaternion.Euler(elevation,modelTurn,0);
            bool still = Option("reduce");
            if (wasFitted && !compareBefore)
            {
                float t = still ? 1 : Mathf.SmoothStep(0,1,(Time.unscaledTime-snapTime)*2);
                exhibit.localPosition = restingPoint + Vector3.down*(1-t)*.45f;
            }
            if (movingPart)
            {
                float phase = still || wasFitted ? 0 : Time.unscaledTime*2.4f;
                AnimateSample(displayId,phase);
            }
        }

        void ShowPart(string id, GUIStyle style)
        {
            bool fitted = State.fitted.Contains(id);
            if (!display) CreateCase();
            lastDisplayFrame = Time.frameCount;
            bool changed=displayId!=id || displaySlot!=Slot;
            if(changed || displayFitted!=fitted)
            {
                installedView=fitted;
                compareBefore=false;
                if(changed)
                {
                    modelTurn=id switch { "A03"=>70, "A04"=>55, _=>24 };
                    elevation=id=="A05"?35:12;
                    snapTime=-10;
                }
                displaySlot=Slot;
                displayFitted=fitted;
            }
            if (changed || wasFitted!=(installedView && fitted))
            {
                if (exhibit) { exhibit.parent.gameObject.SetActive(false); Destroy(exhibit.parent.gameObject); }
                EndCaseDrag();
                caseChangedFrame=Time.frameCount;
                displayId=id;
                wasFitted=installedView && fitted;
                if(id=="B01" || id=="B02" || id=="B03") { modelTurn=180; elevation=52; }
                if(id=="B06") { modelTurn=12; elevation=-8; }
                if(id=="B05") { modelTurn=160; elevation=45; }
                if(id=="B04") { modelTurn=wasFitted?180:42; elevation=wasFitted?54:28; }
                if(id=="C01") { modelTurn=158; elevation=42; }
                if(id=="C02") { modelTurn=146; elevation=34; }
                if(id=="C03") { modelTurn=76; elevation=10; }
                if(id=="C04") { modelTurn=116; elevation=19; }
                if(id=="C05") { modelTurn=168; elevation=39; }
                if(id=="C06") { modelTurn=159; elevation=29; }
                if(id=="D02") { modelTurn=wasFitted?44:10; elevation=1; }
                if(id=="D03") { modelTurn=wasFitted?42:59; elevation=5; }
                if(id=="D04") { modelTurn=wasFitted?66:22; elevation=wasFitted?0:12; }
                if(id=="D05") { modelTurn=wasFitted?67:28; elevation=wasFitted?-3:13; }
                if(id=="D06") { modelTurn=wasFitted?47:34; elevation=wasFitted?9:32; }
                if(id=="E01") { modelTurn=wasFitted?27:32; elevation=13; }
                if(id=="E02") { modelTurn=wasFitted?40:17; elevation=10; }
                if(id=="E03") { modelTurn=wasFitted?53:42; elevation=21; }
                if(id=="E04") { modelTurn=wasFitted?54:52; elevation=15; }
                if(id=="E05") { modelTurn=wasFitted?18:22; elevation=wasFitted?-17:16; }
                if(id=="E06") { modelTurn=wasFitted?21:33; elevation=wasFitted?-10:16; }
                if(id=="F01") { modelTurn=wasFitted?32:25; elevation=wasFitted?-25:24; }
                if(id=="F02") { modelTurn=wasFitted?69:21; elevation=14; }
                if(id=="F03") { modelTurn=wasFitted?-67:12; elevation=9; }
                if(id=="F04") { modelTurn=wasFitted?73:18; elevation=wasFitted?-7:19; }
                if(id=="F05") { modelTurn=wasFitted?-78:25; elevation=wasFitted?-9:13; }
                if(id=="F06") { modelTurn=wasFitted?-98:14; elevation=6; }
                if(id=="G01") { modelTurn=wasFitted?152:23; elevation=wasFitted?21:16; }
                if(id=="G02") { modelTurn=wasFitted?160:29; elevation=wasFitted?26:17; }
                if(id=="G03") { modelTurn=wasFitted?73:22; elevation=wasFitted?38:9; }
                if(id=="G04") { modelTurn=wasFitted?-142:19; elevation=wasFitted?37:12; }
                if(id=="G05") { modelTurn=wasFitted?163:12; elevation=wasFitted?26:8; }
                if(id=="G06") { modelTurn=wasFitted?158:17; elevation=wasFitted?27:11; }
                if(id=="H01") { modelTurn=wasFitted?25:14; elevation=wasFitted?26:6; }
                if(id=="H02") { modelTurn=wasFitted?34:39; elevation=wasFitted?17:23; }
                if(id=="H03") { modelTurn=wasFitted?18:24; elevation=wasFitted?14:6; }
                if(id=="H04") { modelTurn=wasFitted?16:17; elevation=wasFitted?36:12; }
                if(id=="H05") { modelTurn=wasFitted?92:24; elevation=13; }
                if(id=="H06") { modelTurn=wasFitted?73:26; elevation=wasFitted?4:13; }
                if(id=="A06") modelTurn=wasFitted?70:24;
                caseZoom=false;
                var set=studySet=DisplayNode(turntable,"Study",Vector3.zero);
                exhibit=DisplayNode(set,id,Vector3.zero);
                movingPart=null;
                Sculpt(id,exhibit);
                if(movingPart) restingRotation=movingPart.localRotation;
                if(wasFitted)
                {
                    Trainer(set);
                    PlacePart(id);
                }
                restingPoint=exhibit.localPosition;
                compareBefore=false;
            }
            float side=Mathf.Clamp(Screen.safeArea.height*.44f,128,440);
            Rect r=GUILayoutUtility.GetRect(side,side,GUILayout.ExpandWidth(true));
            var e=Event.current;
            int handle=GUIUtility.GetControlID(FocusType.Passive,r);
            if(caseHandle!=0 && caseHandle!=handle) EndCaseDrag();
            if(e.type==EventType.MouseDown && e.button==0 && GUIUtility.hotControl==0 && r.Contains(e.mousePosition))
            {
                caseHandle=handle;
                GUIUtility.hotControl=handle;
                e.Use();
            }
            if(caseHandle==handle && GUIUtility.hotControl==handle)
            {
                if(e.type==EventType.MouseDrag)
                {
                    modelTurn-=e.delta.x*180/side;
                    elevation=Mathf.Clamp(elevation+e.delta.y*140/side,-65,65);
                    e.Use();
                }
                if(e.rawType==EventType.MouseUp) { EndCaseDrag(); e.Use(); }
                else if(e.type==EventType.Ignore) EndCaseDrag();
            }
            if(e.type==EventType.Repaint)
            {
                Fill(r,Paint.Ink);
                if(Time.frameCount!=caseChangedFrame) GUI.DrawTexture(r,displayTarget,ScaleMode.ScaleToFit,false);
                MapInk.Frame(r);
            }
            GUILayout.BeginHorizontal();
            if(ActionButton("↶",style)) modelTurn-=30;
            if(ActionButton("◎",style)) { modelTurn=0; elevation=0; }
            if(ActionButton("↷",style)) modelTurn+=30;
            GUILayout.EndHorizontal();
            if(!fitted) return;
            if(wasFitted)
            {
                if(ActionButton(caseZoom?Say("پورا جہاز","Whole aircraft"):Say("قریب سے دیکھیں","Close view"),style))
                    caseZoom=!caseZoom;
                Readout(id+" · "+(compareBefore?Say("نصب کرنے سے پہلے","Before fitting"):
                    Say("نصب کرنے کے بعد","After fitting")),style);
                GUILayout.BeginHorizontal();
                if(ActionButton(Say("پہلے","Before"),style)) SetFitPreview(true);
                if(ActionButton(Say("بعد میں","After"),style)) SetFitPreview(false);
                GUILayout.EndHorizontal();
            }
            if(ActionButton(wasFitted?Say("صرف پرزہ","Part only"):Say("جہاز پر دیکھیں","View on aircraft"),style))
            {
                installedView=!wasFitted;
                snapTime=-10;
            }
        }

        void Trainer(Transform t)
        {
            bool cockpit=displayId[0]=='G' || displayId=="H01" || displayId=="H02" || displayId=="H03";
            if(cockpit || displayId=="A05")
            {
                // Keep the cabin open in both previews so the deck is visible.
                Ellipsoid(t,Paint.Cream,0,0,-.86f,.22f,.23f,.34f);
                Ellipsoid(t,Paint.Cream,0,0,.86f,.2f,.2f,.34f);
                for(int side=-1;side<=1;side+=2)
                    Bar(t,Paint.Cream,side*.21f,-.16f,0,.04f,.05f,1.44f);
            }
            else Ellipsoid(t,Paint.Cream,0,0,0,.26f,.28f,1.2f);
            if(cockpit)
            {
                if(displayId=="H03")
                {
                    Bar(t,Paint.Slate,0,.083f,.087f,.397f,.393f,.082f);
                    Bar(t,Paint.Cream,0,-.036f,-.056f,.411f,.081f,.313f);
                }
                if(displayId=="H01") Bar(t,Paint.Cream,0,.047f,-.555f,.47f,.147f,.287f);
                Bar(t,Paint.Slate,0,-.171f,0,.42f,.052f,1.21f);
                for(int side=-1;side<=1;side+=2)
                    Ellipsoid(t,Paint.Sky,.86f*side,.36f,-.15f,.58f,.055f,.34f);
            }
            else
            {
                Ellipsoid(t,Paint.Sea,0,.16f,-.26f,.23f,.22f,.44f);
                Ellipsoid(t,Paint.Sky,0,.36f,-.15f,1.44f,.055f,.34f);
            }
            if(displayId!="C01") Ellipsoid(t,Paint.Sky,0,.08f,.94f,.56f,.055f,.2f);
            if(displayId!="C03") Ellipsoid(t,Paint.Cream,0,.25f,1,.045f,.35f,.24f);
            if(displayId=="D04" || displayId=="D06")
            {
                Bar(t,Paint.Sea,0,-.313f,-.82f,.08f,.34f,.08f);
                for(int side=-1;side<=1;side+=2)
                    Bar(t,Paint.Sky,side*.068f,-.56f,-.82f,.042f,.24f,.045f,side*13);
            }
            if(displayId=="D05")
            {
                var hub=DisplayNode(t,"Brake carrier",new Vector3(.357f,-.71f,.04f));
                hub.localRotation=Quaternion.Euler(0,90,0);
                Disc(hub,Paint.Slate,0,0,0,.166f,.096f);
                Disc(hub,Paint.Sky,0,0,0,.05f,.15f);
            }
            if(displayId=="D06")
                for(int i=-1;i<=1;i++)
                {
                    var rim=DisplayNode(t,"Exposed rim",i==0?new Vector3(0,-.66f,-.82f):
                        new Vector3(.357f*i,-.71f,.04f));
                    rim.localRotation=Quaternion.Euler(0,90,0);
                    Disc(rim,Paint.Cream,0,0,0,i==0?.084f:.102f,.086f);
                    Disc(rim,Paint.Sea,0,0,0,.045f,.12f);
                }
            if(displayId=="D03" || displayId=="D05" || displayId=="D06")
                for(int side=-1;side<=1;side+=2)
                    Bar(t,Paint.Sea,side*.247f,-.46f,.04f,.065f,.56f,.07f,side*24);
            // B06 supplies both braces so the before view must leave them out.
            if(displayId=="B06") return;
            for(int i=-1;i<=1;i+=2)
                Bar(t,Paint.Slate,.56f*i,.12f,-.18f,.045f,.84f,.05f,-55*i);
        }
    }
}
