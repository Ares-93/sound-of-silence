using System.Collections.Generic;

namespace SoundOfSilence
{
    public enum ApartmentObject { Photo, Letter, Lamp, Shelf, Door, Keys, Dishes, Clock, Tree, Fruit, Mug, KeepsakeBox, Flowers, Alarm, Drawer, Drawing }
    public enum ApartmentState { Title, Prologue, Investigating, Lost, Escaped }
    public enum Deduction { SheWantedItToLookOccupied, SheWasWaitingUp, SheForgot, TeaAlone, TeaWithAlex, TeaWithSister, OurDrawing, HerLetter, APhoto }

    public sealed class MemoryJourney
    {
        public const int MaxWrongDeductions = 3;
        private readonly HashSet<ApartmentObject> evidence = new HashSet<ApartmentObject>();

        public ApartmentState State { get; private set; }
        public bool Resolved { get; private set; }
        public int WrongDeductions { get; private set; }
        public int EvidenceCount => evidence.Count;
        public string Message { get; private set; }
        public bool Bedroom { get; private set; }
        public bool Kitchen { get; private set; }
        public ApartmentObject? CollectedItem { get; private set; }
        public bool DrawingOnPillow { get; private set; }
        public bool PickupAvailable => Resolved && !CollectedItem.HasValue;
        private ApartmentObject RequiredItem => Bedroom ? ApartmentObject.Drawing : Kitchen ? ApartmentObject.Mug : ApartmentObject.Keys;

        public void ShowPrologue()
        {
            if (State == ApartmentState.Title)
                State = ApartmentState.Prologue;
        }

        public void ReturnToTitle()
        {
            if (State == ApartmentState.Prologue)
                State = ApartmentState.Title;
        }

        // Scene changes keep the current visit. Starting a new game clears all rooms.
        public static bool Called { get; set; }
        public static MemoryJourney LivingRoom { get; private set; }
        public static MemoryJourney BedroomRoom { get; private set; }
        public static MemoryJourney KitchenRoom { get; private set; }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ClearVisit()
        {
            LivingRoom = KitchenRoom = BedroomRoom = null;
            Called = false;
        }

        public void Reenter()
        {
            if (State != ApartmentState.Escaped) return;
            State = ApartmentState.Investigating;
            Message = Bedroom ? "The paper is tucked between the pages of my notebook." : Kitchen ? "Her mug is wrapped up in my bag."
                : "The lamp is off. I know why she left it on.";
        }

        public void Begin(bool kitchen = false, bool bedroom = false)
        {
            Bedroom = bedroom;
            if (bedroom) BedroomRoom = this;
            else if (kitchen) KitchenRoom = this;
            else LivingRoom = this;
            Kitchen = kitchen;
            evidence.Clear();
            State = ApartmentState.Investigating;
            Resolved = false;
            CollectedItem = null;
            DrawingOnPillow = false;
            WrongDeductions = 0;
            Message = Bedroom ? "A little wooden box under the nightstand. I used to hide my crayons in there."
                : Kitchen ? "Two cups in the rack. Mum always dried hers and put it straight away."
                : "The funeral ended hours ago. It's past midnight, and the lamp is still burning.";
        }

        public bool HasEvidence(ApartmentObject item) => evidence.Contains(item);

        public void Inspect(ApartmentObject item)
        {
            if (State != ApartmentState.Investigating)
                return;

            if (item == ApartmentObject.Drawing || item == ApartmentObject.Mug || item == ApartmentObject.Keys)
            {
                if (PickupAvailable && item == RequiredItem)
                {
                    if (Bedroom && !DrawingOnPillow)
                    {
                        DrawingOnPillow = true;
                        Message = "I unfold the paper on Mum's pillow. Blue loops. I used to draw the sea like that.";
                        return;
                    }
                    CollectedItem = item;
                    Message = Bedroom ? "Megan drew the people. I drew the sea. She made me promise they could all swim."
                        : Kitchen ? "I wrap her mug in a tea towel. I chipped that handle. She told Mum it came like that."
                        : "Mum's car keys. I slip them into my coat pocket.";
                }
                return;
            }

            if (item == ApartmentObject.Door)
            {
                if (PickupAvailable)
                {
                    Message = Bedroom ? "Megan should see what Mum kept. I can't leave it here."
                        : Kitchen ? "I promised her the mug. I can't go back downstairs empty-handed."
                        : "Mum's car is still outside. Her keys are catching the light on the shelf.";
                }
                else if (Resolved && CollectedItem == RequiredItem)
                {
                    State = ApartmentState.Escaped;
                    Message = Bedroom ? "I slide the drawing into my notebook. I know what to say to her now."
                        : Kitchen ? "Her mug is safe in my bag. For once, I know what I want to ask her."
                        : "By morning, Alex had turned off the lamp.";
                }
                else
                {
                    Message = Bedroom ? "From the bedside table, the sound of a pencil scratching across paper."
                        : Kitchen ? "I reach for the door. Behind me, a teaspoon taps twice against a cup."
                        : "The deadbolt slides back. When Alex lets go, he hears it slide into place by itself.";
                }
                return;
            }

            evidence.Add(item);
            Message = Observation(item);
        }

