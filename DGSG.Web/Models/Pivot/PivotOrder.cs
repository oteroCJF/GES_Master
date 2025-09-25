using System.Collections.Generic;
using System.Dynamic;

namespace DGSG.Web.Models.Pivot
{
    public class PivotOrder
    {
        public PivotOrder()
        {
            Order = new List<string>();
        }

        public string Name { get; set; }
        public List<string> Order { get; set; }
    }
}
