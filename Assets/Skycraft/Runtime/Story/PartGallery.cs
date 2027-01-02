using UnityEngine;
using Skycraft.Art;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        void Sculpt(string id,Transform root)
        {
            switch(id)
            {
                case "D01":
                    movingPart=DisplayNode(root,"Weight on the legs",Vector3.zero);
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var leg=DisplayNode(movingPart,"Main leg",new Vector3(sign*.63f,0,0));
                        leg.localRotation=Quaternion.Euler(0,0,sign*24);
                        Bar(leg,Paint.Snow,0,.22f,0,.23f,1.12f,.26f);
                        Bar(leg,Paint.Sea,0,-.43f,0,.16f,.7f,.19f);
                        Bar(leg,Paint.Gold,0,-.25f,0,.29f,.18f,.31f);
                        Disc(leg,Paint.Slate,0,-.8f,0,.2f,.4f);
                        Disc(leg,Paint.Gold,0,-.8f,-.21f,.09f,.04f);
                        if(!lightCase) Bar(leg,Paint.Sky,0,.58f,0,.26f,.07f,.29f);
                        if(!installedView)
                            Bar(root,Paint.Slate,.93f*sign,-1.08f,0,.68f,.09f,.66f);
                    }
                    break;
                default:
                    WorkshopShape(id,root);
                    break;
            }
        }

        void AnimateSample(string id,float phase)
        {
            switch(id)
            {
                case "B06":
                    movingPart.localPosition=Vector3.up*(.09f*(1-Mathf.Cos(phase)));
                    break;
                case "B05":
                    movingPart.localPosition=Vector3.up*(.15f*(1-Mathf.Cos(phase)));
                    break;
                case "B04":
                    movingPart.localPosition=Vector3.right*(.77f*Mathf.Cos(.6f*phase));
                    break;
                case "B03":
                    movingPart.localPosition=Vector3.right*(1.14f*Mathf.Sin(.55f*phase));
                    break;
                case "B01":
                case "B02":
                {
                    float sign=id=="B01"?1f:-1f;
                    Vector3 pivot=Vector3.left*(1.04f*sign);
                    movingPart.localRotation=Quaternion.AngleAxis(sign*3*(1-Mathf.Cos(phase)),Vector3.forward);
                    movingPart.localPosition=pivot-movingPart.localRotation*pivot;
                    break;
                }
                case "A06":
                    movingPart.localPosition=new Vector3(-.54f,0,-.25f*(1-Mathf.Cos(phase)));
                    break;
                case "A05":
                    movingPart.localPosition=Vector3.up*(.16f*(1-Mathf.Cos(phase)));
                    break;
                case "A04":
                    movingPart.localPosition=Vector3.right*(.18f*(1-Mathf.Cos(phase)));
                    break;
                case "A03":
                    movingPart.localPosition=new Vector3(0,-.54f,.27f*(1-Mathf.Cos(phase)));
                    break;
                case "A02":
                    movingPart.localPosition=Vector3.back*(.58f+.22f*(1-Mathf.Cos(phase)));
                    break;
                case "A01":
                    // At phase zero the load rests on the upper rail, including reduced motion.
                    movingPart.localPosition=Vector3.up*(.16f*(1-Mathf.Cos(phase)));
                    break;
                case "C01":
                {
                    float wave=Mathf.Repeat(phase,Mathf.PI*2);
                    movingPart.localRotation=Quaternion.Euler(21*Mathf.Sin(wave*2)*Mathf.Exp(-.55f*wave),0,0);
                    break;
                }
                case "C02":
                {
                    movingPart.localRotation=Quaternion.Euler(29*Mathf.Sin(phase),0,0);
                    break;
                }
                case "C03":
                {
                    movingPart.localRotation=Quaternion.Euler(0,18*Mathf.Sin(phase)*Mathf.Pow(Mathf.Cos(.5f*phase),4),0);
                    break;
                }
                case "C04":
                {
                    movingPart.localRotation=Quaternion.Euler(0,32*Mathf.Sin(phase),0);
                    break;
                }
                case "C05":
                {
                    for(int i=0;i<2;i++)
                        movingPart.GetChild(i).localRotation=Quaternion.Euler((2*i-1)*31*Mathf.Sin(phase),0,0);
                    break;
                }
                case "C06":
                {
                    movingPart.localRotation=Quaternion.Euler(18*(1-Mathf.Cos(phase)),0,0);
                    break;
                }
                case "D02":
                {
                    movingPart.localRotation=Quaternion.Euler(0,28*Mathf.Sin(phase),0);
                    break;
                }
                case "D03":
                {
                    movingPart.localRotation=Quaternion.Euler(phase*57.3f,0,0);
                    break;
                }
                case "D04":
                {
                    movingPart.localRotation=Quaternion.Euler(0,0,-phase*40);
                    break;
                }
                case "D05":
                {
                    float travel=Mathf.Min(1,Mathf.Repeat(phase,6)/4);
                    movingPart.localRotation=Quaternion.Euler(0,0,-360*travel*(2-travel));
                    break;
                }
                case "D06":
                {
                    float squash=.09f*(1-Mathf.Cos(phase));
                    movingPart.localScale=new Vector3(1+squash*.3f,1-squash,1);
                    movingPart.localPosition=new Vector3(0,-.43f*squash,wasFitted?0:.85f);
                    break;
                }
                case "E01":
                {
                    movingPart.localRotation=Quaternion.Euler(0,0,-phase*82);
                    break;
                }
                case "E02":
                {
                    movingPart.localRotation=Quaternion.Euler(0,0,phase*57+29);
                    break;
                }
                case "E03":
                {
                    movingPart.localPosition=Vector3.up*(.357f*(1-Mathf.Cos(phase)));
                    break;
                }
                case "E04":
                {
                    movingPart.localPosition=Vector3.back*(.34f*(1-Mathf.Cos(phase)));
                    break;
                }
                case "E05":
                {
                    movingPart.localScale=new Vector3(1+.134f*(1-Mathf.Cos(phase)),1,1);
                    break;
                }
                case "E06":
                {
                    float progress=Mathf.Repeat(phase*.27f,1);
                    movingPart.GetChild(0).localPosition=new Vector3(-.57f,0,-1.1f+.72f*progress);
                    movingPart.GetChild(1).localPosition=new Vector3(.57f,0,-.38f-.72f*progress);
                    break;
                }
                case "F01":
                {
                    movingPart.localPosition=Vector3.up*(.19f*Mathf.Sin(phase));
                    break;
                }
                case "F02":
                {
                    movingPart.localPosition=Vector3.right*Mathf.SmoothStep(-.57f,.57f,Mathf.Repeat(phase*.21f,1));
                    break;
                }
                case "F03":
                {
                    movingPart.localScale=Vector3.one*(.8f+.19f*Mathf.Cos(phase));
                    break;
                }
                case "F04":
                {
                    movingPart.localScale=new Vector3(1,.54f+.46f*Mathf.Cos(phase),1);
                    break;
                }
                case "F05":
                {
                    movingPart.localPosition=Vector3.down*.38f;
                    movingPart.localScale=new Vector3(1,.64f+.36f*Mathf.Cos(phase),1);
                    break;
                }
                case "F06":
                {
                    movingPart.localPosition=Vector3.back*(.15f*(1-Mathf.Cos(phase)));
                    break;
                }
                case "G01":
                {
                    movingPart.localRotation=Quaternion.Euler(0,0,29*Mathf.Sin(phase));
                    break;
                }
                case "G02":
                {
                    for(int i=0;i<2;i++)
                        movingPart.GetChild(i).localPosition=new Vector3((2*i-1)*.54f,0,(1-2*i)*.217f*Mathf.Sin(phase));
                    break;
                }
                case "G03":
                {
                    movingPart.localPosition=Vector3.right*(.189f*Mathf.Sin(phase));
                    break;
                }
                case "G04":
                {
                    movingPart.localPosition=Vector3.up*(.37f*Mathf.Sin(phase));
                    break;
                }
                case "G05":
                {
                    movingPart.localRotation=Quaternion.Euler(0,0,-101*Mathf.Sin(phase*.63f));
                    break;
                }
                case "G06":
                {
                    movingPart.localRotation=Quaternion.Euler(0,0,45*(1-Mathf.Cos(phase)));
                    break;
                }
                case "H01":
                {
                    movingPart.localPosition=Vector3.right*(.139f*Mathf.Sin(phase));
                    break;
                }
                case "H02":
                {
                    movingPart.localPosition=Vector3.up*(.07f*(1-Mathf.Cos(phase)));
                    break;
                }
                case "H03":
                {
                    movingPart.localPosition=new Vector3(0,-.471f,-.075f-.143f*(1-Mathf.Cos(phase)));
                    break;
                }
                case "H04":
                {
                    movingPart.localPosition=Vector3.up*(.094f*(1-Mathf.Cos(phase)));
                    break;
                }
                case "H05":
                {
                    for(int i=0;i<movingPart.childCount;i++)
                        movingPart.GetChild(i).localRotation=Quaternion.Euler(26*Mathf.Sin(phase),0,0);
                    break;
                }
                case "D01":
                    float load=.5f-.5f*Mathf.Cos(phase);
                    movingPart.localScale=new Vector3(1,1-.1f*load,1);
                    movingPart.localPosition=Vector3.down*(load*.095f);
                    break;
            }
        }

        void PlacePart(string id)
        {
            switch(id)
            {
                case "B06":
                    exhibit.localPosition=new Vector3(0,.106f,-.18f);
                    exhibit.localScale=Vector3.one*.77f;
                    break;
                case "B05":
                    exhibit.localPosition=new Vector3(.81f,.401f,-.15f);
                    exhibit.localScale=new Vector3(.48f,.25f,.32f);
                    break;
                case "B04":
                    exhibit.localPosition=new Vector3(.81f,.415f,-.15f);
                    exhibit.localScale=new Vector3(.55f,.43f,.34f);
                    break;
                case "B03":
                    exhibit.localPosition=new Vector3(0,.425f,-.15f);
                    exhibit.localScale=new Vector3(1,.24f,.35f);
                    break;
                case "B01":
                case "B02":
                    exhibit.localPosition=new Vector3(id=="B01" ? .81f : -.81f,.445f,-.15f);
                    exhibit.localScale=new Vector3(.55f,.48f,.56f);
                    break;
                case "A06":
                    exhibit.localRotation=Quaternion.Euler(0,-90,0);
                    exhibit.localPosition=new Vector3(.265f,0,.06f);
                    exhibit.localScale=new Vector3(.35f,.25f,.34f);
                    break;
                case "A05":
                    exhibit.localPosition=new Vector3(0,-.07f,0);
                    exhibit.localScale=new Vector3(.3f,.32f,.52f);
                    break;
                case "A04":
                    exhibit.localPosition=new Vector3(0,0,.09f);
                    exhibit.localScale=new Vector3(.34f,.36f,.62f);
                    break;
                case "A03":
                    exhibit.localPosition=Vector3.zero;
                    exhibit.localScale=new Vector3(.26f,.32f,.77f);
                    break;
                case "A02":
                    // Three transverse rims remain visible around the trainer skin.
                    exhibit.localPosition=Vector3.zero;
                    exhibit.localScale=new Vector3(.39f,.39f,.85f);
                    break;
                case "A01":
                    // Wrap the frame around the trainer body so both side rails remain visible.
                    exhibit.localPosition=Vector3.zero;
                    exhibit.localScale=new Vector3(.5f,.65f,.88f);
                    break;
                case "C01":
                {
                    exhibit.localPosition=new Vector3(0,.08f,.94f);
                    exhibit.localScale=Vector3.one*.45f;
                    break;
                }
                case "C02":
                {
                    exhibit.localPosition=new Vector3(0,.08f,1.055f);
                    exhibit.localScale=new Vector3(.386f,.44f,.33f);
                    break;
                }
                case "C03":
                {
                    exhibit.localPosition=new Vector3(0,.332f,.957f);
                    exhibit.localScale=Vector3.one*.267f;
                    break;
                }
                case "C04":
                {
                    exhibit.localPosition=new Vector3(0,.349f,1.154f);
                    exhibit.localScale=Vector3.one*.245f;
                    break;
                }
                case "C05":
                {
                    exhibit.localPosition=new Vector3(0,.375f,-.019f);
                    exhibit.localScale=new Vector3(.97f,.58f,.45f);
                    break;
                }
                case "C06":
                {
                    exhibit.localPosition=new Vector3(0,.365f,.103f);
                    exhibit.localScale=new Vector3(.69f,.55f,.32f);
                    break;
                }
                case "D02":
                {
                    exhibit.localPosition=new Vector3(0,-.466f,-.82f);
                    exhibit.localScale=Vector3.one*.31f;
                    break;
                }
                case "D03":
                {
                    exhibit.localPosition=new Vector3(0,-.71f,.04f);
                    exhibit.localScale=Vector3.one*.38f;
                    break;
                }
                case "D04":
                {
                    exhibit.localRotation=Quaternion.Euler(0,90,0);
                    exhibit.localPosition=new Vector3(0,-.66f,-.82f);
                    exhibit.localScale=Vector3.one*.15f;
                    break;
                }
                case "D05":
                {
                    exhibit.localRotation=Quaternion.Euler(0,90,0);
                    exhibit.localPosition=new Vector3(.428f,-.71f,.04f);
                    exhibit.localScale=Vector3.one*.143f;
                    break;
                }
                case "D06":
                {
                    exhibit.localPosition=new Vector3(0,-.71f,.04f);
                    exhibit.localScale=Vector3.one*.38f;
                    break;
                }
                case "E01":
                {
                    exhibit.localPosition=new Vector3(0,0,-1.113f);
                    exhibit.localScale=new Vector3(.238f,.29f,.302f);
                    break;
                }
                case "E02":
                {
                    exhibit.localPosition=new Vector3(0,0,-1.227f);
                    exhibit.localScale=Vector3.one*.5f;
                    break;
                }
                case "E03":
                {
                    exhibit.localPosition=new Vector3(0,0,-1.021f);
                    exhibit.localScale=new Vector3(.27f,.3f,.376f);
                    break;
                }
                case "E04":
                {
                    exhibit.localPosition=new Vector3(0,0,-1.047f);
                    exhibit.localScale=new Vector3(.27f,.298f,.422f);
                    break;
                }
                case "E05":
                {
                    exhibit.localPosition=new Vector3(0,-.124f,-1.111f);
                    exhibit.localScale=new Vector3(.215f,.145f,.31f);
                    break;
                }
                case "E06":
                {
                    exhibit.localPosition=new Vector3(0,-.083f,-1.137f);
                    exhibit.localScale=new Vector3(.184f,.18f,.243f);
                    break;
                }
                case "F01":
                {
                    exhibit.localPosition=new Vector3(0,.29f,-.163f);
                    exhibit.localScale=new Vector3(.89f,.283f,.282f);
                    break;
                }
                case "F02":
                {
                    exhibit.localPosition=new Vector3(.224f,.024f,-.473f);
                    exhibit.localRotation=Quaternion.Euler(0,-90,0);
                    exhibit.localScale=Vector3.one*.221f;
                    break;
                }
                case "F03":
                {
                    exhibit.localPosition=new Vector3(-.189f,.012f,-.79f);
                    exhibit.localRotation=Quaternion.Euler(0,90,0);
                    exhibit.localScale=Vector3.one*.163f;
                    break;
                }
                case "F04":
                {
                    exhibit.localPosition=new Vector3(.23f,-.06f,.2f);
                    exhibit.localRotation=Quaternion.Euler(0,-90,0);
                    exhibit.localScale=Vector3.one*.216f;
                    break;
                }
                case "F05":
                {
                    exhibit.localPosition=new Vector3(-.216f,-.087f,-.22f);
                    exhibit.localRotation=Quaternion.Euler(0,90,0);
                    exhibit.localScale=Vector3.one*.219f;
                    break;
                }
                case "F06":
                {
                    exhibit.localPosition=new Vector3(-.206f,.044f,.41f);
                    exhibit.localRotation=Quaternion.Euler(0,90,0);
                    exhibit.localScale=Vector3.one*.197f;
                    break;
                }
                case "G01":
                {
                    exhibit.localRotation=Quaternion.Euler(0,180,0);
                    exhibit.localPosition=new Vector3(0,.034f,-.36f);
                    exhibit.localScale=Vector3.one*.176f;
                    break;
                }
                case "G02":
                {
                    exhibit.localRotation=Quaternion.Euler(-13,180,0);
                    exhibit.localPosition=new Vector3(0,-.034f,-.469f);
                    exhibit.localScale=Vector3.one*.163f;
                    break;
                }
                case "G03":
                {
                    exhibit.localPosition=new Vector3(.117f,-.055f,-.026f);
                    exhibit.localRotation=Quaternion.Euler(-90,-90,0);
                    exhibit.localScale=new Vector3(.337f,.119f,.135f);
                    break;
                }
                case "G04":
                {
                    exhibit.localPosition=new Vector3(-.129f,-.009f,-.15f);
                    exhibit.localRotation=Quaternion.Euler(32,180,0);
                    exhibit.localScale=new Vector3(.097f,.153f,.153f);
                    break;
                }
                case "G05":
                {
                    exhibit.localPosition=new Vector3(0,.085f,-.486f);
                    exhibit.localRotation=Quaternion.Euler(14,180,0);
                    exhibit.localScale=Vector3.one*.181f;
                    break;
                }
                case "G06":
                {
                    exhibit.localPosition=new Vector3(.073f,.069f,-.422f);
                    exhibit.localRotation=Quaternion.Euler(17,180,0);
                    exhibit.localScale=Vector3.one*.127f;
                    break;
                }
                case "H01":
                {
                    exhibit.localPosition=new Vector3(0,.207f,-.571f);
                    exhibit.localRotation=Quaternion.Euler(29,0,0);
                    exhibit.localScale=new Vector3(.213f,.244f,.25f);
                    break;
                }
                case "H02":
                {
                    exhibit.localPosition=new Vector3(0,.035f,.08f);
                    exhibit.localScale=Vector3.one*.185f;
                    break;
                }
                case "H03":
                {
                    exhibit.localPosition=new Vector3(0,.123f,.032f);
                    exhibit.localScale=Vector3.one*.177f;
                    break;
                }
                case "H04":
                {
                    // Each lens already uses its own trainer coordinate.
                    exhibit.localPosition=Vector3.zero;
                    exhibit.localScale=Vector3.one;
                    break;
                }
                case "H05":
                {
                    exhibit.localPosition=new Vector3(.207f,.103f,.283f);
                    exhibit.localRotation=Quaternion.Euler(0,-90,0);
                    exhibit.localScale=Vector3.one*.163f;
                    break;
                }
                case "D01":
                    exhibit.localPosition=new Vector3(0,-.44f,.04f);
                    exhibit.localScale=Vector3.one*.37f;
                    break;
                default:
                    // Broad teaching zones on the toy trainer, shared by each family.
                    exhibit.localScale=Vector3.one*.29f;
                    exhibit.localPosition=id[0] switch {
                        'A'=>new Vector3(.29f,0,.12f),
                        'B'=>new Vector3(.77f,.45f,-.15f),
                        'C'=>new Vector3(0,.41f,.95f),
                        'D'=>new Vector3(0,-.49f,-.18f),
                        'E'=>new Vector3(0,0,-1.23f),
                        'F'=>new Vector3(-.42f,.12f,-.46f),
                        'G'=>new Vector3(0,.54f,-.39f),
                        _=>new Vector3(.36f,.17f,.27f)
                    };
                    break;
            }
        }
    }
}
