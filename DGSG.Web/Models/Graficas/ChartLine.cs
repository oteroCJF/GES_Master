using System.Collections.Generic;

namespace DGSG.Web.Models.Graficas
{
    public class ChartLine
    {
        public ChartLine()
        {
            labels = new List<string>();
            datasets = new List<datasetLine>();
        }
        public string Type { get; set; }
        public List<string> labels { get; set; }
        public List<datasetLine> datasets { get; set; }
    }
}