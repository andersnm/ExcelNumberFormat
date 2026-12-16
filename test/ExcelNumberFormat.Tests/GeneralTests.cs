using System.Globalization;
using NUnit.Framework;

namespace ExcelNumberFormat.Tests
{
    /// <summary>
    /// How General shows a number: fitted into 11 characters, not counting the sign. Every expected value is the cell text in
    /// Excel 16.0, which agrees with TEXT() in every row.
    /// </summary>
    [TestFixture]
    public class GeneralTests
    {
        static string Format(double value, string formatString, CultureInfo culture)
        {
            return new NumberFormat(formatString).Format(value, culture);
        }

        [TestCase(2.89351851851852E-05, "2.89352E-05")]
        [TestCase(-2.89351851851852E-05, "-2.89352E-05")]
        [TestCase(0.123456789012345, "0.123456789")]
        [TestCase(3.14159265358979, "3.141592654")]
        [TestCase(0.000123456789, "0.000123457")]
        [TestCase(-0.000123456789, "-0.000123457")]
        [TestCase(123456789012.0, "1.23457E+11")]
        [TestCase(100000000000.0, "1E+11")]
        [TestCase(99999999999.5, "1E+11")]
        [TestCase(99999999999.4, "99999999999")]
        [TestCase(12345678901.0, "12345678901")]
        [TestCase(-12345678901.0, "-12345678901")]
        [TestCase(9999999999.5, "10000000000")]
        [TestCase(1234567890.5, "1234567891")]
        [TestCase(1234567890123456.0, "1.23457E+15")]
        [TestCase(2.5E-07, "0.00000025")]
        [TestCase(1E-08, "0.00000001")]
        [TestCase(1.234E-08, "1.234E-08")]
        [TestCase(9.99999999E-05, "1E-04")]
        [TestCase(9.9999E-05, "0.000099999")]
        [TestCase(9.999949E-05, "9.99995E-05")]
        [TestCase(0.9999999999, "1")]
        [TestCase(123456.123456, "123456.1235")]
        [TestCase(0.30000000000000004, "0.3")]
        [TestCase(0.1, "0.1")]
        [TestCase(1.5, "1.5")]
        [TestCase(-0.5, "-0.5")]
        [TestCase(1234567.891, "1234567.891")]
        [TestCase(-1234567.891, "-1234567.891")]
        [TestCase(1E-10, "1E-10")]
        [TestCase(1E+20, "1E+20")]
        public void FitsElevenCharacters(double value, string expected)
        {
            Assert.AreEqual(expected, Format(value, "General", CultureInfo.InvariantCulture));
        }

        [TestCase(1E+100, "1E+100")]
        [TestCase(1.5E-100, "1.5E-100")]
        [TestCase(1.23456E+99, "1.2346E+99")]
        [TestCase(9.99995E+99, "1E+100")]
        [TestCase(1.234567E-98, "1.23457E-98")]
        public void LargeExponentKeepsFiveDigits(double value, string expected)
        {
            Assert.AreEqual(expected, Format(value, "General", CultureInfo.InvariantCulture));
        }

        [TestCase(3.14159265358979, "@", "3.141592654")]
        [TestCase(-2.89351851851852E-05, "@", "-2.89352E-05")]
        [TestCase(123456789012.0, "@", "1.23457E+11")]
        [TestCase(2.5E-07, "@", "0.00000025")]
        [TestCase(-0.000123456789, "@", "-0.000123457")]
        [TestCase(3.14159265358979, "General;General", "3.141592654")]
        [TestCase(123456789012.0, "General;General", "1.23457E+11")]
        [TestCase(2.5E-07, "General;General", "0.00000025")]
        public void SectionsShowGeneralTheSameWay(double value, string format, string expected)
        {
            Assert.AreEqual(expected, Format(value, format, CultureInfo.InvariantCulture));
        }

        [Test]
        public void UsesTheCultureDecimalSeparatorAndSign()
        {
            var culture = new CultureInfo("de-DE");
            Assert.AreEqual("-3,141592654", Format(-3.14159265358979, "General", culture));
            Assert.AreEqual("-2,89352E-05", Format(-2.89351851851852E-05, "General", culture));
        }
    }
}
