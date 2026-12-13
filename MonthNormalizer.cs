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
                { "September", "Sep" }, { "Sept", "Sep" },
                { "Sep", "Sep" },
                { "October", "Oct" }, { "Oct", "Oct" },
                { "November", "Nov" }, { "Nov", "Nov" },
                { "December", "Dec" }, { "Dec", "Dec" }
            };

        public bool TryNormalize(
            string month,
            out string normalizedMonth,
            out bool wasCorrected)
        {
            wasCorrected = false;

            if (Months.TryGetValue(month, out normalizedMonth!))
            {
                return true;
            }

            var candidates = Months.Keys
                .Select(name => new
                {
                    Name = name,
                    Distance = LevenshteinDistance(
                        month.ToLowerInvariant(),
                        name.ToLowerInvariant())
                })
                .Where(x => x.Distance <= 1)
                .OrderBy(x => x.Distance)
                .ToList();

            if (candidates.Count == 0)
            {
                normalizedMonth = string.Empty;
                return false;
            }

            int bestDistance = candidates[0].Distance;

            var bestCandidates = candidates
                .Where(x => x.Distance == bestDistance)
                .Select(x => Months[x.Name])
                .Distinct()
                .ToList();

            if (bestCandidates.Count != 1)
            {
                normalizedMonth = string.Empty;
                return false;
            }

            normalizedMonth = bestCandidates[0];
            wasCorrected = true;

            return true;
        }

        private int LevenshteinDistance(string first, string second)
        {
            int[,] matrix = new int[first.Length + 1, second.Length + 1];

            for (int i = 0; i <= first.Length; i++)
                matrix[i, 0] = i;

            for (int j = 0; j <= second.Length; j++)
                matrix[0, j] = j;

            for (int i = 1; i <= first.Length; i++)
            {
                for (int j = 1; j <= second.Length; j++)
                {
                    int cost = first[i - 1] == second[j - 1] ? 0 : 1;

                    matrix[i, j] = Math.Min(
                        Math.Min(
                            matrix[i - 1, j] + 1,
                            matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }

            return matrix[first.Length, second.Length];
        }
    }
}
