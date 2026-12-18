namespace SharpCube.data;

using SharpCube.exceptions;


public class DSVSaveHandler
{
    private string DumpFace(List<List<string>> face)
    {
        List<string> content = [];
        int size = face.Count;
        for(int i=0;i<size;i++){
            for(int j=0;j<size;j++)
            {
                content.Add(face[i][j]);
                content.Add((j==size-1) ? "" : ",");
            }
            content.Add((i==size-1) ? "" : ";");
        }
        content.Add("\n");
        return string.Join("", content);
    }

    public string Dump(Cube cube, string filepath)
    {
        try
        {    
            List<string> content = [];
            content.Add(this.DumpFace(cube.Back));
            content.Add(this.DumpFace(cube.Up));
            content.Add(this.DumpFace(cube.Front));
            content.Add(this.DumpFace(cube.Left));
            content.Add(this.DumpFace(cube.Right));
            content.Add(this.DumpFace(cube.Down));
            File.WriteAllText(filepath, string.Join("", content));
            return "success !";
        } catch(Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new DSVSaveHandlerException("ERR: Something failed in DSVSaveHandlerException::Dump(Cube cube, string filepath);");
        }
    }

    private List<List<string>> LoadFace(string line)
    {
        List<List<string>> face = new List<List<string>>();
        string[] rows = line.Split(';');
        foreach(string row in rows)
        {
            string[] cols = row.Split(',');
            face.Add([.. cols]);
        }
        return face;
    }

    public Cube Load(string filepath)
    {
        try
        {    
            string raw = File.ReadAllText(filepath);
            string[] lines = raw.Split('\n');
            return new Cube(
                this.LoadFace(lines[0]), this.LoadFace(lines[1]), this.LoadFace(lines[2]),
                this.LoadFace(lines[3]), this.LoadFace(lines[4]), this.LoadFace(lines[5])
            );
        } catch(Exception exc)
        {
            Console.WriteLine(exc.Message);
            throw new DSVSaveHandlerException("ERR: Something failed in DSVSaveHandler::Load(string filepath);");
        }
    }

}
