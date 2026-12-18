// @author: LucaGoubelle
namespace SharpMinx.moves.helpers
{
    public class KilominxRotateHelpers
    {
        public List<string> GenEmptyFace()
        {
            return ["", "", "", "", ""];
        }

        public List<string> CopyFace(List<string> face) 
        {
            List<string> newFace = [];
            for(int i=0;i<face.Count;i++)
                newFace.Add(face[i]);
            return newFace;
        }

        public List<string> Rotate(List<string> face)
        {
            List<string> newFace = this.GenEmptyFace();
            newFace[0] = face[4];
            newFace[1] = face[0];
            newFace[2] = face[1];
            newFace[3] = face[2];
            newFace[4] = face[3];
            return newFace;
        }

        public List<string> RotateAsync(List<string> face)
        {
            List<string> newFace = this.GenEmptyFace();
            newFace[0] = face[1];
            newFace[1] = face[2];
            newFace[2] = face[3];
            newFace[3] = face[4];
            newFace[4] = face[0];
            return newFace;
        }

        public List<string> RotateTwice(List<string> face) 
        {
            List<string> newFace = this.Rotate(face);
            return this.Rotate(newFace);
        }

        public List<string> Transfert(List<string> face, List<string> newFace)
        {
            for (int i = 0; i < face.Count; i++)
                face[i] = (!newFace[i].Equals("")) ? newFace[i] : face[i];
            return face;
        }

    }

}
