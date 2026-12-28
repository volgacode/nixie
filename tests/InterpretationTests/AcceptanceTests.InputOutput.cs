using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
{
    public static TheoryData<string, string, string> IntegerInputData() => new()
    {
        { "int main() { printInt(inputInt()); }", "  42 \n", "42\n" },
        { "int main() { printInt(inputInt()); }", "+7", "7\n" },
        { "int main() { printInt(inputInt()); }", "-8\r\n", "-8\n" },
        { "int main() { printInt(inputInt()); }", "2147483647\n", "2147483647\n" },
        { "int main() { printInt(inputInt()); }", "-2147483647\n", "-2147483647\n" },
        { "int main() { printInt(inputInt()); }", "+2147483647\n", "2147483647\n" },
        { "int main() { printInt(inputInt()); }", " -0002147483647 \n", "-2147483647\n" },
        { "int main() { printInt(inputInt()); }", "\t42\t\n", "42\n" },
        { "int main() { printInt(inputInt()); }", "\f42\f\n", "42\n" },
        { "int main() { printInt(inputInt()); }", " \t\f-42\f\t \n", "-42\n" },
        { "int main() { printInt(inputInt()); }", "00042\n", "42\n" },
        { "int main() { printInt(inputInt()); }", "-0\n", "0\n" },
    };

    public static TheoryData<string, string, string> InputEvaluationData() => new()
    {
        { "int main() { printInt(inputInt() * 2); }", "5\n", "10\n" },
        { "int main() { printInt(inputInt() - inputInt()); }", "10\n3\n", "7\n" },
        { "int main() { printInt(inputInt() / inputInt()); }", "12\n3\n", "4\n" },
        { "int main() { inputInt(); printInt(inputInt()); }", "1\n2\n", "2\n" },
        { "int main() { printInt(inputInt() + inputInt()); }", "20\n22\n", "42\n" },
        { "int main() {\n    printInt(inputInt() * inputInt());\n    printInt(inputInt() * inputInt());\n}", "5\n8\n3\n7\n", "40\n21\n" },
        { "int main() { printInt(-inputInt()); }", "5\n", "-5\n" },
        { "int main() { int x = inputInt(); printInt(x + 1); }", "5\n", "6\n" },
        {
            """
            int subtract(int a, int b) {
                return a - b;
            }

            int main() {
                printInt(subtract(inputInt(), inputInt()));
            }
            """,
            "10\n3\n", "7\n"
        },
        { "int main() { printInt(min(inputInt() - inputInt(), inputInt(), inputInt())); }", "10\n3\n8\n9\n", "7\n" },
        { "int main() { printInt(max(inputInt() - inputInt(), inputInt(), inputInt())); }", "10\n3\n6\n5\n", "7\n" },
    };

    public static TheoryData<string, string, string, string> ReadConsumptionData() => new()
    {
        { "int main() { printInt(inputInt()); }", "1\n2\n3\n", "1\n", "2\n3\n" },
        { "int main() { printInt(inputInt()); }", "-5\r\n7\r\n", "-5\n", "7\r\n" },
        { "int main() { printInt(inputInt()); }", "1\r2\n", "1\n", "2\n" },
        { "int main() { printFloat(inputFloat()); }", "12.5\n7\n", "12.5\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "  -0.25  \r\n8\n", "-0.25\n", "8\n" },
        { "int main() { printFloat(inputFloat() - inputFloat()); }", "4.5\n1.25\n9\n", "3.25\n", "9\n" },
        { "int main() { printFloat(inputFloat()); }", "1.5e2\n7\n", "150\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "+1.25e-2\n7\n", "0.0125\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "1e20\n7\n", "1E+20\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "1E+20\n7\n", "1E+20\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "1E-05\n7\n", "1E-05\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "1e-4\n7\n", "0.0001\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "1e16\n7\n", "10000000000000000\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "1e17\n7\n", "1E+17\n", "7\n" },
        { "int main() { printFloat(inputFloat()); }", "5e-324\n7\n", "5E-324\n", "7\n" },
    };

    public static TheoryData<string, string, int, int, string, string> InputErrorData() => new()
    {
        { "int main() { printInt(inputInt()); }", string.Empty, 1, 23, "end of input", string.Empty },
        { "int main() { printInt(inputInt()); }", "\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "abc\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "1 2\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "2147483648\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "-2147483648\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "   \n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "42\0\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "\v42\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "\u00A042\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "+\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "-\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "\u0661\u0662\n", 1, 23, "integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "+ 42\n", 1, 23, "integer", string.Empty },
        { "int main() { inputFloat(); }", string.Empty, 1, 14, "end of input", string.Empty },
        { "int main() { inputFloat(); }", "\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "1,5\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", ".5\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "5.\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "1e+\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "NaN\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "Infinity\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "1e309\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "1\0\n", 1, 14, "invalid float", string.Empty },
        { "int main() { inputFloat(); }", "\u0661.5\n", 1, 14, "invalid float", string.Empty },
    };

    public static TheoryData<string, string, int, int, string, string, string, string> FrontEndStopsBeforeExecutionData() => new()
    {
        { "int main() { @ printInt(inputInt()); }", "7\n", 1, 14, "lexical error", "@", string.Empty, "7\n" },
        { "int main() { printInt(1); printInt(2 + ); printInt(inputInt()); }", "7\n", 1, 40, "syntax error", "expression", string.Empty, "7\n" },
        { "int main() { printInt(inputInt()); printInt(2 + ); printInt(inputInt()); }", "7\n8\n", 1, 49, "syntax error", "expression", string.Empty, "7\n8\n" },
        { "int main() { printInt(inputInt()); } @", "7\n8\n", 1, 38, "lexical error", "@", string.Empty, "7\n8\n" },
        { "int main() { printInt(1 / 0); printInt(2 + ); }", "7\n", 1, 44, "syntax error", "expression", string.Empty, "7\n" },
        { "int main() { printInt(1 / 0); @ }", "7\n", 1, 31, "lexical error", "@", string.Empty, "7\n" },
        { "int main() { printInt(inputInt()); } int f() { return 1 + ; }", "42\n", 1, 59, "syntax error", "expression", string.Empty, "42\n" },
    };

    public static TheoryData<string, string, int, int, string, string, string, string> RuntimeStopsOnErrorData() => new()
    {
        { "int main() { printInt(1); printInt(1 / 0); printInt(inputInt()); }", "7\n", 1, 38, "runtime error", "zero", "1\n", "7\n" },
        { "int main() { printInt(inputInt()); printInt(1 / 0); printInt(inputInt()); }", "7\n8\n", 1, 47, "runtime error", "zero", "7\n", "8\n" },
        { "int main() { inputInt(); }", "abc\n7\n8\n", 1, 14, "runtime error", "integer", string.Empty, "7\n8\n" },
        { "int main() { printInt(1 / 0 + inputInt()); }", "7\n", 1, 25, "runtime error", "zero", string.Empty, "7\n" },
        { "int main() { min(1 / 0, inputInt()); }", "7\n", 1, 20, "runtime error", "zero", string.Empty, "7\n" },
    };
}