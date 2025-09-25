using System.Collections.Generic;

namespace DGSG.Web.Models.Graficas
{
    public class datasetLine
    {
        public datasetLine()
        {
            fill = false;
            data = new List<int>();
            LineTension = 0;
        }
        public string label { get; set; }
        public bool fill { get; set; }
        public List<int> data { get; set; }
        public int LineTension { get; set; }
    }
}
