using System.Collections.Generic;

namespace SoundOfSilence
{
    public enum ApartmentObject { Photo, Letter, Lamp, Shelf, Door, Keys }
    public enum ApartmentState { Title, Prologue, Investigating, Lost, Escaped }
    public enum Deduction { SheWantedItToLookOccupied, SheWasWaitingUp, SheForgot }

    public sealed class MemoryJourney
    {
        public const int MaxWrongDeductions = 3;
        private readonly HashSet<ApartmentObject> evidence = new HashSet<ApartmentObject>();

        public ApartmentState State { get; private set; }
        public bool Resolved { get; private set; }
        public int WrongDeductions { get; private set; }
        public int EvidenceCount => evidence.Count;
        public string Message { get; private set; }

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

        public void Begin()
        {
            evidence.Clear();
            State = ApartmentState.Investigating;
            Resolved = false;
            WrongDeductions = 0;
            Message = "The funeral ended hours ago. It's past midnight, and the lamp is still burning.";
        }

        public bool HasEvidence(ApartmentObject item) => evidence.Contains(item);

        public void Inspect(ApartmentObject item)
        {
            if (State != ApartmentState.Investigating)
                return;

            if (item == ApartmentObject.Keys)
            {
                if (Resolved)
                    Message = "Her keys. The brass one is worn smooth where she always held it.";
                return;
            }

            if (item == ApartmentObject.Door)
            {
                if (Resolved)
                {
                    State = ApartmentState.Escaped;
                    Message = "By morning, he could see the room without the lamp.";
                }
                else
                {
                    Message = "The deadbolt slides back. When Alex lets go, he hears it slide into place by itself.";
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

            bool lampAndLetter = (first == ApartmentObject.Lamp && second == ApartmentObject.Letter) ||
                                 (first == ApartmentObject.Letter && second == ApartmentObject.Lamp);
            if (lampAndLetter && deduction == Deduction.SheWasWaitingUp)
            {
                Resolved = true;
                Message = "I thought I was letting myself in. The deadbolt clicks. Something glints on the shelf.";
                return;
            }

            WrongDeductions++;
            if (WrongDeductions >= MaxWrongDeductions)
            {
                State = ApartmentState.Lost;
                Message = "The leaves curl. Then the lamp goes out. Alex reaches for the lock in the dark.";
            }
            else
            {
                Message = WrongDeductions == 1
                    ? "The explanation doesn't hold. The light isn't reaching the far wall anymore."
                    : "The explanation doesn't hold. Alex could swear the paint above the shelf was smooth a moment ago.";
            }
        }
    }
}
