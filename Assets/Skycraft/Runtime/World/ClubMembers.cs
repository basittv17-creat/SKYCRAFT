using UnityEngine;
using Skycraft.Actors;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        bool members;
        void Membership(GUIStyle style)
        {
            string who=Catalog.People[State.actor];
            string other=State.actor=="ayaan"?"zara":"ayaan";
            if(ActionButton(Say("کلب","Club")+" · "+who,style)) members=!members;
            if(!members) return;
            if(ActionButton("↔ "+Catalog.People[other],style))
            {
                if(RecordChange(()=>State.actor=other)) ChangeMembers(true);
                return;
            }
            if(ActionButton((State.companion?"✓ ":"○ ")+Say("ساتھی","Companion")+" · "+Catalog.People[other],style))
            {
                if(RecordChange(()=>State.companion=!State.companion)) ChangeMembers(false);
                return;
            }
            if(ActionButton(Say("زارا کا اشارہ","Zara’s hint"),style))
            {
                string clue;
                if(storeOpen)
                {
                    int g=WorkshopSite(selectedPart);
                    clue=Cards.TryGetValue(selectedPart,out var lesson)?lesson.Example:Demonstrations[g];
                }
                else if(State.pageRecovered) clue=Say("ریک کے ہر حصے کو اس کی جگہ سے ملاؤ۔","Match each rack card to its zone.");
                else if(State.receipts.Contains("mehr"))
                    clue=Say("ہر چھ صندوق ریک پر پہنچنے سے نیا سراغ ملے گا۔","Deliver a group of six to the rack for a clue.");
                else if(State.storyStarted) clue=Say("پر، تین نقطے اور نیلا صندوق دیکھو۔","Look for a wing, three dots and a blue chest.");
                else clue=Say("نقشے پر نشان لگاؤ یا کلب کا جہاز لے لو۔","Pin a place on the map or take a club plane.");
                Caption(Catalog.People["zara"]+" · "+clue,4);
            }
        }

        void ChangeMembers(bool swap)
        {
            if(!walker || owner!=Slot) return;
            if(!InWorld || riding!="") { ClearYard(); return; }
            EndSpeech();
            closest=null;
            if(friend)
            {
                friend.gameObject.SetActive(false);
                Destroy(friend.gameObject);
                friend=null;
            }
            if(swap)
            {
                Vector3 position=walker.transform.position;
                Quaternion rotation=walker.transform.rotation;
                walker.gameObject.SetActive(false);
                Destroy(walker.gameObject);
                CreateWalker();
                PlaceSafely(position);
                walker.transform.rotation=rotation;
            }
            AddCompanion();
            Residents(true);
        }

        void CreateWalker()
        {
            var actor=ActorRig.Child(DisplayActor,yard.transform);
            if(TrustedRegions()==6) actor.WearClubScarf();
            actor.transform.position=Vector3.up*.04f;
            actor.gameObject.layer=2;
            walker=actor.gameObject.AddComponent<CharacterController>();
            walker.height=1.6f;
            walker.radius=.27f;
            walker.center=Vector3.up*.8f;
            walker.stepOffset=.28f;
            walker.skinWidth=.035f;
            vertical=0;
        }

        void AddCompanion()
        {
            friend=State.companion?ActorRig.Child(DisplayActor=="zara"?"ayaan":"zara",yard.transform):null;
            if(friend) friend.transform.position=walker.transform.position-Vector3.forward;
        }
    }
}