        public static string Observation(ApartmentObject item)
        {
            switch (item)
            {
                case ApartmentObject.KeepsakeBox:
                    return "A label on the box reads, 'For both of you. You made it together the summer we stayed home.'";
                case ApartmentObject.Drawer:
                    return "An empty envelope marked 'Crayon drawings'. A note in Mum's hand. 'The best one is in the box.'";
                case ApartmentObject.Alarm:
                    return "The alarm is set for six. Mum had been retired for nine years.";
                case ApartmentObject.Flowers:
                    return "Daisies. Megan picked them from the verge every year on Mum's birthday.";
                case ApartmentObject.Dishes:
                    return "Two tea stains. One cup has a chip on the handle. Megan used to hook her thumb into it.";
                case ApartmentObject.Tree:
                    return "Megan painted this. On the back, in her writing, 'Same time next Thursday, Mum. I'll bring the biscuits.'";
                case ApartmentObject.Clock:
                    return "Five minutes fast. Mum used to say it was the only reason I ever caught the bus.";
                case ApartmentObject.Fruit:
                    return "She still bought the greenest bananas in the shop. Said she'd eat them when they were ready.";
                case ApartmentObject.Photo:
                    return "Still crooked. I straightened it every time I came over. She always put it back.";
                case ApartmentObject.Lamp:
                    return "Timer set to shut off at ten. The override is taped down. She used the good tape from the kitchen drawer.";
                case ApartmentObject.Shelf:
                    return "Same chip on the little bust's nose. I knocked it over once. She told me it looked better that way.";
                case ApartmentObject.Letter:
                    return "Under the cushion: \"The late shift again? I still hear your key in the lock around two.\" I used to turn the key as slowly as I could.";
                default:
                    return "";
            }
        }

        public void Submit(ApartmentObject first, ApartmentObject second, Deduction deduction)
        {
            if (State != ApartmentState.Investigating || Resolved || first == second ||
                !HasEvidence(first) || !HasEvidence(second))
                return;

            ApartmentObject clueA = Bedroom ? ApartmentObject.KeepsakeBox : Kitchen ? ApartmentObject.Dishes : ApartmentObject.Lamp;
            ApartmentObject clueB = Bedroom ? ApartmentObject.Drawer : Kitchen ? ApartmentObject.Tree : ApartmentObject.Letter;
            bool matches = (first == clueA && second == clueB) || (first == clueB && second == clueA);
            if (matches && deduction == (Bedroom ? Deduction.OurDrawing : Kitchen ? Deduction.TeaWithSister : Deduction.SheWasWaitingUp))
            {
                Resolved = true;
                Message = Bedroom ? "The lid catches on something. There's a corner of paper sticking out of the box."
                    : Kitchen ? "Every Thursday while I was at work. There's her mug, right where she used to leave it."
                    : "I thought I was letting myself in. The deadbolt clicks. Something glints on the shelf.";
                return;
            }

            WrongDeductions++;
            if (WrongDeductions >= MaxWrongDeductions)
            {
                State = ApartmentState.Lost;
                Message = Bedroom ? "The clock stops. I hear Megan's tune again, humming from under the bed."
                    : Kitchen ? "The window's shut. I can feel the wind on my face."
                    : "The leaves curl. Then the lamp goes out. Alex reaches for the lock in the dark.";
            }
            else if (Bedroom)
                Message = WrongDeductions == 1 ? "A cloud passes the window. The ticking gets louder."
                    : "The drawer slides open. There's a dent in Mum's pillow. I just watched it form.";
            else if (Kitchen)
                Message = WrongDeductions == 1 ? "That crack in the window. Was it there when I came in?"
                    : "Megan painted those leaves red. Every single one.";
            else
            {
                Message = WrongDeductions == 1
                    ? "The explanation doesn't hold. The light isn't reaching the far wall anymore."
                    : "The explanation doesn't hold. Alex could swear the paint above the shelf was smooth a moment ago.";
            }
        }
    }
}
