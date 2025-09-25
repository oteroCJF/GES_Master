using System.Collections.Generic;

namespace DGSG.Web.Models.Pivot
{
    public class PivotOrderInt
    {
        public PivotOrderInt()
        {
            Order = new List<int>();
        }

        public string Name { get; set; }
        public List<int> Order { get; set; }
    }
}
