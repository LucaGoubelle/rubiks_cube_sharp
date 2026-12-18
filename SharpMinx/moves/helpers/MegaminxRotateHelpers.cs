// @author: LucaGoubelle
namespace SharpMinx.moves.helpers
{
    public class MegaminxRotateHelpers
    {
        public List<List<string>> GenEmptyFace()
        {
            return [["","","","","", "", "", "", "", ""], [""]];
        }

        public List<List<string>> CopyFace(List<List<string>> face)
        {
            return [
                [
                    face[0][0], face[0][1], face[0][2], face[0][3], face[0][4], 
                    face[0][5], face[0][6], face[0][7], face[0][8], face[0][9]
                ], 
                [
                    face[1][0]
                ]
            ];
        }

        public List<List<string>> Rotate(List<List<string>> face)
        {
            List<List<string>> newFace = this.GenEmptyFace();

            newFace[0][0] = face[0][8];
            newFace[0][1] = face[0][9];
            newFace[0][2] = face[0][0];
            newFace[0][3] = face[0][1];
            newFace[0][4] = face[0][2];
            newFace[0][5] = face[0][3];
            newFace[0][6] = face[0][4];
            newFace[0][7] = face[0][5];
            newFace[0][8] = face[0][6];
            newFace[0][9] = face[0][7];

            newFace[1][0] = face[1][0];

            return newFace;
        }

        public List<List<string>> RotateAsync(List<List<string>> face)
        {
            List<List<string>> newFace = this.GenEmptyFace();

            newFace[0][0] = face[0][2];
            newFace[0][1] = face[0][3];
            newFace[0][2] = face[0][4];
            newFace[0][3] = face[0][5];
            newFace[0][4] = face[0][6];
            newFace[0][5] = face[0][7];
            newFace[0][6] = face[0][8];
            newFace[0][7] = face[0][9];
            newFace[0][8] = face[0][0];
            newFace[0][9] = face[0][1];

            newFace[1][0] = face[1][0];

            return newFace;
        }

        public List<List<string>> RotateTwice(List<List<string>> face)
        {
            for (int i = 0; i < 2; i++)
                face = this.Rotate(face);
            return face;
        }

        public List<List<string>> RotateTwiceAsync(List<List<string>> face)
        {
            for (int i = 0; i < 2; i++)
                face = this.RotateAsync(face);
            return face;
        }

        public List<List<string>> Transfert(List<List<string>> face, List<List<string>> newFace)
        {
            for (int i = 0; i < face[0].Count; i++)
                face[0][i] = (!newFace[0][i].Equals("")) ? newFace[0][i] : face[0][i];
            face[1][0] = (!newFace[1][0].Equals("")) ? newFace[1][0] : face[1][0];
            return face;
        }

    }
}
