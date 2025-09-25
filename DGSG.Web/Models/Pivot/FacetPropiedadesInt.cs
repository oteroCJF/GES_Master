using System.Collections.Generic;

namespace DGSG.Web.Models.Pivot
{
    public class FacetPropiedadesInt
    {
        public FacetPropiedadesInt()
        {
            Orders = new List<PivotOrderInt>();
        }
        public string Type { get; set; }
        public bool IsFilterVisible { get; set; }
        public bool IsWordWheelVisible { get; set; }
        public bool IsMetaDataVisible { get; set; }
        public List<PivotOrderInt> Orders { get; set; }
    }
}
