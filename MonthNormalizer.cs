using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_DateNormalizer.Services
{
    public class MonthNormalizer
    {
        private static readonly Dictionary<string, string> Months =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "January", "Jan" }, { "Jan", "Jan" },
                { "February", "Feb" }, { "Feb", "Feb" },
                { "March", "Mar" }, { "Mar", "Mar" },
                { "April", "Apr" }, { "Apr", "Apr" },
                { "May", "May" },
                { "June", "Jun" }, { "Jun", "Jun" },
                { "July", "Jul" }, { "Jul", "Jul" },
                { "August", "Aug" }, { "Aug", "Aug" },
                { "September", "Sep" }, { "Sept", "Sep" }, { "Sep", "Sep" },
                { "October", "Oct" }, { "Oct", "Oct" },
                { "November", "Nov" }, { "Nov", "Nov" },
                { "December", "Dec" }, { "Dec", "Dec" }
            };

        public bool TryNormalize(string month, out string normalizedMonth)
        {
            return Months.TryGetValue(month, out normalizedMonth!);
        }
    }
}