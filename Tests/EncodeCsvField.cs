#:project ../Conglomo.DataPump.csproj

// Run with dotnet run --file Tests/EncodeCsvField.cs
using System.Globalization;
using Conglomo.DataPump;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Check("=B1", "\"\t=B1\"");
Check("+A1", "\"\t+A1\"");
Check("-A1", "\"\t-A1\"");
Check("@SUM(A1,A2)", "\"\t@SUM(A1,A2)\"");
Check(" =B1", "\"\t =B1\"");
Check("=\"text\"", "\"\t=\"\"text\"\"\"");
Check("＝B1", "\"\t＝B1\"");
Check("\t=B1", "\"\t=B1\"");
Check("\r\n=B1", "\"\t\r\n=B1\"");
Check("-42.5", "-42.5");
Check("+1.2E-3", "+1.2E-3");
Check("A=B", "A=B");
Check("a,b", "\"a,b\"");
Check("a;b", "\"a;b\"", ';');
Check("a\nb", "\"a\nb\"");
Check("", "");

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
Check("-42.5", "-42.5");
Check("-42,5", "\"-42,5\"");

static void Check(string field, string expected, char separator = ',')
{
    string actual = field.EncodeCsvField(separator);
    if (actual != expected)
    {
        throw new InvalidOperationException($"Expected [{expected}], got [{actual}] for [{field}].");
    }
}
