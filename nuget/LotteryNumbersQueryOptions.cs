using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.LotteryNumbers
{
    /// <summary>
    /// Query options for the Lottery Numbers API
    /// </summary>
    public class LotteryNumbersQueryOptions
    {
        /// <summary>
        /// The lottery game to lookup: powerball, megamillions, euromillions, or lottomax (mega millions and mega_millions are also accepted)
        /// </summary>
        [JsonProperty("numbers")]
        public string Numbers { get; set; }

        /// <summary>
        /// Optional date for historical lookup (YYYY-MM-DD). Returns the nearest draw within 30 days of this date; history depth varies by game, and a date outside it returns 404 with the covered range.
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// Include number frequency statistics over the last 100 draws
        /// </summary>
        [JsonProperty("stats")]
        public bool? Stats { get; set; }
    }
}
