using System.Collections.Generic;

namespace DGSG.Web.Models.Pivot
{
    public class FacetPropiedades
    {
        public FacetPropiedades()
        {
            Orders = new List<PivotOrder>();
        }
        public string Type { get; set; }
        public bool IsFilterVisible { get; set; }
        public bool IsWordWheelVisible { get; set; }
        public bool IsMetaDataVisible { get; set; }
        public List<PivotOrder> Orders { get; set; }
    }
}