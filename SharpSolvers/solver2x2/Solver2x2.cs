namespace SharpSolvers.solver2x2;

using SharpCube.data;

public class Solver2x2
{
    private StartHandler StartHandler;

    public Solver2x2()
    {
        this.StartHandler = new StartHandler();
    }

    public Cube Solve(Cube cube)
    {
        cube = this.StartHandler.Handle(cube);
        return cube;
    }

}
