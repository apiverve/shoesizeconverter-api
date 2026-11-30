using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.ShoeSizeConverter
{
    /// <summary>
    /// Query options for the Shoe Size Converter API
    /// </summary>
    public class ShoeSizeConverterQueryOptions
    {
        /// <summary>
        /// The shoe size to convert: a number, a fraction (9 1/2, 9½, EU 42 2/3), or a US kids size with its suffix (11C toddler/little kid, 5Y big kid; W or M picks the adult scale)
        /// </summary>
        [JsonProperty("size")]
        public string Size { get; set; }

        /// <summary>
        /// Source region
        /// </summary>
        [JsonProperty("from")]
        public string From { get; set; }

        /// <summary>
        /// Gender sizing
        /// </summary>
        [JsonProperty("gender")]
        public string Gender { get; set; }
    }
}
