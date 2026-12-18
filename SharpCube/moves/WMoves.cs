namespace SharpCube.moves;

using SharpCube.data;

public class WMoves : CubeMoves
{
    public Cube MoveUw(Cube cube, int layers = 2)
    {
        int size = cube.Up.Count;
        cube.Up = this.rotateHelpers.Rotate(cube.Up);

        List<List<string>> newFront = this.rotateHelpers.GenEmptyFace(size);
        List<List<string>> newLeft = this.rotateHelpers.GenEmptyFace(size);
        List<List<string>> newRight = this.rotateHelpers.GenEmptyFace(size);
        List<List<string>> newBack = this.rotateHelpers.GenEmptyFace(size);

        for(int j=0;j<layers;j++)
            for(int i = 0; i < size; i++)
            {
                newFront[j][i] = cube.Right[j][i];
                newRight[j][i] = cube.Back[j][i];
                newLeft[j][i] = cube.Front[j][i];
                newBack[j][i] = cube.Left[j][i];
            }

        cube.Front = this.rotateHelpers.Transfert(cube.Front, newFront);
        cube.Left = this.rotateHelpers.Transfert(cube.Left, newLeft);
        cube.Right = this.rotateHelpers.Transfert(cube.Right, newRight);
        cube.Back = this.rotateHelpers.Transfert(cube.Back, newBack);

        return cube;
    }

    public Cube MoveUwPrime(Cube cube, int layers = 2)
    {
        for(int i=0;i<3;i++)
            cube = this.MoveUw(cube, layers);
        return cube;
    }

    public Cube MoveUw2(Cube cube, int layers = 2)
    {
        for(int i=0;i<2;i++)
            cube = this.MoveUw(cube, layers);
        return cube;
    }
    
}
