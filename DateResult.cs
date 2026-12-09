using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_DateNormalizer.Models
{
    public class DateResult
    {
        public string OriginalText { get; set; } = string.Empty;

        public string Day { get; set; } = string.Empty;

        public string Month { get; set; } = string.Empty;

        public string NormalizedDate { get; set; } = string.Empty;

        public string NormalizedText { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}