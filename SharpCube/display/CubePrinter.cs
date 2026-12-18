namespace SharpCube.display;

using SharpCube.data;
using SharpCube.exceptions;

public class CubePrinter
{
    private readonly Dictionary<string, string> hmap;

    public CubePrinter()
    {
        this.hmap = new Dictionary<string, string>
        {
            ["green"] = "\x1b[42m \x1b[0m",
            ["red"] = "\x1b[41m \x1b[0m",
            ["yellow"] = "\x1b[43m \x1b[0m",
            ["blue"] = "\x1b[44m \x1b[0m",
            ["orange"] = "\x1b[45m \x1b[0m",
            ["white"] = "\x1b[47m \x1b[0m"
        };
    }

    public void PrintCube(Cube cube)
    {
        try
        {
            List<string> content = [];
            foreach(List<string> row in cube.Up)
                content.Add(this.GenRowUpDown(row));
            for(int i=0;i<cube.Front.Count;i++)
                content.Add(this.GenRowLFRB(cube.Left[i], cube.Front[i], cube.Right[i], cube.Back[i]));
            foreach(List<string> row in cube.Down)
                content.Add(this.GenRowUpDown(row));
            Console.WriteLine(string.Join("", content));  
        } catch(Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new CubeDisplayException("ERR: Something failed in CubePrinter::PrintCube(Cube cube);");
        }
    }

    private string GenRowUpDown(List<string> row)
    {
        List<string> content = [];
        for(int i = 0; i < row.Count; i++)
            content.Add(" ");
        foreach(string elem in row)
            content.Add(this.hmap[elem]);
        content.Add("\n");
        return string.Join("", content);
    }

    private string GenRowLFRB(List<string> rowL, List<string> rowF, List<string> rowR, List<string> rowB)
    {
        List<string> content = [];
        foreach(string elem in rowL)
            content.Add(this.hmap[elem]);
        foreach(string elem in rowF)
            content.Add(this.hmap[elem]);
        foreach(string elem in rowR)
            content.Add(this.hmap[elem]);
        foreach(string elem in rowB)
            content.Add(this.hmap[elem]);
        content.Add("\n");
        return string.Join("", content);
    }

}