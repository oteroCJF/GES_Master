using System.Collections.Generic;

namespace DGSG.Web.Models.Graficas
{
    public class ChartBar
    {
        public ChartBar()
        {
            Datasets = new List<datasetBar>();
            Labels = new List<string>();
        }
        public string Type { get; set; }
        public List<datasetBar> Datasets { get; set; }
        public List<string> Labels { get; set; }
    }
}
