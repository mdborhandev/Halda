using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Halda.Core.DTO.FilterDTO
{
    public class FilterDTO
    {

        public class FilterRequestDTO
        {
            public string TableName { get; set; }
            public Dictionary<string, string> Filters { get; set; } // ColumnName -> FilterValue
        }

        public class FilterField
        {
            public List<string> Values { get; set; } = new List<string>();
            public string Operator { get; set; } = "Or";
        }

        public class FilterRequest
        {
            public Dictionary<string, FilterCriteria> Filters { get; set; }
        }

        public class FilterCriteria
        {
            [JsonPropertyName("values")] // Map JSON property "values" to this property
            public List<string> Values { get; set; } = new List<string>();

            [JsonPropertyName("operator")] // Map JSON property "operator" to this property
            public string Operator { get; set; }
        }

        //public class FilterModel
        //{
        //    public string Operator { get; set; }
        //    public string[] Values { get; set; }
        //}

        //public class FilterData
        //{
        //    public Dictionary<string, FilterModel> Filters { get; set; }
        //}
    }
}
