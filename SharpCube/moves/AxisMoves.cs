namespace SharpCube.moves;

using SharpCube.data;

public class AxisMoves : CubeMoves
{
    public Cube MoveY(Cube cube)
    {
        cube.Up = this.rotateHelpers.Rotate(cube.Up);
        cube.Down = this.rotateHelpers.RotateAsync(cube.Down);

        List<List<string>> newFront = this.rotateHelpers.CopyFace(cube.Right);
        List<List<string>> newBack = this.rotateHelpers.CopyFace(cube.Left);
        List<List<string>> newRight = this.rotateHelpers.CopyFace(cube.Back);
        List<List<string>> newLeft = this.rotateHelpers.CopyFace(cube.Front);

        cube.Front = this.rotateHelpers.Transfert(cube.Front, newFront);
        cube.Right = this.rotateHelpers.Transfert(cube.Right, newRight);
        cube.Back = this.rotateHelpers.Transfert(cube.Back, newBack);
        cube.Left = this.rotateHelpers.Transfert(cube.Left, newLeft);

        return cube;
    }

    public Cube MoveYPrime(Cube cube)
    {
        for(int i=0;i<3;i++)
            cube = this.MoveY(cube);
        return cube;
    }

    public Cube MoveY2(Cube cube)
    {
        for(int i=0;i<2;i++)
            cube = this.MoveY(cube);
        return cube;
    }

    public Cube MoveX(Cube cube)
    {
        cube.Right = this.rotateHelpers.Rotate(cube.Right);
        cube.Left = this.rotateHelpers.RotateAsync(cube.Left);

        List<List<string>> newFront = this.rotateHelpers.CopyFace(cube.Down);
        List<List<string>> newUp = this.rotateHelpers.CopyFace(cube.Front);
        List<List<string>> newBack = this.rotateHelpers.RotateTwice(this.rotateHelpers.CopyFace(cube.Up));
        List<List<string>> newDown = this.rotateHelpers.RotateTwice(this.rotateHelpers.CopyFace(cube.Back));

        cube.Front = this.rotateHelpers.Transfert(cube.Front, newFront);
        cube.Up = this.rotateHelpers.Transfert(cube.Up, newUp);
        cube.Back = this.rotateHelpers.Transfert(cube.Back, newBack);
        cube.Down = this.rotateHelpers.Transfert(cube.Down, newDown);

        return cube;
    }

    public Cube MoveXPrime(Cube cube)
    {
        for(int i=0;i<3;i++)
            cube = this.MoveX(cube);
        return cube;
    }

    public Cube MoveX2(Cube cube)
    {
        for(int i=0;i<2;i++)
            cube = this.MoveX(cube);
        return cube;
    }

    public Cube MoveZ(Cube cube)
    {
        cube.Front = this.rotateHelpers.Rotate(cube.Front);
        cube.Back = this.rotateHelpers.RotateAsync(cube.Back);

        List<List<string>> newUp = this.rotateHelpers.Rotate(this.rotateHelpers.CopyFace(cube.Left));
        List<List<string>> newRight = this.rotateHelpers.Rotate(this.rotateHelpers.CopyFace(cube.Up));
        List<List<string>> newLeft = this.rotateHelpers.Rotate(this.rotateHelpers.CopyFace(cube.Down));
        List<List<string>> newDown = this.rotateHelpers.Rotate(this.rotateHelpers.CopyFace(cube.Right));

        cube.Up = this.rotateHelpers.Transfert(cube.Up, newUp);
        cube.Right = this.rotateHelpers.Transfert(cube.Right, newRight);
        cube.Left = this.rotateHelpers.Transfert(cube.Left, newLeft);
        cube.Down = this.rotateHelpers.Transfert(cube.Down, newDown);

        return cube;
    }

    public Cube MoveZPrime(Cube cube)
    {
        for(int i=0;i<3;i++)
            cube = this.MoveZ(cube);
        return cube;
    }

    public Cube MoveZ2(Cube cube)
    {
        for(int i=0;i<2;i++)
            cube = this.MoveZ(cube);
        return cube;
    }
    
}
