namespace SharpMinx.data.models
{
    public class Kilominx : Minx
    {
        public List<string> Up;
        public List<string> Front;
        public List<string> Left;
        public List<string> Right;
        public List<string> DownLeft;
        public List<string> DownRight;

        public List<string> AbsLeft;
        public List<string> AbsRight;
        public List<string> BackLeft;
        public List<string> BackRight;
        public List<string> Back;
        public List<string> Down;

        public Kilominx(
            List<string> Up,
            List<string> Front,
            List<string> Left,
            List<string> Right,
            List<string> DownLeft,
            List<string> DownRight,

            List<string> AbsLeft,
            List<string> AbsRight,
            List<string> BackLeft,
            List<string> BackRight,
            List<string> Back,
            List<string> Down
        )
        {
            this.Up = Up;
            this.Front = Front;
            this.Left = Left;
            this.Right = Right;
            this.DownLeft = DownLeft;
            this.DownRight = DownRight;
            this.AbsLeft = AbsLeft;
            this.AbsRight = AbsRight;
            this.BackLeft = BackLeft;
            this.BackRight = BackRight;
            this.Back = Back;
            this.Down = Down;
        }

    }
}
