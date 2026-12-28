using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
{
    public static TheoryData<string, string> ArithmeticData() => new()
    {
        { "int main() { printInt(2 + 3); }", "5\n" },
        { "int main() { printInt(7 - 4); }", "3\n" },
        { "int main() { printInt(3 * 4); }", "12\n" },
        { "int main() { printInt(1 + 2 * 3); }", "7\n" },
        { "int main() { printInt((1 + 2) * 3); }", "9\n" },
        { "int main() { printInt(2 * 3 + 4 * 5); }", "26\n" },
        { "int main() { printInt(10 - 3 - 2); }", "5\n" },
        { "int main() { printInt(100 / 10 / 5); }", "2\n" },
        { "int main() { printInt(8 / 2 * 3); }", "12\n" },
        { "int main() { printInt(7 / 2); }", "3\n" },
        { "int main() { printInt((((5)))); }", "5\n" },
        { "int main() { printInt(10 + 7 * (2 * 3 + 4) + 5 + -5); }", "80\n" },
        { "int main() { printInt(-7 / 2); }", "-3\n" },
        { "int main() { printInt(7 / -2); }", "-3\n" },
        { "int main() { printInt(-7 / -2); }", "3\n" },
        { "int main() { printInt(-(-5)); }", "5\n" },
        { "int main() { printInt(-2 * -3); }", "6\n" },
        { "int main() { printInt(1 - -1); }", "2\n" },
        { "int main() { printInt(-2147483646 - 1); }", "-2147483647\n" },
        { "int main() { printInt(-2147483646 + -1); }", "-2147483647\n" },
        { "int main() { printInt(-2147483647 * 1); }", "-2147483647\n" },
        { "int main() { printInt(2147483647 + -2147483647); }", "0\n" },
        { "int main() { printInt(0 - -2147483647); }", "2147483647\n" },
        { "int main() { printInt(-(-2147483647)); }", "2147483647\n" },
        { "int main() { printInt(-0002147483647); }", "-2147483647\n" },
        { "int main() { printInt(-5); }", "-5\n" },
        { "int main() { printInt(--5); }", "5\n" },
        { "int main() { printInt(---5); }", "-5\n" },
        { "int main() { printInt(-(2 + 3)); }", "-5\n" },
        { "int main() { printInt(-2147483647 / 1); }", "-2147483647\n" },
        { "int main() { printInt(-2147483647 / -1); }", "2147483647\n" },
    };

    public static TheoryData<string, string> FloatArithmeticData() => new()
    {
        { "int main() { printFloat(0.0); }", "0\n" },
        { "int main() { printFloat(12.50); }", "12.5\n" },
        { "int main() { printFloat(-1.25); }", "-1.25\n" },
        { "int main() { printFloat(5.5 - 2.25); }", "3.25\n" },
        { "int main() { printFloat(1.5 + 2.0 * 0.5); }", "2.5\n" },
        { "int main() { printFloat((1.5 + 2.0) * 0.5); }", "1.75\n" },
        { "int main() { printInt(7 / 2); printFloat(7.0 / 2.0); }", "3\n3.5\n" },
        { "int main() { float x = 1.25; x = -x * 2.0; printFloat(x); }", "-2.5\n" },
        { "int main() { printFloat(16777216.0 + 1.0); }", "16777217\n" },
        { "int main() { printFloat(-0.0); }", "0\n" },
        { "int main() { printFloat(0.1 + 0.2); }", "0.30000000000000004\n" },
        { "int main() { printFloat(9007199254740992.0 + 1.0); }", "9007199254740992\n" },
        { "int main() { printFloat(9007199254740994.0 + 1.0); }", "9007199254740996\n" },
    };

    public static TheoryData<string, string> FloatComparisonData() => new()
    {
        { BranchOn("0.25 + 0.5 == 0.75"), "1\n" },
        { BranchOn("1.25 != 1.5"), "1\n" },
        { BranchOn("-1.5 < -1.25"), "1\n" },
        { BranchOn("2.5 <= 2.5"), "1\n" },
        { BranchOn("2.5 > 2.5"), "0\n" },
        { BranchOn("1.25 >= 1.5"), "0\n" },
        { BranchOn("1.5 >= 1.5"), "1\n" },
        { BranchOn("1.5 >= 1.25"), "1\n" },
        { BranchOn("0.0 == -0.0"), "1\n" },
        { BranchOn("0.1 + 0.2 == 0.3"), "0\n" },
        { BranchOn("0.1 + 0.2 != 0.3"), "1\n" },
    };

    public static TheoryData<string, string> NumericConversionData() => new()
    {
        { "int main() { printFloat(toFloat(-5)); }", "-5\n" },
        { "int main() { printFloat(toFloat(7 / 2)); }", "3\n" },
        { "int main() { printFloat(toFloat(7) / 2.0); }", "3.5\n" },
        { "int main() { printInt(toInt(3.75)); }", "3\n" },
        { "int main() { printInt(toInt(-3.75)); }", "-3\n" },
        { "int main() { printInt(toInt(-0.75)); }", "0\n" },
        { "int main() { printInt(toInt(toFloat(2147483647))); }", "2147483647\n" },
        { "int main() { printInt(toInt(toFloat(-2147483647))); }", "-2147483647\n" },
        { "int main() { printInt(toInt(2147483647.75)); }", "2147483647\n" },
        { "int main() { printInt(toInt(-2147483647.75)); }", "-2147483647\n" },
    };

    public static TheoryData<string, string> RemainderData() => new()
    {
        { "int main() { printInt(7 % 3); }", "1\n" },
        { "int main() { printInt(-7 % 3); }", "-1\n" },
        { "int main() { printInt(7 % -3); }", "1\n" },
        { "int main() { printInt(6 % 3); }", "0\n" },
        { "int main() { printInt(1 + 20 % 6 * 3); }", "7\n" },
    };

    public static TheoryData<string, string, int, int, string, string> ArithmeticErrorData() => new()
    {
        { "int main() { printInt(1 / 0); }", string.Empty, 1, 25, "zero", string.Empty },
        { "int main() { printInt(2147483647 + 1); }", string.Empty, 1, 34, "overflow", string.Empty },
        { "int main() { printInt(65536 * 65536); }", string.Empty, 1, 29, "overflow", string.Empty },
        { "int main() { printInt(1); printInt(1 / 0); printInt(2); }", string.Empty, 1, 38, "zero", "1\n" },
        { "int main() { 1 / 0; printInt(2); }", string.Empty, 1, 16, "zero", string.Empty },
        { "int main() { printInt(-2147483647 + -1); }", string.Empty, 1, 35, "overflow", string.Empty },
        { "int main() { printInt(-2147483647 - 1); }", string.Empty, 1, 35, "overflow", string.Empty },
        { "int main() { printInt(-1073741824 * 2); }", string.Empty, 1, 35, "overflow", string.Empty },
        { "int main() { printInt(2147483647 - -1); }", string.Empty, 1, 34, "overflow", string.Empty },
        { "int main() { printInt((-2147483647 - 1) + -1); }", string.Empty, 1, 36, "overflow", string.Empty },
        { "int main() { 7 % 0; }", string.Empty, 1, 16, "zero", string.Empty },
        { "int main() { 1.0 / 0.0; }", string.Empty, 1, 18, "zero", string.Empty },
        { "int main() { 1.0 / -0.0; }", string.Empty, 1, 18, "zero", string.Empty },
        { "int main() { inputFloat() * 2.0; }", "1e308\n", 1, 27, "Floating-point overflow", string.Empty },
        { "int main() { toInt(2147483648.0); }", string.Empty, 1, 14, "Integer overflow", string.Empty },
        { "int main() { toInt(-2147483648.0); }", string.Empty, 1, 14, "Integer overflow", string.Empty },
    };
}