using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Lab7_DateNormalizer.Services
{
    public class DateValidator
    {
        private const int ValidationYear = 2025;

        public bool TryValidate(
            string day,
            string month,
            out string normalizedDate)
        {
            normalizedDate = string.Empty;

            string dateText = $"{day}-{month}-{ValidationYear}";

            bool isValid = DateOnly.TryParseExact(
                dateText,
                "d-MMM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date);

            if (!isValid)
            {
                return false;
            }

            normalizedDate = date.ToString(
                "dd-MMM",
                CultureInfo.InvariantCulture);

            return true;
        }
    }
}