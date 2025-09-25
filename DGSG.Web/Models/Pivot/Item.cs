using System.Dynamic;

namespace DGSG.Web.Models.Pivot
{
    public class Item
    {
        public Item()
        {
            Facets = new ExpandoObject();
        }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Href { get; set; }
        public ExpandoObject Facets { get; set; }
    }
}