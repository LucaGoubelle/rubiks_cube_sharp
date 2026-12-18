using SharpMinx.data.builders;

namespace SharpMinx.data
{
    public class MinxBuilderFactory
    {

        public MinxBuilder Make(string typePuzzle)
        {
            return typePuzzle switch
            {
                "kilominx" => new KilominxBuilder(),
                "megaminx" => new MegaminxBuilder(),
                "masterKilominx" => new MasterKilominxBuilder(),
                _ => new MegaminxBuilder(),
            };
        }

    }
}
