using SharpMinx.data.models;

namespace SharpMinx.data.builders
{
    public class KilominxBuilder : MinxBuilder
    {

        private List<string> BuildFace(string elem) 
        {
            List<string> face = [];
            for (int i = 0; i < 5; i++)
                face.Add(elem);
            return face;
        }

        public Kilominx Build() 
        {
            return new Kilominx(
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
