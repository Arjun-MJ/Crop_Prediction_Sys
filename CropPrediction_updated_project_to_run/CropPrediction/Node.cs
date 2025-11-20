using System.Collections.Generic;

namespace CropPrediction
{
    public class Node
    {
        public List<Node> children { get; set; }
        public string Attribute { get; set; }
        public double Gain { get; set; }
        public string Label { get; set; }
        public string Value;

        public Node()
        {
            children = new List<Node>();
        }
    }
}