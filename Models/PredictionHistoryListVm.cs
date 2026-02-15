using System.Collections.Generic;

namespace CarsCS.Models
{
    public class PredictionHistoryListVm
    {
        public List<PredictionHistory> Items { get; set; } = new();

        public string? Search { get; set; }
        public string? Sort { get; set; }   
    }
}
