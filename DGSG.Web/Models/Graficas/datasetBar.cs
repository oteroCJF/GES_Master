using System.Collections.Generic;

namespace DGSG.Web.Models.Graficas
{
    public class datasetBar
    {
        public datasetBar()
        {
            Data = new List<int>();
        }
        public string Label { get; set; }
        public List<int> Data { get; set; }
    }
}
