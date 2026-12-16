using System.Globalization;
using NUnit.Framework;
using TestClass = NUnit.Framework.TestFixtureAttribute;
using TestMethod = NUnit.Framework.TestAttribute;

namespace ExcelNumberFormat.Tests
{
    [TestClass]
    public class TextSectionTests
    {
        string Format(object value, string formatString, CultureInfo culture, bool isDate1904 = false)
        {
            var format = new NumberFormat(formatString);
            if (format.IsValid)
                return format.Format(value, culture, isDate1904);

            return null;
        }

        void Test(object value, string format, string expected, bool isDate1904 = false)
        {
            var result = Format(value, format, CultureInfo.InvariantCulture, isDate1904);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void TestTextSectionLiterals()
        {
            Test("abc", "\"Prefix: \"@", "Prefix: abc");
            Test("abc", "\"x\"@\"y\"", "xabcy");
            Test("abc", "0;-0;0;\"Note: \"@", "Note: abc");
            Test("abc", "0;\"Text: \"@", "Text: abc");
            Test("abc", "0;-0;\"Text: \"@", "Text: abc");
            Test("abc", "@", "abc");
            Test("abc", "0;-0;0", "abc");
            Test("abc", "0.00", "abc");
        }

        [TestMethod]
        public void TestTrailingTextSectionIsNotANumberSection()
        {
            // Excel 16: a last section with @ is only for text, so a number picks from the sections before it
            Test(-1.5, "0;@", "-2");
            Test(-1.5, "0.00;@", "-1.50");
            Test(-1.5, "0;0.00;@", "1.50");
            Test(0, "0;0.00;@", "0");
            Test(-1.5, "0.00;\"neg\";@", "neg");
            Test(-1.5, "0.00;\"neg\"", "neg");

            // With a condition, a number that fails it goes to the next number section
            Test(3, "[>5]0;0.0;@", "3.0");
            Test(0, "[>5]0;0.0;@", "0.0");
            Test(7, "[<0]0;0.0;@", "7.0");
            Test(3, "[>5]0;[<0]0.0;0.000;@", "3.000");

            // or, with none left, has no section: Excel shows #####, the library the plain number
            Test(3, "[>5]0;@", "3");
            Test(3, "[>5]0.00;@", "3");
        }
    }
}
