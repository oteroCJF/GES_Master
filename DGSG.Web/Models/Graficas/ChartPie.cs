using System.Collections.Generic;

namespace DGSG.Web.Models.Graficas
{
    public class ChartPie
    {
        public ChartPie()
        {
            Datasets = new List<datasets>();
            Labels = new List<string>();

        }
        public string Type { get; set; }
        public List<datasets> Datasets { get; set; }
        public List<string> Labels { get; set; }
    }
}
