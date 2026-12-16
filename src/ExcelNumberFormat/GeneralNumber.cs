using System;
using System.Globalization;

namespace ExcelNumberFormat
{
    /// <summary>
    /// A number as Excel's General shows it: rounded to fit 11 characters, in fixed or scientific notation.
    /// </summary>
    internal static class GeneralNumber
    {
        private const int Width = 11;

        public static string Format(double value, CultureInfo culture)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return value.ToString("G15", culture);

            if (value == 0)
                return "0";

            var info = culture.NumberFormat;

            // The sign does not count toward the 11 characters
            var sign = value < 0 ? info.NegativeSign : "";

            var s = Math.Abs(value).ToString("E14", CultureInfo.InvariantCulture);
            var digits = (s.Substring(0, 1) + s.Substring(2, 14)).TrimEnd('0');
            var exponent = int.Parse(s.Substring(17), CultureInfo.InvariantCulture);

            var fixedDigits = exponent >= 0
                ? (exponent + 1 > Width ? 0 : exponent + 1 == Width ? Width : Width - 1)
                : Width - 1 + exponent;

            // Excel keeps 5 digits, not 6, once the exponent has three digits, even for -99 and 99
            var scientificDigits = Math.Abs(exponent) >= 99 ? 5 : 6;

            if (fixedDigits > 0 && (digits.Length <= fixedDigits || fixedDigits >= scientificDigits))
            {
                string d;
                int e;
                Round(digits, exponent, fixedDigits, out d, out e);
                var text = Fixed(d, e);
                if (text.Length <= Width)
                    return sign + text.Replace(".", info.NumberDecimalSeparator);
            }

            string sd;
            int se;
            Round(digits, exponent, scientificDigits, out sd, out se);
            var mantissa = sd.Length > 1 ? sd.Substring(0, 1) + info.NumberDecimalSeparator + sd.Substring(1) : sd;
            var exponentSign = se < 0 ? info.NegativeSign : info.PositiveSign;
            return sign + mantissa + "E" + exponentSign + Math.Abs(se).ToString("00", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Rounds the significant digits half up to at most <paramref name="keep"/> digits, with trailing zeros trimmed.
        /// </summary>
        private static void Round(string digits, int exponent, int keep, out string roundedDigits, out int roundedExponent)
        {
            roundedDigits = digits;
            roundedExponent = exponent;
            if (digits.Length <= keep)
                return;

            var kept = digits.Substring(0, keep).ToCharArray();
            if (digits[keep] >= '5')
            {
                var i = keep - 1;
                while (i >= 0 && kept[i] == '9')
                {
                    kept[i] = '0';
                    i--;
                }

                if (i < 0)
                {
                    roundedDigits = "1";
                    roundedExponent = exponent + 1;
                    return;
                }

                kept[i]++;
            }

            roundedDigits = new string(kept).TrimEnd('0');
        }

        private static string Fixed(string digits, int exponent)
        {
            if (exponent < 0)
                return "0." + new string('0', -exponent - 1) + digits;

            var integerDigits = exponent + 1;
            if (digits.Length <= integerDigits)
                return digits.PadRight(integerDigits, '0');

            return digits.Substring(0, integerDigits) + "." + digits.Substring(integerDigits);
        }
    }
}
