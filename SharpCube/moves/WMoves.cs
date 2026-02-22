namespace SharpCube.moves;

using SharpCube.data;

public class WMoves
{
    public Cube MoveUw(Cube cube, int layers = 2)
    {
        int size = cube.Up.Count;
        cube.Up = RotateHelpers.Rotate(cube.Up);

        List<List<string>> newFront = RotateHelpers.GenEmptyFace(size);
        List<List<string>> newLeft = RotateHelpers.GenEmptyFace(size);
        List<List<string>> newRight = RotateHelpers.GenEmptyFace(size);
        List<List<string>> newBack = RotateHelpers.GenEmptyFace(size);

        for(int j=0;j<layers;j++)
            for(int i = 0; i < size; i++)
            {
                newFront[j][i] = cube.Right[j][i];
                newRight[j][i] = cube.Back[j][i];
                newLeft[j][i] = cube.Front[j][i];
                newBack[j][i] = cube.Left[j][i];
            }

        cube.Front = RotateHelpers.Transfert(cube.Front, newFront);
        cube.Left = RotateHelpers.Transfert(cube.Left, newLeft);
        cube.Right = RotateHelpers.Transfert(cube.Right, newRight);
        cube.Back = RotateHelpers.Transfert(cube.Back, newBack);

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
