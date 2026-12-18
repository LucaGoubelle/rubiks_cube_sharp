namespace SharpCube.moves;

using SharpCube.data;
using SharpCube.exceptions;

public class CubeMover
{
    private readonly STDMoves stdMoves;
    private readonly AxisMoves axisMoves;
    private readonly WMoves wMoves;

    public CubeMover()
    {
        this.stdMoves = new STDMoves();
        this.axisMoves = new AxisMoves();
        this.wMoves = new WMoves();
    }

    public Cube SimpleMove(Cube cube, string mv)
    {
        try
        {
            switch (mv)
            {
                case "U": cube = this.stdMoves.MoveU(cube); break;
                case "U'": cube = this.stdMoves.MoveUPrime(cube); break;
                case "U2": cube = this.stdMoves.MoveU2(cube); break;
                case "D": cube = this.stdMoves.MoveD(cube); break;
                case "D'": cube = this.stdMoves.MoveDPrime(cube); break;
                case "D2": cube = this.stdMoves.MoveD2(cube); break;
                case "L": cube = this.stdMoves.MoveL(cube); break;
                case "L'": cube = this.stdMoves.MoveLPrime(cube); break;
                case "L2": cube = this.stdMoves.MoveL2(cube); break;
                case "R": cube = this.stdMoves.MoveR(cube); break;
                case "R'": cube = this.stdMoves.MoveRPrime(cube); break;
                case "R2": cube = this.stdMoves.MoveR2(cube); break;
                case "F": cube = this.stdMoves.MoveF(cube); break;
                case "F'": cube = this.stdMoves.MoveFPrime(cube); break;
                case "F2": cube = this.stdMoves.MoveF2(cube); break;
                case "Uw": cube = this.wMoves.MoveUw(cube); break;
                case "Uw'": cube = this.wMoves.MoveUwPrime(cube); break;
                case "Uw2": cube = this.wMoves.MoveUw2(cube); break;
                case "y": cube = this.axisMoves.MoveY(cube); break;
                case "y'": cube = this.axisMoves.MoveYPrime(cube); break;
                case "y2": cube = this.axisMoves.MoveY2(cube); break;
                case "x": cube = this.axisMoves.MoveX(cube); break;
                case "x'": cube = this.axisMoves.MoveXPrime(cube); break;
                case "x2": cube = this.axisMoves.MoveX2(cube); break;
                case "z": cube = this.axisMoves.MoveZ(cube); break;
                case "z'": cube = this.axisMoves.MoveZPrime(cube); break;
                case "z2": cube = this.axisMoves.MoveZ2(cube); break;
                default: break;
            }
            return cube;
        } catch(Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new CubeMoverException("ERR: Something failed in CubeMover::SimpleMove(Cube cube, string mv);");
        }
    }

    public Cube MultiMoves(Cube cube, string mvs)
    {
        try
        {
            string[] mvArr = mvs.Split(' ');
            foreach(string mv in mvArr)
                cube = this.SimpleMove(cube, mv);
            return cube;
        } catch(Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new CubeMoverException("ERR: Something failed in CubeMover::MultiMoves(Cube cube, string mvs);");
        }
    }
    
}