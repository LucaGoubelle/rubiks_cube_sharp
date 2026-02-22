namespace SharpSolvers.solverHelpers;

public class CubeAlgorithms
{
    //BASICS
    public static string SEXY_MOVES = "R U R' U'";
    public static string ELEVATOR = "R U R' U' R U R' U' R U R' U'";
    public static string THREE_MOVES = "R U R'";
    public static string EDGE_CONTROL = "R' F R F'";
    public static string LEFT_BELGIUM = "U' L' U L U F U' F'";
    public static string RIGHT_BELGIUM = "U R U' R' U' F' U F";
    public static string FRIENDS = "R U' L' U R' U' L U";

    //OLLs
    public static string SUNE_ORIENT = "R U R' U R U2 R'";
    public static string ANTISUNE_ORIENT = "R U2 R' U' R U' R'";
    public static string U_ORIENT = "R2 D R' U2 R D' R' U2 R'";
    public static string T_ORIENT = "Rw U R' U' L' U R U' x'";
    public static string L_ORIENT = "Lw' U R D' R' U' R D x'";
    public static string H_ORIENT = "F R U R' U' R U R' U' R U R' U' F'";
    public static string PI_ORIENT = "R U2 R2 U' R2 U' R2 U2 R";

    //PLLs
    public static string T_PERM = "R U R' U' R' F R2 U' R' U' R U R' F'";
    public static string J_PERM = "R U R' F' R U R' U' R' F R2 U' R' U'";
    public static string Y_PERM = "F R U' R' U' R U R' F' R U R' U' R' F R F'";
}
