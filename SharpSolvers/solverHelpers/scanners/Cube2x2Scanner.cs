namespace SharpSolvers.solverHelpers;

using SharpCube.data;

public class Cube2x2Scanner
{
    public string ScanCorner(Cube cube, string orient)
    {
        Dictionary<string, string> hmap = new Dictionary<string, string>();
        int last = cube.Front.Count - 1;

        hmap.Add("up_front_right", cube.Up[last][last]+"_"+cube.Front[0][last]+"_"+cube.Right[0][0]);
        hmap.Add("up_front_left", cube.Up[last][0]+"_"+cube.Front[0][0]+"_"+cube.Left[0][last]);
        hmap.Add("up_back_left", cube.Up[0][0]+"_"+cube.Back[0][last]+"_"+cube.Left[0][0]);
        hmap.Add("up_back_right", cube.Up[0][last]+"_"+cube.Back[0][0]+"_"+cube.Right[0][last]);

        hmap.Add("down_front_left", cube.Down[0][0]+"_"+cube.Front[last][0]+"_"+cube.Left[last][last]);
        hmap.Add("down_front_right", cube.Down[0][last]+"_"+cube.Front[last][last]+"_"+cube.Right[last][0]);
        hmap.Add("down_back_right", cube.Down[last][last]+"_"+cube.Back[last][0]+""+cube.Right[last][last]);
        hmap.Add("down_back_left", cube.Down[last][0]+"_"+cube.Back[last][last]+"_"+cube.Left[last][0]);

        return hmap.ContainsKey(orient) ? hmap[orient] : "???";
    }

    public Dictionary<string, string> ScanCorners(Cube cube)
    {
        Dictionary<string, string> hmap = new Dictionary<string, string>();

        hmap.Add("up_front_right", this.ScanCorner(cube, "up_front_right"));
        hmap.Add("up_front_left", this.ScanCorner(cube, "up_front_left"));
        hmap.Add("up_back_left", this.ScanCorner(cube, "up_back_left"));
        hmap.Add("up_back_right", this.ScanCorner(cube, "up_back_right"));

        hmap.Add("down_front_left", this.ScanCorner(cube, "down_front_left"));
        hmap.Add("down_front_right", this.ScanCorner(cube, "down_front_right"));
        hmap.Add("down_back_right", this.ScanCorner(cube, "down_back_right"));
        hmap.Add("down_back_left", this.ScanCorner(cube, "down_back_left"));

        return hmap;
    }
}
