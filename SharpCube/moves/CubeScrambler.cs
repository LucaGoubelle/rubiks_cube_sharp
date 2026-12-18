namespace SharpCube.moves;
//@author: LucaGoubelle

using SharpCube.data;
using SharpCube.exceptions;

public class CubeScrambler
{
    private readonly CubeMover Mover;

    public CubeScrambler()
    {
        this.Mover = new CubeMover();
    }

    public Cube Scramble(Cube cube)
    {
        return cube.Front.Count switch
        {
            2 => this.ScrambleCube(cube),
            3 => this.ScrambleCube(cube),
            4 => this.ScrambleBigCube(cube),
            5 => this.ScrambleBigCube(cube),
            6 => this.ScrambleHugeCube(cube),
            7 => this.ScrambleHugeCube(cube),
            _ => cube,
        };
    }

    private Cube ScrambleCube(Cube cube)
    {
        try
        {
            string[] scrambles =
            [
                "U' R2 F U F2 R U2 F' R U2 F R' F R F U2 F U' F2 R2 F2 U2 F' U2 R",
                "U F U2 R2 F R' F2 R2 F2 U R2 F' R2 U R2 F U2 F2 U2 F2 R' F' U2 F2 U2",
                "F' R2 F2 R2 U' F R U2 F R2 F R' U2 R' U F' U2 F2 U' F' R2 U' F2 U2 R2",
                "U R' F R2 F2 R' F' R2 U F' R2 U R' F2 U' R2 U' R' U' F2 R F' R2 U R'",
                "U' F' U' F' R2 F2 U' R2 U F' U2 F2 U' F U R U2 F' R F' U R' F' R' U'"
            ];
            Random rnd = new();
            int randint = rnd.Next(scrambles.Length);
            string scrambling = scrambles[randint];
            cube = this.Mover.MultiMoves(cube, scrambling);
            return cube;
        } catch(Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new CubeScramblerException("ERR: Something failed in CubeScrambler::ScrambleCube(Cube cube);");
        }
    }

    private Cube ScrambleBigCube(Cube cube)
    {
        try
        {
            string scrambling = "R' F R' Fw Uw Rw2 F2 Uw2 Fw' R F Uw' Rw F U' Rw F' U' Fw Uw' F R U2 Fw Rw2 F U F2 U' Rw";
            scrambling += " Uw2 F R' F2 R2 F' Uw' Rw F' R' Fw2 U' F2 R' U F' Uw' Fw2 Uw' Rw2 Fw Uw R2 Fw2 U Rw U2 Fw2 U2 Fw";
            cube = this.Mover.MultiMoves(cube, scrambling);
            return cube;
        }
        catch(Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new CubeScramblerException("ERR: Something failed in CubeScrambler::ScrambleBigCube(Cube cube);");
        }
    }

    private Cube ScrambleHugeCube(Cube cube) 
    {
        try
        {
            string scrambling = "F2 Uww' Dww2 B2 Rw Dw Uw' R' Lww2 F2 Lww' Bw U2 Bw2 D' Lww' Dw2 B' Dww L2 Fw Rw2 Fw2 B' ";
            scrambling += "Lww2 U2 Dw Fww' Dw' Rw Uw' Dw' Lww Uww2 D2 Fw U' Fww' Uw2 Fw' Dw' Uww2 F' B' Rw Dww R2 Fww Rww2 ";
            scrambling += "Lw Dww' Fww2 Bww' U2 Lww2 Fww2 D' Bww2 Dww' Bww' R2 B Uww Dww' Bw Rww Dw Uww Rww2 L U' Rww2 U Rww ";
            scrambling += "D2 U Fww2 Uww' Dww' Rww2 F' Dw' Fww Uww' Dw' L2 Bww2 L' B' U2 ";
            cube = this.Mover.MultiMoves(cube, scrambling);
            return cube;
        } catch (Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new CubeScramblerException("ERR: Something failed in CubeScrambler::ScrambleHugeCube();");
        }
    }

}