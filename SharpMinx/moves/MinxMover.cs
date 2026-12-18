using SharpMinx.data.models;
// @author: LucaGoubelle

namespace SharpMinx.moves
{
    public abstract class MinxMover
    {
        public abstract Minx SimpleMove(Minx minx, string mv);

        public Minx MultiMoves(Minx minx, string mvs) 
        {
            try
            {
                string[] arrMvs = mvs.Split(' ');
                foreach(string mv in arrMvs)
                    minx = this.SimpleMove(minx, mv);
                return minx;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw new Exception(e.Message);
            }
        }

    }
}
