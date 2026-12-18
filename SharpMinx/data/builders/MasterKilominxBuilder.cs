using SharpMinx.data.models;

namespace SharpMinx.data.builders
{
    public class MasterKilominxBuilder : MinxBuilder
    {
        private List<List<string>> BuildFace(string elem)
        {
            List<List<string>> face = [];
            List<string> ring1 = [];
            for (int i = 0; i < 15; i++)
                ring1.Add(elem);
            List<string> ring2 = [];
            for (int i = 0; i < 5;i++)
                ring2.Add(elem);
            face.Add(ring1);
            face.Add(ring2);
            return face;
        }

        public MasterKilominx Build()
        {
            return new MasterKilominx(
                this.BuildFace("grey"),
                this.BuildFace("magenta"),
                this.BuildFace("lime"),
                this.BuildFace("beige"),
                this.BuildFace("blue"),
                this.BuildFace("red"),
                this.BuildFace("yellow"),
                this.BuildFace("green"),
                this.BuildFace("orange"),
                this.BuildFace("cyan"),
                this.BuildFace("purple"),
                this.BuildFace("white")
            );
        }
    }
}
