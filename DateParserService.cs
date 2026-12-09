using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Lab7_DateNormalizer.Models;

namespace Lab7_DateNormalizer.Services
{
    public class DateParserService
    {
        private readonly MonthNormalizer _monthNormalizer = new MonthNormalizer();
        private readonly DateValidator _dateValidator = new DateValidator();

        private const string MonthPattern =
            @"January|February|March|April|May|June|July|August|September|October|November|December|Sept|Jan|Feb|Mar|Apr|Jun|Jul|Aug|Sep|Oct|Nov|Dec";

        private static readonly Regex DayFirstRegex = new Regex(
            $@"(?<![A-Za-z0-9])(?<day>\d{{1,2}})(?:\s*[.,_-]\s*|\s+)(?<month>{MonthPattern})(?![A-Za-z0-9])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex MonthFirstRegex = new Regex(
            $@"(?<![A-Za-z0-9])(?<month>{MonthPattern})(?:\s*[.,_-]\s*|\s+)(?<day>\d{{1,2}})(?![A-Za-z0-9])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public List<DateResult> ProcessLine(string line, out string normalizedText)
        {
            List<DateResult> results = new List<DateResult>();

            normalizedText = DayFirstRegex.Replace(
                line,
                match => NormalizeMatch(match, line, results));

            normalizedText = MonthFirstRegex.Replace(
                normalizedText,
                match => NormalizeMatch(match, line, results));

            if (results.Count == 0)
            {
                results.Add(new DateResult
                {
                    OriginalText = line,
                    NormalizedText = line,
                    Status = "Не розпізнано"
                });
            }

            foreach (DateResult result in results)
            {
                result.NormalizedText = normalizedText;
            }

            return results;
        }

        private string NormalizeMatch(
            Match match,
            string originalText,
            List<DateResult> results)
        {
            string day = match.Groups["day"].Value;
            string originalMonth = match.Groups["month"].Value;

            DateResult result = new DateResult
            {
                OriginalText = originalText,
                Day = day,
                Month = originalMonth
            };

            if (!_monthNormalizer.TryNormalize(
                originalMonth,
                out string normalizedMonth))
            {
                result.Status = "Невідомий місяць";
                results.Add(result);
                return match.Value;
            }

            if (!_dateValidator.TryValidate(
                day,
                normalizedMonth,
                out string normalizedDate))
            {
                result.Status = "Некоректна дата";
                results.Add(result);
                return match.Value;
            }

            result.NormalizedDate = normalizedDate;
            result.Status = "Валідна";

            results.Add(result);

            return normalizedDate;
        }
    }
}