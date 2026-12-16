using System;
using System.Globalization;
using NUnit.Framework;
using TestClass = NUnit.Framework.TestFixtureAttribute;
using TestMethod = NUnit.Framework.TestAttribute;

namespace ExcelNumberFormat.Tests
{
    [TestClass]
    public class NegativeDateTimeTests
    {
        void Test(object value, string format, string expected, bool isDate1904 = false)
        {
            var numberFormat = new NumberFormat(format);
            Assert.IsTrue(numberFormat.IsValid);
            Assert.AreEqual(expected, numberFormat.Format(value, CultureInfo.InvariantCulture, isDate1904));
        }

        [TestMethod]
        public void TestNegativeDateAndTimeShowTheSignAsANumberDoes()
        {
            // Excel 16 with the 1904 date system: the magnitude, with a minus sign only where a number would get one
            Test(-1, "yyyy-mm-dd", "-1904-01-02", isDate1904: true);
            Test(-1, "0;yyyy-mm-dd", "1904-01-02", isDate1904: true);
            Test(-1, "General;yyyy-mm-dd", "1904-01-02", isDate1904: true);
            Test(-1, "[<0]yyyy-mm-dd;0", "1904-01-02", isDate1904: true);
            Test(-1, "[>0]0;[<-5]0;yyyy-mm-dd", "-1904-01-02", isDate1904: true);
            Test(-1, "yyyy-mm-dd;0", "1", isDate1904: true);
            Test(-1.5, "h:mm", "-12:00", isDate1904: true);
            Test(-1.5, "[h]:mm", "-36:00", isDate1904: true);
            Test(-1.5, "0;[h]:mm", "36:00", isDate1904: true);
            Test(-1.5, "[h]:mm;[h]:mm", "36:00", isDate1904: true);
            Test(-0.7601, "hh:mm:ss", "-18:14:33", isDate1904: true);
            Test(-0.7601, "[h]:mm:ss;-[h]:mm:ss", "-18:14:33", isDate1904: true);
            Test(-0.7601, "mm:ss.0", "-14:32.6", isDate1904: true);
            Test(-2.5 / 86400, "[ss]", "-03", isDate1904: true);

            // A text section is not a section for negative numbers
            Test(-1, "yyyy-mm-dd;@", "-1904-01-02", isDate1904: true);
            Test(-1.5, "[h]:mm;@", "-36:00", isDate1904: true);

            Test(new TimeSpan(-1, -12, 0, 0), "[h]:mm;[h]:mm", "36:00");
        }

        [TestMethod]
        public void TestNegativeDateIn1900DateSystem()
        {
            // Excel shows ##### in the cell and TEXT gives #VALUE!. The library keeps its current output.
            Test(-1, "yyyy-mm-dd", "1899-12-31");
            Test(-1, "0;yyyy-mm-dd", "1899-12-31");
            Test(-0.25, "yyyy-mm-dd hh:mm", "1900-01-00 06:00");

            // A number section still applies, as in Excel
            Test(-1, "yyyy-mm-dd;0", "1");
        }
    }
}
