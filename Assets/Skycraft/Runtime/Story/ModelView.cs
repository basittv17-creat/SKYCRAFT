using UnityEngine;
using Skycraft.Art;
namespace Skycraft
{
    public sealed partial class SkySession
    {
        float modelTurn=24;
        void InspectModel(string id,GUIStyle style)
        {
            ShowPart(id,style);
            Readout(id+" · "+Functions[IndexOfPart(id)],style);
        }

        void WorkshopShape(string id,Transform root)
        {
            void Draw(Vector3 a,Vector3 b,Paint paint)
            {
                Vector3 span=b-a;
                var stroke=Solid(root,displayBlock,paint,(a+b)*.5f,new Vector3(.055f,.055f,span.magnitude));
                stroke.localRotation=Quaternion.FromToRotation(Vector3.forward,span);
            }
            int segments=lightCase?10:18;
            void Beam(float x,float y,float z,float a,float b,float c) =>
                Bar(root,Paint.Sky,x,y,z,a,b,c);
            void Dial(float x,float y,float radius)
            {
                Disc(root,Paint.Ink,x,y,-.18f,radius,.08f);
                Line3(x,y,-.23f,x+radius*.55f,y+radius*.53f,-.23f);
            }
            void Line3(float x,float y,float z,float a,float b,float c) =>
                Draw(new Vector3(x,y,z),new Vector3(a,b,c),Paint.Gold);
            void Frame(float x,float y,float a,float b)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    Beam(x+i*a/2,y,0,.055f,b,.11f);
                    Beam(x,y+i*b/2,0,a,.055f,.11f);
                }
            }
            void Ring(float x,float y,float z,float a,float b)
            {
                Vector3 last=new Vector3(x+a,y,z);
                for(int i=1;i<=segments;i++)
                {
                    float t=2*Mathf.PI*i/segments;
                    Vector3 v=new Vector3(x+a*Mathf.Cos(t),y+b*Mathf.Sin(t),z);
                    Draw(last,v,Paint.Gold);
                    last=v;
                }
            }
            switch(id)
            {
                case "A01":
                {
                    // Keep the end hoops and centre hoop in the lightweight view.
                    for(int j=-2;j<=2;j+=lightCase?2:1)
                        Ring(0,0,j*.55f,.6f,.5f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Beam(side*.6f,0,0,.065f,.065f,2.26f);
                        Beam(0,side*.5f,0,.08f,.065f,2.26f);
                        if(!lightCase)
                            for(int j=-2;j<=2;j++)
                                Bar(root,Paint.Copper,side*.6f,0,j*.55f,.095f,.1f,.095f);
                    }
                    if(!wasFitted)
                    {
                        movingPart=DisplayNode(root,"Toy load",Vector3.zero);
                        Bar(movingPart,Paint.Snow,0,.64f,0,.45f,.21f,.58f);
                        Bar(movingPart,Paint.Copper,0,.75f,0,.46f,.04f,.14f);
                        Ellipsoid(root,Paint.Slate,0,-.56f,0,.54f,.018f,1.13f);
                    }
                    break;
                }
                case "A02":
                {
                    // Crosswise partitions with a raised rim and a horizontal stiffener.
                    for(int section=-1;section<=1;section++)
                    {
                        var panel=DisplayNode(root,"Bulkhead",new Vector3(0,0,section*.58f));
                        Disc(panel,Paint.Gold,0,0,0,.82f,.09f);
                        for(int face=-1;face<=1;face+=2)
                        {
                            Disc(panel,Paint.Sea,0,0,face*.05f,.73f,.025f);
                            Bar(panel,Paint.Snow,0,-.22f,face*.075f,1.38f,.075f,.035f);
                            if(!lightCase)
                                for(int side=-1;side<=1;side+=2)
                                    Disc(panel,Paint.Ink,side*.32f,.2f,face*.067f,.15f,.014f);
                        }
                        if(section==-1 && !wasFitted) movingPart=panel;
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.88f,0,.66f,.016f,.96f);
                    break;
                }
                case "A03":
                {
                    // Show one rack of folded rails up close and both sides on the trainer.
                    for(int side=wasFitted?-1:1;side<=1;side+=2)
                    for(int row=0;row<4;row++)
                    {
                        float y=(1.5f-row)*.36f;
                        float x=wasFitted?side*(Mathf.Abs(y)>.4f ? .78f : 1f):0;
                        float length=row%2==0?2.28f:1.3f;
                        var rail=DisplayNode(root,"Stringer",new Vector3(x,y,0));
                        Bar(rail,Paint.Gold,0,0,0,.07f,.16f,length);
                        Bar(rail,Paint.Sky,side*.06f,-.07f,0,.18f,.04f,length);
                        if(!lightCase)
                            for(int end=-1;end<=1;end+=2)
                                Bar(rail,Paint.Copper,side*.045f,0,end*(length*.5f-.09f),.03f,.07f,.08f);
                        if(!wasFitted && row==3) movingPart=rail;
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.8f,0,.28f,.018f,1.13f);
                    break;
                }
                case "A04":
                {
                    // Each removable skin spans a quarter of the toy fuselage.
                    int facets=lightCase?3:7;
                    float step=90f/facets;
                    float width=1.6f*Mathf.Tan(step*Mathf.Deg2Rad*.5f);
                    for(int quarter=0;quarter<4;quarter++)
                    {
                        var skin=DisplayNode(root,"Outer panel",Vector3.zero);
                        if(quarter==0 && !wasFitted) movingPart=skin;
                        for(int strip=0;strip<facets;strip++)
                        {
                            float angle=quarter*90-45+(strip+.5f)*step;
                            float x=Mathf.Cos(angle*Mathf.Deg2Rad);
                            float y=Mathf.Sin(angle*Mathf.Deg2Rad);
                            Bar(skin,quarter==0?Paint.Sky:Paint.Sea,.8f*x,.8f*y,0,
                                .045f,width,1.84f,angle);
                            if(strip==0)
                                Bar(skin,Paint.Gold,.83f*x,.83f*y,0,.025f,.045f,1.84f,angle);
                            if(!lightCase)
                                for(int end=-1;end<=1;end+=2)
                                    Bar(skin,Paint.Snow,.83f*x,.83f*y,end*.84f,.02f,width,.04f,angle);
                        }
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.9f,0,.78f,.018f,.96f);
                    break;
                }
                case "A05":
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        Bar(root,Paint.Sea,side*.66f,-.15f,0,.1f,.16f,2.18f);
                        Bar(root,Paint.Sky,side*.38f,0,0,.74f,.08f,2.16f);
                        if(!lightCase)
                            for(int end=-1;end<=1;end+=2)
                                Bar(root,Paint.Snow,side*.66f,.045f,end*.95f,.07f,.015f,.07f);
                    }
                    for(int i=-1;i<=1;i++)
                        Bar(root,Paint.Gold,0,-.064f,i*.88f,1.52f,.055f,.11f);
                    if(!wasFitted)
                    {
                        Ellipsoid(root,Paint.Slate,0,-.26f,0,.82f,.018f,1.12f);
                        movingPart=DisplayNode(root,"Training cargo",Vector3.zero);
                        Bar(movingPart,Paint.Copper,-.38f,.24f,0,.46f,.4f,.66f);
                        Bar(movingPart,Paint.Cream,.38f,.24f,-.22f,.46f,.4f,.44f);
                        Bar(movingPart,Paint.Gold,.38f,.24f,.16f,.46f,.4f,.22f);
                    }
                    break;
                }
                case "A06":
                {
                    void Surround(Transform parent,float w,float h,Paint color)
                    {
                        for(int side=-1;side<=1;side+=2)
                        {
                            Bar(parent,color,side*w/2,0,0,.085f,h+.08f,.12f);
                            Bar(parent,color,0,side*h/2,0,w,.085f,.12f);
                            if(!lightCase)
                                for(int corner=-1;corner<=1;corner+=2)
                                    Bar(parent,Paint.Snow,side*w/2,corner*h/2,-.065f,.1f,.1f,.025f);
                        }
                    }
                    var door=DisplayNode(root,"Door surround",new Vector3(-.54f,0,0));
                    Surround(door,.88f,1.76f,Paint.Gold);
                    var window=DisplayNode(root,"Window surround",new Vector3(.59f,.36f,0));
                    Surround(window,.92f,.72f,Paint.Sky);
                    if(!wasFitted)
                    {
                        movingPart=door;
                        Ellipsoid(root,Paint.Slate,0,-.99f,0,1.08f,.02f,.28f);
                        var guide=DisplayNode(root,"Opening",new Vector3(-.54f,0,.14f));
                        Surround(guide,.88f,1.76f,Paint.Sea);
                    }
                    break;
                }
                case "B01":
                case "B02":
                {
                    // The trainer points along -Z. Its pilot's left is local +X.
                    float spanSign=id=="B01"?1f:-1f;
                    var carrier=DisplayNode(root,id=="B01"?"Left carrier":"Right carrier",Vector3.zero);
                    Bar(carrier,Paint.Slate,-1.04f*spanSign,0,0,.14f,.21f,1.04f);
                    for(int edge=-1;edge<=1;edge+=2)
                        Bar(carrier,Paint.Gold,0,0,edge*.36f,2.12f,.12f,.085f);
                    int bays=lightCase?3:6;
                    for(int rib=0;rib<=bays;rib++)
                    {
                        float u=(float)rib/bays;
                        Bar(carrier,Paint.Sky,spanSign*(-1+2*u),0,0,.075f,.09f,1.04f-.27f*u);
                    }
                    Bar(carrier,Paint.Copper,1.08f*spanSign,0,0,.13f,.15f,.8f);
                    if(!lightCase)
                        Bar(carrier,Paint.Snow,1.08f*spanSign,.08f,0,.14f,.022f,.16f);
                    // One band near the body, two near the tip, on either side.
                    for(int band=0;band<3;band++)
                    {
                        float along=band==0?-.68f:band==1 ? .62f : .79f;
                        Bar(carrier,Paint.Cream,spanSign*along,.07f,0,.08f,.035f,.82f);
                    }
                    if(!wasFitted)
                    {
                        movingPart=carrier;
                        Ellipsoid(root,Paint.Slate,0,-.29f,0,1.12f,.02f,.51f);
                    }
                    break;
                }
                case "B03":
                {
                    for(int row=0;row<2;row++)
                    {
                        float z=row==0?-.38f:.38f;
                        float length=row==0?2.6f:2.24f;
                        Paint cap=row==0?Paint.Gold:Paint.Sky;
                        Bar(root,Paint.Sea,0,0,z,length,.32f,.06f);
                        for(int side=-1;side<=1;side+=2)
                            Bar(root,cap,0,side*.17f,z,length,.05f,.23f);
                        if(!lightCase)
                            for(int i=-2;i<=2;i++)
                                Bar(root,Paint.Cream,i*.44f,0,z,.036f,.30f,.12f);
                    }
                    if(!wasFitted)
                    {
                        Ellipsoid(root,Paint.Slate,0,-.31f,0,1.29f,.018f,.57f);
                        movingPart=DisplayNode(root,"Span pointer",Vector3.zero);
                        for(int side=-1;side<=1;side+=2)
                            Bar(movingPart,Paint.Snow,side*.08f,.38f,-.38f,.055f,.25f,.07f,-side*40);
                    }
                    break;
                }
                case "B04":
                {
                    int steps=lightCase?5:10;
                    for(int rib=0;rib<3;rib++)
                    {
                        float x=(rib-1)*.77f;
                        float chord=1.94f-rib*.37f;
                        Vector3 Profile(float u,float side)
                        {
                            float curve=Mathf.Sqrt(u)*(1-u);
                            return new Vector3(x,chord*curve*side,chord*(u-.5f));
                        }
                        for(int i=0;i<steps;i++)
                        {
                            float a=(float)i/steps,b=(float)(i+1)/steps;
                            Draw(Profile(a,.36f),Profile(b,.36f),Paint.Gold);
                            Draw(Profile(a,-.12f),Profile(b,-.12f),Paint.Sky);
                        }
                        if(!lightCase)
                            Draw(Profile(.34f,.36f),Profile(.34f,-.12f),Paint.Cream);
                    }
                    if(!wasFitted)
                    {
                        Ellipsoid(root,Paint.Slate,0,-.2f,0,1.08f,.016f,.95f);
                        movingPart=DisplayNode(root,"Rib size marker",Vector3.zero);
                        for(int side=-1;side<=1;side+=2)
                            Bar(movingPart,Paint.Snow,side*.08f,.52f,0,.05f,.24f,.06f,-side*40);
                    }
                    break;
                }
                case "B05":
                {
                    int strips=lightCase?5:12;
                    movingPart=DisplayNode(root,"Center skin panel",Vector3.zero);
                    for(int panel=-1;panel<=1;panel++)
                    {
                        float chord=1.64f-.22f*panel;
                        Vector3 Edge(float u)=>new Vector3(panel*.8f,.34f*SkinArch(u),chord*(u-.5f));
                        for(int i=0;i<strips;i++)
                        {
                            Vector3 a=Edge((float)i/strips),b=Edge((i+1f)/strips);
                            var tile=Solid(panel==0?movingPart:root,displayBlock,
                                panel==0?Paint.Gold:Paint.Cream,(a+b)*.5f,
                                new Vector3(.785f,.046f,(b-a).magnitude+.012f));
                            tile.localRotation=Quaternion.FromToRotation(Vector3.forward,b-a);
                        }
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.11f,0,1.22f,.015f,.94f);
                    break;
                }
                case "B06":
                {
                    movingPart=DisplayNode(root,"Paired wing braces",Vector3.zero);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Vector3 lower=new Vector3(side*.3f,-.3f,0);
                        Vector3 upper=new Vector3(side*1.18f,.29f,0);
                        Vector3 axis=upper-lower;
                        var brace=DisplayNode(movingPart,"Strut",(lower+upper)*.5f);
                        brace.localRotation=Quaternion.FromToRotation(Vector3.right,axis);
                        Bar(brace,Paint.Gold,0,0,0,axis.magnitude,.085f,.12f);
                        foreach(Vector3 end in new[]{lower,upper})
                        {
                            Disc(movingPart,Paint.Sea,end.x,end.y,0,.09f,.15f);
                            if(!lightCase)
                            {
                                Disc(movingPart,Paint.Snow,end.x,end.y,-.08f,.04f,.02f);
                                Disc(movingPart,Paint.Snow,end.x,end.y,.08f,.04f,.02f);
                            }
                        }
                        if(!lightCase) Bar(brace,Paint.Cream,0,0,0,.16f,.1f,.14f);
                        if(!wasFitted)
                            Ellipsoid(root,Paint.Slate,side*.74f,-.51f,0,.54f,.018f,.13f);
                    }
                    break;
                }
                case "C01":
                {
                    movingPart=DisplayNode(root,"Level tailplane",Vector3.zero);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Ellipsoid(movingPart,Paint.Gold,.6f*side,0,0,.73f,.084f,.42f);
                        Bar(movingPart,Paint.Sea,side*1.07f,0,0,.1f,.126f,.57f);
                        if(!lightCase) Bar(movingPart,Paint.Snow,.94f*side,0,0,.04f,.16f,.67f);
                    }
                    Bar(movingPart,Paint.Cream,0,0,0,.29f,.17f,.82f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.34f,0,1.28f,.025f,.4f);
                    break;
                }
                case "C02":
                {
                    movingPart=DisplayNode(root,"Elevator hinge",Vector3.zero);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Bar(movingPart,Paint.Gold,side*.66f,0,.22f,1.08f,.1f,.44f);
                        Ellipsoid(movingPart,Paint.Cream,side*1.2f,0,.22f,.11f,.05f,.22f);
                        if(!lightCase) Bar(movingPart,Paint.Sea,side*.73f,.001f,.38f,.38f,.115f,.12f);
                        if(!wasFitted) Ellipsoid(root,Paint.Sky,side*.6f,0,-.39f,.7f,.09f,.39f);
                    }
                    Bar(root,Paint.Slate,0,0,0,2.49f,.08f,.08f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.4f,-.1f,1.26f,.02f,.57f);
                    break;
                }
                case "C03":
                {
                    movingPart=DisplayNode(root,"Swept upright fin",Vector3.zero);
                    int strips=lightCase?5:13;
                    for(int i=0;i<strips;i++)
                    {
                        float v=(i+.5f)/strips;
                        Bar(movingPart,i==strips-1?Paint.Sea:Paint.Gold,0,2*v-1,-.18f+.59f*v,
                            .2f-.08f*v,2.03f/strips,1.7f-1.18f*v);
                    }
                    Bar(movingPart,Paint.Cream,0,-1,-.16f,.31f,.12f,1.8f);
                    if(!lightCase) Bar(movingPart,Paint.Cream,0,.52f,.34f,.16f,.1f,.63f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-1.1f,-.16f,.38f,.025f,.94f);
                    break;
                }
                case "C04":
                {
                    movingPart=DisplayNode(root,"Rudder pivot",Vector3.zero);
                    Bar(movingPart,Paint.Gold,0,0,.3f,.15f,1.94f,.59f);
                    Ellipsoid(movingPart,Paint.Sea,0,0,.59f,.075f,.96f,.12f);
                    for(int i=-1;i<=1;i++)
                    {
                        Bar(root,Paint.Cream,0,i*.76f,0,.22f,.16f,.25f);
                        if(!lightCase) Bar(movingPart,Paint.Snow,0,i*.76f,.34f,.16f,.075f,.41f);
                    }
                    if(!wasFitted)
                    {
                        Bar(root,Paint.Sky,0,0,-.32f,.14f,2.05f,.55f);
                        Ellipsoid(root,Paint.Slate,0,-1.08f,0,.4f,.015f,.76f);
                    }
                    break;
                }
                case "C05":
                {
                    movingPart=DisplayNode(root,"Differential hinges",Vector3.zero);
                    for(int i=0;i<2;i++)
                    {
                        int side=2*i-1;
                        var flap=DisplayNode(movingPart,"Outboard panel",new Vector3(.96f*side,0,0));
                        Bar(flap,Paint.Gold,0,0,.16f,.89f,.072f,.32f);
                        Bar(flap,Paint.Sea,.34f*side,0,.16f,.11f,.08f,.32f);
                        if(!lightCase)
                            for(int pin=-1;pin<=1;pin+=2) Bar(flap,Paint.Cream,.26f*pin,0,0,.09f,.1f,.12f);
                        if(!wasFitted) Ellipsoid(root,Paint.Sky,.91f*side,0,-.33f,.55f,.07f,.37f);
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.31f,0,1.39f,.017f,.5f);
                    break;
                }
                case "C06":
                {
                    movingPart=DisplayNode(root,"Paired inboard flaps",Vector3.zero);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Bar(movingPart,Paint.Gold,side*.81f,0,.29f,.93f,.105f,.58f);
                        Bar(movingPart,Paint.Sea,side*.81f,0,.56f,.93f,.09f,.11f);
                        if(!lightCase)
                            for(int i=-1;i<=1;i++) Bar(movingPart,Paint.Snow,side*.81f+i*.32f,-.06f,.27f,.048f,.04f,.45f);
                        if(!wasFitted) Bar(root,Paint.Sky,.81f*side,0,-.37f,.98f,.15f,.69f);
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.53f,0,1.26f,.015f,.71f);
                    break;
                }
                case "D02":
                {
                    Bar(root,Paint.Cream,0,.6f,0,.22f,.92f,.24f);
                    Bar(root,Paint.Gold,0,.23f,0,.34f,.23f,.34f);
                    movingPart=DisplayNode(root,"Steerable nose fork",Vector3.zero);
                    Bar(movingPart,Paint.Sea,0,.085f,0,.62f,.18f,.2f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Bar(movingPart,Paint.Sky,side*.25f,-.26f,0,.12f,.78f,.14f);
                        if(!lightCase) Bar(movingPart,Paint.Snow,side*.25f,-.33f,0,.15f,.1f,.16f);
                    }
                    var axle=DisplayNode(movingPart,"Single roller",new Vector3(0,-.63f,0));
                    axle.localRotation=Quaternion.Euler(0,90,0);
                    Disc(axle,Paint.Slate,0,0,0,.44f,.36f);
                    Disc(axle,Paint.Gold,0,0,0,.12f,.7f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-1.09f,0,.45f,.02f,.57f);
                    break;
                }
                case "D03":
                {
                    movingPart=DisplayNode(root,"Main wheels",Vector3.zero);
                    for(int side=-1;side<=1;side+=2)
                    {
                        var wheel=DisplayNode(movingPart,"Main hub",Vector3.right*side*.94f);
                        wheel.localRotation=Quaternion.Euler(0,90,0);
                        Disc(wheel,Paint.Slate,0,0,0,.42f,.26f);
                        for(int face=-1;face<=1;face+=2)
                        {
                            Disc(wheel,Paint.Snow,0,0,.14f*face,.29f,.03f);
                            Disc(wheel,Paint.Sea,0,0,.17f*face,.097f,.05f);
                            Bar(wheel,Paint.Gold,0,.18f,.166f*face,.052f,.16f,.024f);
                            if(!lightCase) Bar(wheel,Paint.Copper,0,-.18f,.166f*face,.052f,.16f,.024f);
                        }
                        if(!wasFitted) Ellipsoid(root,Paint.Slate,side*.94f,-.46f,0,.19f,.023f,.48f);
                    }
                    break;
                }
                case "D04":
                {
                    movingPart=DisplayNode(root,"Front roller",Vector3.zero);
                    Disc(movingPart,Paint.Slate,0,0,0,.91f,.46f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Disc(movingPart,Paint.Gold,0,0,.231f*side,.63f,.046f);
                        Disc(movingPart,Paint.Sea,0,0,.27f*side,.41f,.06f);
                        Disc(movingPart,Paint.Snow,0,0,.31f*side,.139f,.071f);
                        int holes=lightCase?3:6;
                        for(int j=0;j<holes;j++)
                        {
                            float a=j*Mathf.PI*2/holes;
                            Disc(movingPart,j==0?Paint.Snow:Paint.Ink,.5f*Mathf.Cos(a),.5f*Mathf.Sin(a),.26f*side,.061f,.034f);
                        }
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.95f,0,.79f,.02f,.39f);
                    break;
                }
                case "D05":
                {
                    movingPart=DisplayNode(root,"Brake rotor",Vector3.zero);
                    Disc(movingPart,Paint.Cream,0,0,0,.91f,.15f);
                    Disc(movingPart,Paint.Sea,0,0,0,.36f,.22f);
                    int vents=lightCase?5:11;
                    for(int i=0;i<vents;i++)
                    {
                        float a=2*Mathf.PI*i/vents;
                        Disc(movingPart,i==0?Paint.Gold:Paint.Slate,.63f*Mathf.Cos(a),.63f*Mathf.Sin(a),0,.086f,.17f);
                    }
                    for(int side=-1;side<=1;side+=2)
                        Bar(root,Paint.Copper,.74f,0,.182f*side,.39f,.76f,.173f);
                    Bar(root,Paint.Gold,.96f,0,0,.17f,.85f,.55f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.97f,0,.78f,.024f,.32f);
                    break;
                }
                case "D06":
                {
                    movingPart=DisplayNode(root,"Flexible tread",Vector3.zero);
                    int blocks=lightCase?12:24;
                    for(int n=0;n<3;n++)
                    {
                        bool front=n==2;
                        var tire=DisplayNode(movingPart,"Tread ring",front
                            ?new Vector3(0,.13f,-2.26f):new Vector3((2*n-1)*.94f,0,0));
                        tire.localRotation=Quaternion.Euler(0,90,0);
                        tire.localScale=Vector3.one*(front?.85f:1);
                        for(int i=0;i<blocks;i++)
                        {
                            float a=i*2*Mathf.PI/blocks;
                            Bar(tire,i==0?Paint.Gold:Paint.Slate,.34f*Mathf.Cos(a),.34f*Mathf.Sin(a),0,
                                .182f,2.72f/blocks,.27f,i*360f/blocks);
                            if(!lightCase && i%2==0)
                                Bar(tire,Paint.Ink,.42f*Mathf.Cos(a),.42f*Mathf.Sin(a),0,.045f,.071f,.295f,i*360f/blocks);
                        }
                        if(!wasFitted)
                            Ellipsoid(root,Paint.Slate,tire.localPosition.x,tire.localPosition.y-(front?.398f:.47f),
                                tire.localPosition.z,.22f,.017f,.39f);
                    }
                    if(!wasFitted)
                    {
                        movingPart.localPosition=Vector3.forward*.85f;
                        for(int i=1;i<root.childCount;i++) root.GetChild(i).localPosition+=Vector3.forward*.85f;
                    }
                    break;
                }
                case "E01":
                {
                    Bar(root,Paint.Sea,0,0,0,1.41f,1.08f,1.14f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Bar(root,Paint.Slate,side*.86f,0,0,.43f,.85f,.91f);
                        Bar(root,Paint.Gold,0,side*.46f,0,1.46f,.09f,1.19f);
                        if(!lightCase)
                            for(int i=-2;i<=2;i++) Bar(root,Paint.Cream,side*.94f,i*.15f,0,.36f,.045f,.96f);
                    }
                    Disc(root,Paint.Ink,0,0,-.602f,.407f,.12f);
                    movingPart=DisplayNode(root,"Sealed output indicator",Vector3.zero);
                    Disc(movingPart,Paint.Copper,0,0,-.7f,.33f,.13f);
                    Bar(movingPart,Paint.Snow,0,.138f,-.784f,.081f,.29f,.053f);
                    Disc(movingPart,Paint.Gold,0,0,-.79f,.09f,.08f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.65f,0,1.07f,.025f,.72f);
                    break;
                }
                case "E02":
                {
                    movingPart=DisplayNode(root,"Propeller",Vector3.zero);
                    for(int side=-1;side<=1;side+=2)
                    {
                        var blade=DisplayNode(movingPart,"Blade",new Vector3(side*.686f,0,0));
                        blade.localRotation=Quaternion.Euler(side*19,0,0);
                        Ellipsoid(blade,Paint.Sky,0,0,0,.712f,.167f,.047f);
                        Ellipsoid(blade,Paint.Gold,side*.609f,0,0,.127f,.095f,.052f);
                        if(!lightCase) Bar(blade,Paint.Snow,side*.46f,0,0,.082f,.23f,.079f);
                    }
                    Disc(movingPart,Paint.Sea,0,0,0,.256f,.33f);
                    Ellipsoid(movingPart,Paint.Cream,0,0,-.17f,.219f,.219f,.32f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-1.14f,0,1,.019f,.24f);
                    break;
                }
                case "E03":
                {
                    Frame(0,0,1.84f,1.43f);
                    for(int x=-1;x<=1;x+=2)
                        for(int y=-1;y<=1;y+=2)
                        {
                            Line3(x*.92f,y*.71f,0,x*.33f,y*.25f,-.83f);
                            if(!lightCase) Disc(root,Paint.Sea,x*.92f,y*.71f,0,.087f,.15f);
                        }
                    Ring(0,0,-.83f,.43f,.39f);
                    if(!wasFitted)
                    {
                        movingPart=DisplayNode(root,"Sealed sample",Vector3.zero);
                        Bar(movingPart,Paint.Sea,0,0,-.438f,.86f,.75f,.66f);
                        Disc(movingPart,Paint.Snow,0,0,-.8f,.21f,.19f);
                        Ellipsoid(root,Paint.Slate,0,-.86f,-.4f,.92f,.017f,.55f);
                    }
                    break;
                }
                case "E04":
                {
                    movingPart=DisplayNode(root,"Rounded cowling",Vector3.zero);
                    Ellipsoid(movingPart,Paint.Gold,0,0,0,1.09f,.93f,.86f);
                    Disc(movingPart,Paint.Sea,0,0,-.73f,.52f,.2f);
                    Disc(movingPart,Paint.Snow,0,0,-.845f,.235f,.071f);
                    if(!lightCase)
                        for(int i=-1;i<=1;i+=2)
                            for(int j=-1;j<=1;j++)
                                Bar(movingPart,Paint.Slate,i*1.022f,.15f*j,0,.134f,.044f,.4f);
                    if(!wasFitted)
                    {
                        Bar(root,Paint.Sea,0,0,.396f,1.18f,.78f,.68f);
                        Ellipsoid(root,Paint.Slate,0,-1,0,1.06f,.021f,.91f);
                    }
                    break;
                }
                case "E05":
                {
                    Frame(0,0,1.66f,1.34f);
                    for(int i=-4;i<=4;i+=lightCase?2:1)
                        Bar(root,Paint.Cream,i*.18f,0,0,.083f,1.3f,.41f);
                    for(int i=-1;i<=1;i+=2) Bar(root,Paint.Sea,0,.66f*i,0,1.91f,.146f,.45f);
                    if(!wasFitted)
                    {
                        movingPart=DisplayNode(root,"Heat leaving both sides",Vector3.zero);
                        for(int i=-1;i<=1;i+=2)
                        {
                            Bar(movingPart,Paint.Copper,i*.93f,0,-.26f,.34f,.071f,.071f);
                            for(int j=-1;j<=1;j+=2)
                                Bar(movingPart,Paint.Copper,i*1.03f,.068f*j,-.26f,.19f,.064f,.073f,-i*j*44);
                        }
                        Ellipsoid(root,Paint.Slate,0,-.79f,0,.93f,.019f,.32f);
                    }
                    break;
                }
                case "E06":
                {
                    Bar(root,Paint.Slate,0,0,.11f,2.26f,1.07f,.46f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        var ink=side<0?Paint.Sky:Paint.Copper;
                        Disc(root,ink,side*.57f,0,-.18f,.45f,.22f);
                        Disc(root,Paint.Ink,side*.57f,0,-.31f,.318f,.064f);
                        if(!lightCase) Bar(root,ink,side*.57f,-.536f,.11f,.71f,.061f,.44f);
                    }
                    if(!wasFitted)
                    {
                        movingPart=DisplayNode(root,"Flow tokens",Vector3.zero);
                        Disc(movingPart,Paint.Sky,-.57f,0,0,.131f,.11f);
                        Bar(movingPart,Paint.Copper,.57f,0,0,.27f,.27f,.13f);
                        Ellipsoid(root,Paint.Slate,0,-.67f,-.13f,1.1f,.021f,.44f);
                    }
                    break;
                }
                case "F01":
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        Ellipsoid(root,Paint.Sea,side*.77f,0,0,.498f,.39f,.93f);
                        Bar(root,Paint.Gold,side*.77f,0,0,.95f,.796f,.17f);
                        if(!lightCase)
                            for(int i=-1;i<=1;i+=2) Bar(root,Paint.Cream,side*.77f,0,i*.39f,.9f,.71f,.063f);
                    }
                    if(!wasFitted)
                    {
                        movingPart=DisplayNode(root,"Reserve indicators",Vector3.zero);
                        for(int side=-1;side<=1;side+=2)
                        {
                            Bar(movingPart,Paint.Gold,side*.77f,0,-.93f,.14f,.067f,.094f);
                            Ellipsoid(root,Paint.Slate,.77f*side,-.46f,0,.48f,.021f,.92f);
                        }
                    }
                    break;
                }
                case "F02":
                {
                    Bar(root,Paint.Sea,0,0,0,2.35f,1,.46f);
                    Bar(root,Paint.Ink,0,0,-.256f,1.52f,.37f,.08f);
                    Bar(root,Paint.Cream,-.883f,0,-.3f,.35f,.52f,.12f);
                    Disc(root,Paint.Copper,.858f,0,-.3f,.247f,.13f);
                    movingPart=DisplayNode(root,"Supply token",Vector3.zero);
                    Bar(movingPart,Paint.Gold,0,0,-.362f,.27f,.28f,.13f);
                    if(!lightCase)
                        for(int i=-1;i<=1;i++) Bar(root,Paint.Snow,i*.48f,.346f,-.24f,.21f,.07f,.04f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.57f,0,1.1f,.019f,.36f);
                    break;
                }
                case "F03":
                {
                    Bar(root,Paint.Sea,0,0,0,1.63f,1.44f,.87f);
                    Disc(root,Paint.Ink,0,0,-.45f,.63f,.092f);
                    movingPart=DisplayNode(root,"Start indicator",new Vector3(0,0,-.54f));
                    for(int i=0;i<(lightCase?3:4);i++)
                        Bar(movingPart,Paint.Gold,0,0,0,1.02f,.067f,.047f,i*(lightCase?60:45));
                    Disc(movingPart,Paint.Snow,0,0,-.06f,.181f,.12f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.8f,0,.82f,.018f,.52f);
                    break;
                }
                case "F04":
                {
                    Bar(root,Paint.Sea,0,0,0,1.86f,1.14f,.93f);
                    Bar(root,Paint.Slate,0,.56f,0,1.93f,.15f,1);
                    for(int side=-1;side<=1;side+=2)
                        Bar(root,Paint.Cream,side*.57f,.71f,0,.26f,.2f,.24f);
                    Bar(root,Paint.Ink,0,0,-.49f,1.59f,.73f,.09f);
                    movingPart=DisplayNode(root,"Reserve bar",new Vector3(.55f,0,-.58f));
                    for(int i=0;i<4;i++)
                    {
                        if(i==3) Bar(movingPart,Paint.Gold,0,0,0,.236f,.47f,.081f);
                        else Bar(root,Paint.Gold,-.56f+i*.37f,0,-.58f,.236f,.47f,.081f);
                    }
                    if(!lightCase) Bar(root,Paint.Cream,0,-.51f,0,1.9f,.09f,.98f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.65f,0,.97f,.018f,.51f);
                    break;
                }
                case "F05":
                {
                    Bar(root,Paint.Slate,0,0,0,1.91f,1.18f,.8f);
                    Bar(root,Paint.Sea,0,0,-.415f,1.58f,.99f,.094f);
                    for(int i=0;i<3;i++)
                    {
                        float h=.24f+i*.16f;
                        Bar(root,Paint.Cream,-.55f+i*.36f,-.38f+h*.5f,-.48f,.21f,h,.076f);
                    }
                    movingPart=DisplayNode(root,"Returning energy",Vector3.zero);
                    Bar(movingPart,Paint.Gold,.54f,.36f,-.48f,.22f,.72f,.089f);
                    if(!lightCase)
                        for(int i=-2;i<=2;i++) Bar(root,Paint.Cream,i*.31f,.599f,0,.06f,.042f,.61f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.67f,0,.91f,.023f,.45f);
                    break;
                }
                case "F06":
                {
                    Bar(root,Paint.Sea,0,0,0,2.12f,1.46f,.48f);
                    movingPart=DisplayNode(root,"Two destination tiles",Vector3.zero);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Disc(root,Paint.Ink,.52f*i,0,-.258f,.428f,.13f);
                        Disc(movingPart,i<0?Paint.Gold:Paint.Snow,.52f*i,0,-.355f,.295f,.063f);
                        if(i>0) Disc(movingPart,Paint.Ink,.64f,.06f,-.415f,.25f,.067f);
                        else for(int j=0;j<3;j++) Bar(movingPart,Paint.Sea,-.52f,0,-.4f,.49f,.052f,.04f,j*60);
                        if(!lightCase) Bar(root,Paint.Cream,i*.52f,-.56f,-.26f,.56f,.07f,.064f);
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.82f,0,1.05f,.021f,.38f);
                    break;
                }
                case "G01":
                {
                    Bar(root,Paint.Sea,0,-.4f,0,.206f,1.14f,.25f);
                    Bar(root,Paint.Slate,0,-.96f,0,.69f,.167f,.52f);
                    movingPart=DisplayNode(root,"Yoke crossbar",new Vector3(0,.23f,-.13f));
                    Bar(movingPart,Paint.Gold,0,0,0,1.65f,.16f,.18f);
                    Disc(movingPart,Paint.Snow,0,0,-.11f,.191f,.126f);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Bar(movingPart,Paint.Sea,i*.79f,.137f,0,.232f,.76f,.284f);
                        if(!lightCase) Disc(movingPart,Paint.Copper,i*.79f,.367f,-.14f,.071f,.042f);
                    }
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-1.07f,0,.67f,.019f,.43f);
                    break;
                }
                case "G02":
                {
                    movingPart=DisplayNode(root,"Pedal pair",Vector3.zero);
                    for(int i=-1;i<=1;i+=2)
                    {
                        var pedal=DisplayNode(movingPart,"Foot plate",new Vector3(.54f*i,0,0));
                        Bar(pedal,i<0?Paint.Gold:Paint.Sea,0,0,0,.76f,1.24f,.158f);
                        Bar(pedal,Paint.Slate,0,-.59f,-.138f,.794f,.115f,.448f);
                        for(int j=-1;j<=1;j+=lightCase?2:1) Bar(pedal,Paint.Cream,0,.095f+.28f*j,-.09f,.62f,.054f,.051f);
                        if(!wasFitted) Ellipsoid(root,Paint.Slate,.54f*i,-.72f,0,.43f,.017f,.6f);
                    }
                    break;
                }
                case "G03":
                {
                    movingPart=DisplayNode(root,"Motion relay",Vector3.zero);
                    for(int i=-1;i<=1;i++)
                    {
                        Paint p=i<0?Paint.Gold:i==0?Paint.Sky:Paint.Snow;
                        Bar(movingPart,p,0,i*.54f,0,1.95f,.099f,.106f);
                        for(int end=-1;end<=1;end+=2)
                        {
                            Disc(movingPart,Paint.Sea,.96f*end,i*.54f,0,.205f,.235f);
                            Disc(movingPart,p,.96f*end,i*.54f,-.14f,.116f,.079f);
                        }
                        if(!lightCase)
                            for(int j=0;j<=i+1;j++) Bar(movingPart,p,.16f*j-.08f*(i+1),i*.54f,0,.06f,.26f,.127f);
                    }
                    Bar(root,Paint.Slate,0,0,.182f,.53f,1.54f,.17f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.82f,0,1.23f,.018f,.36f);
                    break;
                }
                case "G04":
                {
                    Bar(root,Paint.Sea,0,-.17f,0,1.94f,1.25f,.81f);
                    Bar(root,Paint.Ink,-.43f,-.16f,-.414f,.16f,.96f,.069f);
                    movingPart=DisplayNode(root,"Power request tab",Vector3.zero);
                    Bar(movingPart,Paint.Gold,-.43f,-.16f,-.519f,.57f,.18f,.219f);
                    for(int i=0;i<4;i++)
                        Bar(root,i<3?Paint.Cream:Paint.Slate,.413f,-.51f+.23f*i,-.435f,.54f,.122f,.07f);
                    if(!lightCase) Bar(root,Paint.Copper,0,.434f,0,1.99f,.098f,.84f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.86f,0,1.08f,.019f,.49f);
                    break;
                }
                case "G05":
                {
                    Beam(0,0,0,2.4f,1.41f,.27f);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Dial(i*.78f,.319f,.27f);
                        if(!lightCase) Dial(i*.78f,-.319f,.237f);
                    }
                    Disc(root,Paint.Gold,0,0,-.179f,.478f,.108f);
                    Disc(root,Paint.Ink,0,0,-.244f,.41f,.049f);
                    for(int j=-3;j<=3;j++)
                    {
                        float a=j*.61f;
                        Disc(root,Paint.Snow,.34f*Mathf.Sin(a),.34f*Mathf.Cos(a),-.28f,.029f,.028f);
                    }
                    movingPart=DisplayNode(root,"Altimeter pointer",Vector3.zero);
                    Bar(movingPart,Paint.Gold,0,.139f,-.316f,.044f,.3f,.04f);
                    Disc(root,Paint.Snow,0,0,-.35f,.057f,.067f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.77f,0,1.17f,.024f,.34f);
                    break;
                }
                case "G06":
                {
                    Bar(root,Paint.Sea,0,0,0,2.22f,1.06f,.649f);
                    Bar(root,Paint.Ink,0,0,-.342f,1.34f,.73f,.091f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Disc(root,Paint.Slate,side*.883f,0,-.434f,.175f,.25f);
                        if(!lightCase) Disc(root,Paint.Cream,side*.883f,.086f,-.576f,.043f,.041f);
                    }
                    movingPart=DisplayNode(root,"Direction message",Vector3.zero);
                    Bar(movingPart,Paint.Gold,0,0,-.408f,.58f,.054f,.047f);
                    for(int i=-1;i<=1;i+=2)
                        Bar(movingPart,Paint.Gold,.207f,.082f*i,-.41f,.254f,.056f,.052f,-i*45);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.62f,0,1.11f,.021f,.41f);
                    break;
                }
                case "H01":
                {
                    movingPart=DisplayNode(root,"Glazing reflections",Vector3.zero);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Frame(i*.574f,0,1.097f,1.38f);
                        Bar(root,Paint.Sea,.571f*i,-.65f,0,1.08f,.095f,.17f);
                        Bar(movingPart,Paint.Snow,i*.56f,0,-.073f,.034f,.89f,.043f,-24);
                        if(!lightCase) Bar(movingPart,Paint.Sky,i*.56f+.16f,.17f,-.073f,.028f,.47f,.038f,-24);
                    }
                    Bar(root,Paint.Gold,0,0,0,.076f,1.48f,.15f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.81f,0,1.14f,.02f,.28f);
                    break;
                }
                case "H02":
                {
                    movingPart=DisplayNode(root,"Seat upholstery",Vector3.zero);
                    for(int side=-1;side<=1;side+=2)
                    {
                        float x=side*.624f;
                        Bar(root,Paint.Slate,x,-.75f,0,.72f,.41f,.75f);
                        Bar(root,Paint.Sea,x,-.466f,0,1.07f,.137f,1.1f);
                        Bar(root,Paint.Sea,x,.173f,.481f,1.07f,1.39f,.17f).localRotation=Quaternion.Euler(11,0,0);
                        Ellipsoid(movingPart,Paint.Gold,x,-.312f,-.084f,.53f,.18f,.535f);
                        Ellipsoid(movingPart,Paint.Cream,x,.236f,.342f,.506f,.602f,.137f).localRotation=Quaternion.Euler(11,0,0);
                        if(!lightCase) Ellipsoid(root,Paint.Gold,x,.908f,.58f,.327f,.198f,.18f);
                        if(!wasFitted) Ellipsoid(root,Paint.Slate,x,-1,0,.54f,.016f,.65f);
                    }
                    break;
                }
                case "H03":
                {
                    for(int i=-1;i<=1;i+=2)
                    {
                        Bar(root,Paint.Sea,.373f*i,.209f,0,.174f,1.57f,.094f,-i*29);
                        Bar(root,Paint.Sky,.55f*i,-.469f,0,1.13f,.18f,.123f);
                        if(!lightCase) Bar(root,Paint.Snow,.52f*i,.45f,-.052f,.22f,.103f,.036f,-i*29);
                    }
                    movingPart=DisplayNode(root,"Restraint badge",new Vector3(0,-.471f,-.075f));
                    Disc(movingPart,Paint.Gold,0,0,0,.285f,.172f);
                    Bar(movingPart,Paint.Pine,-.083f,-.042f,-.101f,.177f,.051f,.037f,-45);
                    Bar(movingPart,Paint.Pine,.067f,.001f,-.102f,.282f,.051f,.037f,52);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-.858f,0,1.044f,.023f,.248f);
                    break;
                }
                case "H04":
                {
                    movingPart=DisplayNode(root,"Visibility halos",Vector3.zero);
                    for(int i=-1;i<=1;i++)
                    {
                        var point=wasFitted?(i==0?new Vector3(0,.573f,1.05f):new Vector3(1.395f*i,.36f,-.15f))
                            :new Vector3(.864f*i,0,0);
                        var lamp=DisplayNode(root,"Signal lens",point);
                        lamp.localScale=Vector3.one*(wasFitted?.238f:1);
                        Disc(lamp,Paint.Slate,0,0,0,.358f,.42f);
                        Ellipsoid(lamp,i==0?Paint.Snow:i<0?Paint.Copper:Paint.Gold,0,0,-.194f,.324f,.324f,.271f);
                        if(!lightCase) Disc(lamp,Paint.Cream,0,0,.201f,.299f,.07f);
                        if(!wasFitted)
                        {
                            for(int k=-1;k<=1;k++)
                                Bar(movingPart,Paint.Gold,point.x+k*.29f,.624f,0,.051f,.23f,.052f,-k*22);
                            Ellipsoid(root,Paint.Slate,point.x,-.429f,0,.341f,.017f,.34f);
                        }
                    }
                    break;
                }
                case "H05":
                {
                    Disc(root,Paint.Cream,0,0,0,.947f,.41f);
                    Disc(root,Paint.Ink,0,0,-.218f,.844f,.09f);
                    movingPart=DisplayNode(root,"Air vanes",Vector3.zero);
                    int rows=lightCase?2:4;
                    for(int i=-rows;i<=rows;i++)
                    {
                        float y=i*.71f/rows;
                        Bar(movingPart,Paint.Sea,0,y,-.303f,2*Mathf.Sqrt(.68f-y*y),.36f/rows,.149f);
                    }
                    Bar(root,Paint.Gold,0,0,-.421f,.148f,.46f,.096f);
                    if(!wasFitted) Ellipsoid(root,Paint.Slate,0,-1,0,.87f,.022f,.337f);
                    break;
                }
                case "H06":
                {
                    if(!wasFitted)
                    {
                        Bar(root,Paint.Sea,0,-.766f,0,2.35f,.19f,1.02f);
                        Ellipsoid(root,Paint.Slate,0,-.91f,0,1.18f,.02f,.61f);
                    }
                    Frame(0,0,2.06f,1.19f);
                    movingPart=DisplayNode(root,"Protective edge and small caps",Vector3.zero);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Bar(movingPart,Paint.Gold,0,i*.594f,0,1.93f,.12f,.19f);
                        for(int j=-1;j<=1;j+=2)
                        {
                            Disc(movingPart,Paint.Cream,i*.946f,j*.535f,-.074f,.192f,.19f);
                            Bar(movingPart,Paint.Sea,i*.946f,j*.535f,-.185f,.152f,.152f,.066f,45);
                            if(!lightCase) Disc(movingPart,Paint.Gold,i*.946f,j*.535f,-.225f,.04f,.045f);
                        }
                    }
                    break;
                }
            }
        }
    }
}
