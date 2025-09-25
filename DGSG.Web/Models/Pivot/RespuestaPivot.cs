using System.Collections.Generic;
using System.Dynamic;

namespace DGSG.Web.Models.Pivot
{
    public class RespuestaPivot
    {
        public RespuestaPivot()
        {
            facet = new ExpandoObject();
            Items = new List<Item>();
        }
        public ExpandoObject facet { get; set; }
        public List<Item> Items { get; set; }
    }
}
