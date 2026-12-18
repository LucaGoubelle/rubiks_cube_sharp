namespace SharpMinx.data.models
{
    public class MasterKilominx : Minx
    {
        public List<List<string>> Up;
        public List<List<string>> Front;
        public List<List<string>> Left;
        public List<List<string>> Right;
        public List<List<string>> DownLeft;
        public List<List<string>> DownRight;

        public List<List<string>> AbsLeft;

        public List<List<string>> AbsRight;
        public List<List<string>> BackLeft;
        public List<List<string>> BackRight;
        public List<List<string>> Back;
        public List<List<string>> Down;

        public MasterKilominx(
            List<List<string>> Up,
            List<List<string>> Front,
            List<List<string>> Left,
            List<List<string>> Right,
            List<List<string>> DownLeft,
            List<List<string>> DownRight,

            List<List<string>> AbsLeft,
            List<List<string>> AbsRight,
            List<List<string>> BackLeft,
            List<List<string>> BackRight,
            List<List<string>> Back,
            List<List<string>> Down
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
