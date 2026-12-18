namespace SharpSolvers.solverHelpers;

using SharpCube.data;

public class Corner2Seeker
{
    private readonly Cube2x2Scanner Scanner;

    public Corner2Seeker()
    {
        this.Scanner = new Cube2x2Scanner();
    }

    public string SeekCorner(Cube cube, List<string> possibilities)
    {   
        string targetedOrient = "";
        string targetedColors = "";
        Dictionary<string, string> corners = this.Scanner.ScanCorners(cube);
        foreach(KeyValuePair<string, string> kvp in corners)
        {
            if (possibilities.Contains(kvp.Value))
            {
                targetedOrient = kvp.Key;
                targetedColors = kvp.Value;
                break;
            }
        }
        return targetedOrient+"::"+targetedColors;
    }

}
