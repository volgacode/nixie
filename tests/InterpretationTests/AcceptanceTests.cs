using Xunit;

namespace InterpretationTests;

public class AcceptanceTests
{
    private const string InvoiceTotal = """
        int discount(int subtotal) {
            return min(max(subtotal - 1000, 0) * 10 / 100, 500);
        }

        int invoiceTotal(int unitPrice, int quantity) {
            int subtotal = unitPrice * quantity;
            int net = subtotal - discount(subtotal);
            int tax = net * 20 / 100;
            return net + tax;
        }

        int main() {
            int unitPrice = inputInt();
            int quantity = inputInt();
            printInt(invoiceTotal(unitPrice, quantity));
        }
        """;

    private const string RectSquare = """
        int area(int x1, int y1, int x2, int y2) {
            return abs(x2 - x1) * abs(y2 - y1);
        }

        int main() {
            int x1 = inputInt();
            int y1 = inputInt();
            int x2 = inputInt();
            int y2 = inputInt();
            printInt(area(x1, y1, x2, y2));
        }
        """;

    private const string Factorial = """
        int factorial(int n) {
            if (n == 0) {
                return 1;
            }
            return factorial(n - 1) * n;
        }

        int main() {
            int n = inputInt();

            if (n < 0) {
                return 0;
            }

            printInt(factorial(n));
        }
        """;

    private const string Parity = """
        int isEven(int n) {
            if (n == 0) {
                return 1;
            }
            return isOdd(n - 1);
        }

        int isOdd(int n) {
            if (n == 0) {
                return 0;
            }
            return isEven(n - 1);
        }

        int main() {
            printInt(isEven(abs(inputInt())));
        }
        """;

    private const string IsLeapYear = """
        bool divides(int year, int divisor) {
            return year / divisor * divisor == year;
        }

        bool isLeapYear(int year) {
            bool by4 = divides(year, 4);
            bool by100 = divides(year, 100);
            bool by400 = divides(year, 400);
            return by4 && !by100 || by400;
        }

        int main() {
            if (isLeapYear(inputInt())) {
                printInt(1);
            } else {
                printInt(0);
            }
        }
        """;

    private const string Average = """
        float average(float sum, int count) {
            return sum / toFloat(count);
        }

        int main() {
            int count = inputInt();
            if (count <= 0) {
                return 0;
            }

            float sum = 0.0;
            for (int i = 0; i < count; i = i + 1) {
                sum = sum + inputFloat();
            }

            float result = average(sum, count);
            printFloat(result);
            printInt(toInt(result));
        }
        """;

    public static TheoryData<string, string> BasicProgramData() => new()
    {
        { "int main() { }", string.Empty },
        { "int main() { printInt(0); }", "0\n" },
        { "int main() { printInt(0007); }", "7\n" },
        { "int main() { printInt(2147483647); }", "2147483647\n" },
        { "int main() { printInt(1); printInt(2); }", "1\n2\n" },
        { "int main() { // comment\rprintInt(7); }", "7\n" },
        { "int main() { 1 + 2; printInt(3); }", "3\n" },
        { "// program\nint main() {\n    printInt(8 / 2); // @ ignored\n}\n// end", "4\n" },
        { "int main() { printInt(1 + // comment\r\n2); }", "3\n" },
        { "int main() { printInt(-// comment\n5); }", "-5\n" },
    };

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

    public static TheoryData<string, string> BuiltinFunctionData() => new()
    {
        { "int main() { printInt(abs(-5)); }", "5\n" },
        { "int main() { printInt(abs(5)); }", "5\n" },
        { "int main() { printInt(abs(0)); }", "0\n" },
        { "int main() { printInt(min(7, 7)); }", "7\n" },
        { "int main() { printInt(max(7, 7)); }", "7\n" },
        { "int main() { printInt(min(3, 4)); }", "3\n" },
        { "int main() { printInt(max(3, 4)); }", "4\n" },
        { "int main() { printInt(max(4, 3)); }", "4\n" },
        { "int main() { printInt(min(-1, -2)); }", "-2\n" },
        { "int main() { printInt(max(1 + 2, 2 * 3)); }", "6\n" },
        { "int main() { printInt(abs(min(-3, 2))); }", "3\n" },
        { "int main() { min(1); printInt(min(7)); }", "7\n" },
        { "int main() { printInt(max(-7)); }", "-7\n" },
        { "int main() { printInt(min(9, -5, 3, 0)); }", "-5\n" },
        { "int main() { max(1, 2, 3); printInt(max(9, 2, 3, 4)); }", "9\n" },
        { "int main() { (printInt(5)); }", "5\n" },
        { "int main() { printInt(abs(-2147483647)); }", "2147483647\n" },
        {
            """
            int trace(int x) { printInt(x); return x; }
            int main() {
                printInt(min(trace(3), trace(1), trace(2)));
                printInt(max(trace(1), trace(3), trace(2)));
            }
            """,
            "3\n1\n2\n1\n1\n3\n2\n3\n"
        },
    };

    public static TheoryData<string, string> VariableAndScopeData() => new()
    {
        { "int main() { int x = 5; printInt(x); }", "5\n" },
        { "int main() { int x = 5; printInt(x * 2 + 3); }", "13\n" },
        { "int main() { int x = 3; int y = x + 2; printInt(y); }", "5\n" },
        { "int main() { int x = 1; x = 7; printInt(x); }", "7\n" },
        { "int main() { int x = 1; x = x + 2; x = x * 3; printInt(x); }", "9\n" },
        { "int main() { int x = -2147483646 - 1; printInt(x); }", "-2147483647\n" },
        { "int main() { int x = 0; x = -2147483647; printInt(x); }", "-2147483647\n" },
        { "int main() { int x = 3; { int y = x + 1; printInt(y); } printInt(x); }", "4\n3\n" },
        { "int main() { int x = 1; { x = 9; } printInt(x); }", "9\n" },
        { "int main() { { int x = 1; printInt(x); } { int x = 2; printInt(x); } }", "1\n2\n" },
        { "int main() { {} }", string.Empty },
        { "int main() { int x = 1; int X = 2; x = 3; printInt(x); printInt(X); }", "3\n2\n" },
    };

    public static TheoryData<string, string> UserFunctionData() => new()
    {
        { "int answer() { return 42; } int main() { printInt(answer()); }", "42\n" },
        { "int subtract(int a, int b) { return a - b; } int main() { printInt(subtract(10, 3)); }", "7\n" },
        { "void show() { printInt(8); } int main() { show(); }", "8\n" },
        { "void show(int x) { printInt(x); } int main() { show(9); printInt(2); }", "9\n2\n" },
        {
            """
            int change(int x) {
                x = 10;
                return x;
            }

            int main() {
                int x = 4;
                printInt(change(x));
                printInt(x);
            }
            """,
            "10\n4\n"
        },
        { "int twice(int x) { return x * 2; } int main() { printInt(1 + twice(twice(3))); }", "13\n" },
        {
            """
            int counter(int x) {
                int n = 0;
                n = n + x;
                return n;
            }

            int main() {
                printInt(counter(2));
                printInt(counter(5));
            }
            """,
            "2\n5\n"
        },
        { "int f() { int x = 9; return x; } int main() { int x = 1; printInt(f()); printInt(x); }", "9\n1\n" },
        { "int f() { return 9; } int main() { f(); printInt(1); }", "1\n" },
        { "int f(int x) { return abs(x); } int main() { printInt(max(1, f(-8), 3) + min(2, 4, 6)); }", "10\n" },
        { "int main() { printInt(f()); } int f() { return 7; }", "7\n" },
        { "int f() { return g(); } int main() { printInt(f()); } int g() { return 8; }", "8\n" },
        {
            """
            int g(int x) {
                return x * 2;
            }

            int f(int x) {
                return x + g(x + 1);
            }

            int main() {
                printInt(100 + f(3));
            }
            """,
            "111\n"
        },
        {
            """
            int sum(int a, int b) {
                return a + b;
            }

            int main() {
                int x = 10;
                {
                    int y = 3;
                    printInt(sum(x, y));
                }
            }
            """,
            "13\n"
        },
        { "int f(int x) { return x + 1; } int main() { printInt(10 + f(2) * f(f(3))); }", "25\n" },
        {
            """
            int f(int x) {
                printInt(x);
                return x;
            }

            int sub(int a, int b) {
                return a - b;
            }

            int main() {
                printInt(sub(f(10), f(3)));
            }
            """,
            "10\n3\n7\n"
        },
        {
            """
            int f(int x) {
                {
                    x = x + 5;
                }
                return x;
            }

            int main() {
                int x = 1;
                printInt(f(x));
                printInt(x);
            }
            """,
            "6\n1\n"
        },
        { "void f() {} int main() { ((f())); }", string.Empty },
    };

    public static TheoryData<string, string> ReturnData() => new()
    {
        { "int f() { { return 7; } printInt(99); return 0; } int main() { printInt(f()); }", "7\n" },
        { "void f() { { return; } printInt(99); } int main() { f(); printInt(1); }", "1\n" },
        { "int main() { printInt(1); return 0; printInt(2); }", "1\n" },
        { "void f() { return; } int main() { f(); printInt(7); }", "7\n" },
    };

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

    public static TheoryData<string, string, string> CompleteProgramData() => new()
    {
        { InvoiceTotal, "1000\n3\n", "3360\n" },
        { InvoiceTotal, "100\n2\n", "240\n" },
        { InvoiceTotal, "5000\n10\n", "59400\n" },
        { InvoiceTotal, "0\n5\n", "0\n" },
        { InvoiceTotal, "333\n3\n", "1198\n" },
        { RectSquare, "5\n7\n2\n3\n", "12\n" },
        { RectSquare, "2\n3\n5\n7\n", "12\n" },
        { RectSquare, "5\n3\n2\n7\n", "12\n" },
        { RectSquare, "-5\n-7\n-2\n-3\n", "12\n" },
        { RectSquare, "-3\n-2\n5\n4\n", "48\n" },
        { RectSquare, "2\n3\n2\n7\n", "0\n" },
        { RectSquare, "2\n3\n5\n3\n", "0\n" },
        { RectSquare, "2\n3\n2\n3\n", "0\n" },
        { RectSquare, "0\n0\n4\n4\n", "16\n" },
        { Factorial, "0\n", "1\n" },
        { Factorial, "1\n", "1\n" },
        { Factorial, "5\n", "120\n" },
        { Parity, "0\n", "1\n" },
        { Parity, "4\n", "1\n" },
        { Parity, "5\n", "0\n" },
        { IsLeapYear, "2024\n", "1\n" },
        { IsLeapYear, "2025\n", "0\n" },
        { IsLeapYear, "1900\n", "0\n" },
        { IsLeapYear, "2000\n", "1\n" },
        { Average, "2\n1.25\n2.25\n", "1.75\n1\n" },
        { Average, "3\n-2.5\n-1.0\n-1.0\n", "-1.5\n-1\n" },
    };

    public static TheoryData<string, int, int, string> ProgramSyntaxErrorData() => new()
    {
        { string.Empty, 1, 1, "int" },
        { "main() { }", 1, 1, "int" },
        { "int main {}", 1, 10, "(" },
        { "int main()", 1, 11, "{" },
        { "int main() { } x", 1, 16, "end of file" },
        { "int main() { printInt(1) }", 1, 26, ";" },
        { "int main() { printInt(1; }", 1, 24, ")" },
        { "int main() { printInt(1);", 1, 26, "}" },
        { "int main() { printInt(1); } }", 1, 29, "end of file" },
        { "int main() { int x; }", 1, 19, "=" },
        { "int main() {\n    printInt(1);\n    printInt(2)\n}", 4, 1, ";" },
        { "int main() { int x = 1; x + 1 = 2; }", 1, 31, ";" },
        { "int main() { int x = 1; int y = 2; x = y = 3; }", 1, 42, ";" },
        { "int x = 1; int main() {}", 1, 7, "(" },
        { "int main() { return 0; int x; }", 1, 29, "=" },
        { "int main() { if (1 < 2) return 0; }", 1, 25, "{" },
        { "int main() { while (1 < 2) { break } }", 1, 36, ";" },
        { "int main() { for (int i = 0; i < 1; i = i + 1;) {} }", 1, 46, ")" },
    };

    public static TheoryData<string, int, int, string> ExpressionSyntaxErrorData() => new()
    {
        { "int main() { printInt(1 2); }", 1, 25, ")" },
        { "int main() { printInt(1);; }", 1, 26, "expression" },
        { "int main() { printInt(1); printInt(2) }", 1, 39, ";" },
        { "int main() { 1 + ; }", 1, 18, "expression" },
        { "int main() { 1 + 2 }", 1, 20, ";" },
        { "int main() { printInt((1 + 2); }", 1, 30, ")" },
        { "int main() { printInt(*2); }", 1, 23, "expression" },
        { "int main() { printInt(2 * * 3); }", 1, 27, "expression" },
        { "int main() { printInt(1); printInt(1 + ); printInt(2); }", 1, 40, "expression" },
        { "int main() { printInt(+1); }", 1, 23, "expression" },
        { "int main() { bool b = bool(1); }", 1, 23, "expression" },
        { "int main() { int x = int(true); }", 1, 22, "expression" },
        { "int main() { printFloat(.5); }", 1, 25, "expression" },
        { "int main() { printFloat(5.); }", 1, 26, "Expected ')'" },
        { "int main() { printFloat(1.5e2); }", 1, 28, "Expected ')'" },
        { "int main() { printFloat(" + new string('9', 310) + ".0); }", 1, 25, "out of range" },
        { "int main() { int x = int(1.0); }", 1, 22, "expression" },
        { "int main() { float x = float(1); }", 1, 24, "expression" },
    };

    public static TheoryData<string, int, int, string> IntegerLiteralErrorData() => new()
    {
        { "int main() { printInt(2147483648); }", 1, 23, "out of range" },
        { "int main() { printInt(99999999999999999999); }", 1, 23, "out of range" },
        { "int main() { printInt(1 - 2147483648); }", 1, 27, "out of range" },
        { "int main() { printInt(-(2147483648)); }", 1, 25, "out of range" },
        { "int main() { printInt(-2147483648); }", 1, 24, "out of range" },
        { "int main() { printInt(-0002147483648); }", 1, 24, "out of range" },
        { "int main() { printInt(--2147483648); }", 1, 25, "out of range" },
    };

    public static TheoryData<string, int, int, string> LexicalErrorData() => new()
    {
        { "@", 1, 1, "@" },
        { "int main() {} @", 1, 15, "@" },
        { "int main() { printInt(1 @); }", 1, 25, "@" },
        { "int main() { printInt(inputInt(@)); }", 1, 32, "@" },
        { "int main() { @ }", 1, 14, "@" },
        { "int main() { printInt(1 & 2); }", 1, 25, "&&" },
        { "int main() { printInt(1 | 2); }", 1, 25, "||" },
        { "int main() { \"abc", 1, 14, "unterminated" },
        { "int main() { \"\\q\"; }", 1, 14, "escape" },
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
        { "int main() { inputFloat() * 2.0; }", "1e308\n", 1, 27, "Float overflow", string.Empty },
        { "int main() { toInt(2147483648.0); }", string.Empty, 1, 14, "integer overflow", string.Empty },
        { "int main() { toInt(-2147483648.0); }", string.Empty, 1, 14, "integer overflow", string.Empty },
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

    public static TheoryData<string, int, int, string> SemanticErrorData() => new()
    {
        { "int foo() { printInt(inputInt()); return 0; }", 1, 1, "main" },
        { "void main() { printInt(inputInt()); }", 1, 6, "int main()" },
        { "int Main() { return 0; }", 1, 1, "main" },
        { "int main(int a) { printInt(inputInt()); }", 1, 5, "int main()" },
        { "int main() { printInt(inputInt()); }\nint main() {}", 2, 5, "duplicate" },
        { "int f() { return 1; } int f(int x) { return x; } int main() { f(); }", 1, 27, "duplicate" },
        { "int main() { printInt(inputInt()); }\nint abs(int x) { return x; }", 2, 5, "duplicate" },
        { "int main() { if (1) { } }", 1, 18, "bool" },
        { "int main() { while (0) {} }", 1, 21, "bool" },
        { "int main() { for (int i = 0; i; i = i + 1) {} }", 1, 30, "bool" },
        { "int main() { break; }", 1, 14, "break" },
        { "int main() { return 0; break; }", 1, 24, "break" },
        { "int main() { for (int i = 0; i < 1; i = i + 1) {} i = 2; }", 1, 51, "unknown variable" },
        { "int main() { for (int i = 0; i < 1; i = x) { int x = 1; } }", 1, 41, "unknown variable" },
        { "int f(int x) { if (x > 0) { return x; } } int main() {}", 1, 5, "return" },
        { "int f() { while (1 < 2) { return 1; } } int main() {}", 1, 5, "return" },
        { "int f(bool b) { if (b) { return 1; } else {} } int main() {}", 1, 5, "does not return" },
        { "int f(bool b) { if (b) {} else { return 1; } } int main() {}", 1, 5, "does not return" },
        { "int f(bool b) { if (b) {} else {} } int main() {}", 1, 5, "does not return" },
        { "int f() { for (int i = 0; true; i = i + 1) { return i; } } int main() {}", 1, 5, "does not return" },
        { "int main() { if (1 < 0) { printInt(missing); } }", 1, 36, "unknown variable" },
        { "int main() { if ((1 < 2) == 1) {} }", 1, 21, "int" },
    };

    public static TheoryData<string, int, int, string> BooleanTypeErrorData() => new()
    {
        { "int main() { bool b = 1; }", 1, 23, "Expected Bool but found Int" },
        { "int main() { int x = false; }", 1, 22, "Expected Int but found Bool" },
        { "int main() { bool b = true; b = 0; }", 1, 33, "Expected Bool but found Int" },
        { "int main() { int x = 0; x = true; }", 1, 29, "Expected Int but found Bool" },
        { "void f(bool b) {} int main() { f(1); }", 1, 34, "Expected Bool but found Int" },
        { "void f(int x) {} int main() { f(true); }", 1, 33, "Expected Int but found Bool" },
        { "int main() { printInt(false); }", 1, 23, "Expected Int but found Bool" },
        { "bool f() { return 1; } int main() {}", 1, 19, "Expected Bool but found Int" },
        { "int f() { return true; } int main() {}", 1, 18, "Expected Int but found Bool" },
        { "bool f() { return; } int main() {}", 1, 12, "return value" },
        { "bool f(bool b) { if (b) { return true; } } int main() {}", 1, 6, "does not return" },
        { "bool main() { return true; }", 1, 6, "int main()" },
    };

    public static TheoryData<string, int, int, string> BooleanOperatorErrorData() => new()
    {
        { "int main() { !1; }", 1, 15, "Expected Bool but found Int" },
        { "int main() { -true; }", 1, 15, "Expected Int or Float but found Bool" },
        { "int main() { true + 1; }", 1, 14, "Expected Int or Float but found Bool" },
        { "int main() { 1 < false; }", 1, 18, "Expected Int but found Bool" },
        { "int main() { true == false; }", 1, 14, "Expected Int or Float but found Bool" },
        { "int main() { 1 && true; }", 1, 14, "Expected Bool but found Int" },
        { "int main() { 0 || false; }", 1, 14, "Expected Bool but found Int" },
        { "int main() { false && 1; }", 1, 23, "Expected Bool but found Int" },
        { "int main() { true || 0; }", 1, 22, "Expected Bool but found Int" },
        { "int main() { false && printInt(1); }", 1, 23, "void" },
        { "int main() { true || missing; }", 1, 22, "unknown variable" },
        { "int main() { printInt(inputInt());\n    false && !1; }", 2, 15, "Expected Bool but found Int" },
    };

    public static TheoryData<string, int, int, string> NumericTypeErrorData() => new()
    {
        { "int main() { float x = 1; }", 1, 24, "Expected Float but found Int" },
        { "int main() { int x = 1.0; }", 1, 22, "Expected Int but found Float" },
        { "int main() { float x = 0.0; x = 1; }", 1, 33, "Expected Float but found Int" },
        { "int main() { int x = 0; x = 1.0; }", 1, 29, "Expected Int but found Float" },
        { "int main() { float x = true; }", 1, 24, "Expected Float but found Bool" },
        { "int main() { bool b = 1.0; }", 1, 23, "Expected Bool but found Float" },
        { "int main() { printInt(inputInt());\n    1 + 2.0; }", 2, 9, "Expected Int but found Float" },
        { "int main() { 2.0 - 1; }", 1, 20, "Expected Float but found Int" },
        { "int main() { 2 * 1.5; }", 1, 18, "Expected Int but found Float" },
        { "int main() { 3.0 / 2; }", 1, 20, "Expected Float but found Int" },
        { "int main() { 3.0 % 2.0; }", 1, 14, "Expected Int but found Float" },
        { "int main() { 3 % 2.0; }", 1, 18, "Expected Int but found Float" },
        { "int main() { 1 == 1.0; }", 1, 19, "Expected Int but found Float" },
        { "int main() { 1.0 < 2; }", 1, 20, "Expected Float but found Int" },
        { "int main() { if (1.0) {} }", 1, 18, "Expected Bool but found Float" },
        { "int main() { !1.0; }", 1, 15, "Expected Bool but found Float" },
        { "int main() { false && 1.0; }", 1, 23, "Expected Bool but found Float" },
        { "int main() { true || 0.0; }", 1, 22, "Expected Bool but found Float" },
        { "int main() { while (1.0) {} }", 1, 21, "Expected Bool but found Float" },
        { "int main() { for (int i = 0; 1.0; i = i + 1) {} }", 1, 30, "Expected Bool but found Float" },
        { "int main() { for (int i = 0; i < 1; i = 1.0) {} }", 1, 41, "Expected Int but found Float" },
    };

    public static TheoryData<string, int, int, string> NumericFunctionErrorData() => new()
    {
        { "int main() { toFloat(1.0); }", 1, 22, "Expected Int but found Float" },
        { "int main() { toInt(1); }", 1, 20, "Expected Float but found Int" },
        { "int main() { toFloat(true); }", 1, 22, "Expected Int but found Bool" },
        { "int main() { toInt(false); }", 1, 20, "Expected Float but found Bool" },
        { "int main() { printFloat(1); }", 1, 25, "Expected Float but found Int" },
        { "int main() { printInt(1.0); }", 1, 23, "Expected Int but found Float" },
        { "int main() { abs(1.0); }", 1, 18, "Expected Int but found Float" },
        { "int main() { min(1, 2.0); }", 1, 21, "Expected Int but found Float" },
        { "int main() { max(1.0, 2); }", 1, 18, "Expected Int but found Float" },
        { "int main() { toInt(printFloat(1.0)); }", 1, 20, "void" },
        { "int main() { toInt(); }", 1, 14, "argument count" },
        { "int main() { toFloat(1, 2); }", 1, 14, "argument count" },
        { "int main() { inputFloat(1); }", 1, 14, "argument count" },
        { "int main() { printFloat(); }", 1, 14, "argument count" },
        { "void f(float x) {} int main() { f(1); }", 1, 35, "Expected Float but found Int" },
        { "void f(int x) {} int main() { f(1.0); }", 1, 33, "Expected Int but found Float" },
        { "float f() { return 1; } int main() {}", 1, 20, "Expected Float but found Int" },
        { "int f() { return 1.0; } int main() {}", 1, 18, "Expected Int but found Float" },
        { "float f() { return; } int main() {}", 1, 13, "return value" },
        { "float f(bool b) { if (b) { return 1.0; } } int main() {}", 1, 7, "does not return" },
        { "float main() { return 0.0; }", 1, 7, "int main()" },
    };

    public static TheoryData<string, int, int, string> FunctionCallErrorData() => new()
    {
        { "int main() { printInt(); }", 1, 14, "argument" },
        { "int main() { printInt(1, 2); }", 1, 14, "argument" },
        { "int main() { abs(); }", 1, 14, "argument" },
        { "int main() { foo(1); }", 1, 14, "unknown function" },
        { "int main() { int x = 1; x(); }", 1, 25, "not a function" },
        { "int main() { int x = 1; { x(); } }", 1, 27, "not a function" },
        { "void f(int x) { x(); } int main() { f(1); }", 1, 17, "not a function" },
        { "int main() { { int x = 1; } x(); }", 1, 29, "unknown function" },
        { "int main() { main(); }", 1, 14, "main" },
        { "int main() { abs(1, 2); }", 1, 14, "argument" },
        { "int main() { inputInt(1); }", 1, 14, "argument" },
        { "int main() { PrintInt(1); }", 1, 14, "unknown function" },
        { "int f(int x) { return x; } int main() { f(); }", 1, 41, "argument" },
        { "int f() { return 1; } int main() { f(2); }", 1, 36, "argument" },
        { "int main() { min(); }", 1, 14, "argument" },
        { "int main() { max(); }", 1, 14, "argument" },
        { "int main() { printInt(1 == 1); }", 1, 25, "bool" },
    };

    public static TheoryData<string, int, int, string> NameResolutionErrorData() => new()
    {
        { "int main() { x = 1; }", 1, 14, "unknown variable" },
        { "int main() { printInt(x); }", 1, 23, "unknown variable" },
        { "int main() { int x = x + 1; }", 1, 22, "unknown variable" },
        { "int main() { int x = 1; int x = 2; }", 1, 29, "already declared" },
        { "int main() { int x = 1; { int x = 2; } }", 1, 31, "already declared" },
        { "int main() { { int x = 1; } printInt(x); }", 1, 38, "unknown variable" },
        { "int f() { return x; } int main() { int x = 1; printInt(f()); }", 1, 18, "unknown variable" },
        { "int f(int x) { int x = 2; return x; } int main() { f(1); }", 1, 20, "already declared" },
        { "int f(int x, int x) { return x; } int main() { f(1, 2); }", 1, 18, "already declared" },
        { "int f() { return 1; } int main() { int f = 2; }", 1, 40, "already declared" },
        { "int main() { int f = 2; } int f() { return 1; }", 1, 18, "already declared" },
        { "int main() { int printInt = 1; }", 1, 18, "already declared" },
        { "int f(int max) { return max; } int main() { f(1); }", 1, 11, "already declared" },
        { "int main() { abs + 1; }", 1, 14, "not a variable" },
        { "int main() { x; }", 1, 14, "unknown variable" },
        { "int f() { return 1; } int main() { f = 2; }", 1, 36, "not a variable" },
        { "int main() { printInt(x); int x = 1; }", 1, 23, "unknown variable" },
        { "int main() { { int x = 1; } x = 2; }", 1, 29, "unknown variable" },
    };

    public static TheoryData<string, int, int, string> ReturnAndVoidErrorData() => new()
    {
        { "int main() { printInt(1) + 2; }", 1, 14, "void" },
        { "int main() { 1 + printInt(2); }", 1, 18, "void" },
        { "int f() { return; } int main() { f(); }", 1, 11, "return value" },
        { "void f() { return 1; } int main() { f(); }", 1, 12, "void" },
        { "int f() {} int main() { printInt(f()); }", 1, 5, "return" },
        { "void f() { printInt(7); } int main() { int x = f(); }", 1, 48, "void" },
        { "int main() { return; }", 1, 14, "return value" },
        { "void f() {} int main() { printInt(f()); }", 1, 35, "void" },
        { "int main() { int x = 1; x = printInt(2); }", 1, 29, "void" },
        { "int main() { -printInt(2); }", 1, 15, "void" },
        { "int main() { return (printInt(5)); }", 1, 22, "void" },
        { "void f(int a, int b) {} int main() { f(1, printInt(99)); }", 1, 43, "void" },
        { "int f() {} int main() { f(); }", 1, 5, "return" },
        { "void f(int x) { x = printInt(1); } int main() { f(0); }", 1, 21, "void" },
        { "int main() { max(1, printInt(2)); }", 1, 21, "void" },
        { "void f() {} int main() { 2 * f(); }", 1, 30, "void" },
    };

    public static TheoryData<string, int, int, string> WholeProgramSemanticErrorData() => new()
    {
        { "int main() { return 0; x = 1; }", 1, 24, "unknown variable" },
        { "int main() { return 0; return; }", 1, 24, "return value" },
        { "int main() { printInt(inputInt());\n    missing();\n}", 2, 5, "unknown function" },
        { "int main() { printInt(1 / 0); printInt(x); }", 1, 40, "unknown variable" },
        { "int main() { printInt(inputInt()); }\nint f() { return x; }", 2, 18, "unknown variable" },
        { "int main() {}\nint f() {}", 2, 5, "return" },
        { "int main() {}\nvoid f(int x, int x) {}", 2, 19, "already declared" },
        { "int main() {}\nvoid f() { main(); }", 2, 12, "main" },
    };

    public static TheoryData<string, string> MultiLineSourceData() => new()
    {
        { "int main()\n{\n    printInt(1);\n\tprintInt(2);\n}\n", "1\n2\n" },
        { "int main()\r\n{\r\n    printInt(1);\r\n\tprintInt(2);\r\n}\r\n", "1\n2\n" },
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

    public static TheoryData<string, string> ExitCodeData() => new()
    {
        { "int main() { return 0; }", string.Empty },
        { "int main() { return 1; }", string.Empty },
        { "int main() { return -1; }", string.Empty },
        { "int main() { return -2147483647; }", string.Empty },
        { "int main() { return 2147483647; }", string.Empty },
        { "int main() { printInt(4); return 2; }", "4\n" },
    };

    public static TheoryData<string, string> BooleanData() => new()
    {
        { "int main() { true; false; }", string.Empty },
        { "int main() { bool b = false; b = !b; if (b) { printInt(7); } }", "7\n" },
        { "bool invert(bool b) { return !b; } int main() { if (invert(false)) { printInt(8); } }", "8\n" },
        { "int main() { bool run = true; while (run) { printInt(9); run = false; } }", "9\n" },
        { BranchOn("true"), "1\n" },
        { BranchOn("false"), "0\n" },
        { BranchOn("!true"), "0\n" },
        { BranchOn("!false"), "1\n" },
        { BranchOn("!!true"), "1\n" },
        { BranchOn("false && false"), "0\n" },
        { BranchOn("false && true"), "0\n" },
        { BranchOn("true && false"), "0\n" },
        { BranchOn("true && true"), "1\n" },
        { BranchOn("false || false"), "0\n" },
        { BranchOn("false || true"), "1\n" },
        { BranchOn("true || false"), "1\n" },
        { BranchOn("true || true"), "1\n" },
        { BranchOn("!false && false"), "0\n" },
        { BranchOn("true || false && false"), "1\n" },
        { BranchOn("(true || false) && false"), "0\n" },
        { BranchOn("1 < 2 && 3 > 4 || !(5 == 6)"), "1\n" },
        { BranchOn("false && 1 / 0 == 0"), "0\n" },
        { BranchOn("true || 1 / 0 == 0"), "1\n" },
    };

    public static TheoryData<string, string> IfStatementData() => new()
    {
        { "int main() { if (1 < 2) { printInt(1); } }", "1\n" },
        { "int main() { if (2 < 2) { printInt(1); } printInt(2); }", "2\n" },
        { "int main() { if (3 > 2) { printInt(1); } else { printInt(0); } }", "1\n" },
        { "int main() { if (2 > 2) { printInt(1); } else { printInt(0); } }", "0\n" },
        { "int main() { if (2 <= 2) { printInt(1); } }", "1\n" },
        { "int main() { if (2 >= 2) { printInt(1); } }", "1\n" },
        { BranchOn("2 >= 3"), "0\n" },
        { BranchOn("3 >= 2"), "1\n" },
        { "int main() { if (1 + 2 * 3 == 7) { printInt(1); } }", "1\n" },
        { "int main() { if (3 != 3) { printInt(1 / 0); } else { printInt(0); } }", "0\n" },
        { "int f(int x) { if (x > 0) { return x; } else { return -x; } } int main() { printInt(f(-3)); }", "3\n" },
        { "int main() { 1 < 2; printInt(7); }", "7\n" },
        {
            """
            int f(bool b) {
                if (b) {
                    return 1;
                }
                return 2;
            }

            int main() {
                printInt(f(true));
                printInt(f(false));
            }
            """,
            "1\n2\n"
        },
        {
            """
            int f(int x) {
                if (x < 0) {
                    return -1;
                } else {
                    if (x == 0) {
                        return 0;
                    } else {
                        return 1;
                    }
                }
            }

            int main() {
                printInt(f(-5));
                printInt(f(0));
                printInt(f(5));
            }
            """,
            "-1\n0\n1\n"
        },
    };

    public static TheoryData<string, string> WhileStatementData() => new()
    {
        { "int main() { while (1 > 2) { printInt(1 / 0); } printInt(7); }", "7\n" },
        { "int main() { int i = 3; while (i > 0) { printInt(i); i = i - 1; } }", "3\n2\n1\n" },
        { "int main() { int i = 0; while (i < 3) { int x = i * 2; printInt(x); i = i + 1; } }", "0\n2\n4\n" },
        { "int main() { int i = 0; while (i < 2) { i = i + 1; return 0; } printInt(9); }", string.Empty },
    };

    public static TheoryData<string, string> ForStatementData() => new()
    {
        { "int main() { for (int i = 3; i < 3; i = i + 1) { printInt(i); } }", string.Empty },
        { "int main() { for (int i = 0; i < 3; i = i + 1) { printInt(i); } }", "0\n1\n2\n" },
        { "int main() { for (int i = 2; i > 0; i = i - 1) { printInt(i); } int i = 7; printInt(i); }", "2\n1\n7\n" },
        { "int main() { for (int i = 0; i < 1; i = i / 0) { printInt(i); return 0; } }", "0\n" },
    };

    public static TheoryData<string, string> BreakStatementData() => new()
    {
        { "int main() { int i = 0; while (i < 3) { i = i + 1; break; } printInt(i); }", "1\n" },
        { "int main() { for (int i = 0; i < 5; i = i + 1) { if (i == 2) { break; } printInt(i); } }", "0\n1\n" },
        { "int main() { for (int i = 0; i < 1; i = i / 0) { break; } printInt(7); }", "7\n" },
        {
            """
            int main() {
                for (int i = 1; i <= 2; i = i + 1) {
                    int j = 0;
                    while (j < 3) {
                        j = j + 1;
                        printInt(i);
                        break;
                    }
                    printInt(0);
                }
            }
            """,
            "1\n0\n2\n0\n"
        },
    };

    public static TheoryData<string, string, string, string> ShortCircuitData() => new()
    {
        { BranchOn("inputInt() > 0 && inputInt() < 0"), "0\n-2\n7\n", "0\n", "-2\n7\n" },
        { BranchOn("inputInt() > 0 && inputInt() < 0"), "1\n-2\n7\n", "1\n", "7\n" },
        { BranchOn("inputInt() > 0 || inputInt() < 0"), "1\n-2\n7\n", "1\n", "-2\n7\n" },
        { BranchOn("inputInt() > 0 || inputInt() < 0"), "0\n-2\n7\n", "1\n", "7\n" },
    };

    [Theory]
    [MemberData(nameof(BasicProgramData))]
    [MemberData(nameof(ArithmeticData))]
    [MemberData(nameof(FloatArithmeticData))]
    [MemberData(nameof(FloatComparisonData))]
    [MemberData(nameof(NumericConversionData))]
    [MemberData(nameof(RemainderData))]
    [MemberData(nameof(BuiltinFunctionData))]
    [MemberData(nameof(VariableAndScopeData))]
    [MemberData(nameof(UserFunctionData))]
    [MemberData(nameof(ReturnData))]
    [MemberData(nameof(ExitCodeData))]
    [MemberData(nameof(MultiLineSourceData))]
    [MemberData(nameof(BooleanData))]
    [MemberData(nameof(IfStatementData))]
    [MemberData(nameof(WhileStatementData))]
    [MemberData(nameof(ForStatementData))]
    [MemberData(nameof(BreakStatementData))]
    public void Run_ValidProgram_WritesExpectedOutput(string source, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(IntegerInputData))]
    [MemberData(nameof(InputEvaluationData))]
    [MemberData(nameof(CompleteProgramData))]
    public void Run_ProgramWithInput_WritesExpectedOutput(string source, string input, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(ProgramSyntaxErrorData))]
    [MemberData(nameof(ExpressionSyntaxErrorData))]
    [MemberData(nameof(IntegerLiteralErrorData))]
    public void Run_SyntaxError_ReportsPositionAndMessage(
        string source, int line, int column, string messagePart)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        AssertDiagnostic(result, line, column, "syntax error", messagePart);
    }

    [Theory]
    [MemberData(nameof(LexicalErrorData))]
    public void Run_LexicalError_ReportsPositionAndMessage(
        string source, int line, int column, string messagePart)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        AssertDiagnostic(result, line, column, "lexical error", messagePart);
    }

    [Theory]
    [MemberData(nameof(ArithmeticErrorData))]
    [MemberData(nameof(InputErrorData))]
    public void Run_RuntimeError_ReportsPositionAndMessage(
        string source, string input, int line, int column, string messagePart, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result =
            InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        AssertDiagnostic(result, line, column, "runtime error", messagePart);
    }

    [Theory]
    [MemberData(nameof(SemanticErrorData))]
    [MemberData(nameof(BooleanTypeErrorData))]
    [MemberData(nameof(BooleanOperatorErrorData))]
    [MemberData(nameof(NumericTypeErrorData))]
    [MemberData(nameof(NumericFunctionErrorData))]
    [MemberData(nameof(FunctionCallErrorData))]
    [MemberData(nameof(NameResolutionErrorData))]
    [MemberData(nameof(ReturnAndVoidErrorData))]
    [MemberData(nameof(WholeProgramSemanticErrorData))]
    public void Run_SemanticError_ReportsPositionAndMessage(
        string source, int line, int column, string messagePart)
    {
        const string input = "7\n8\n";
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result =
            InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        AssertDiagnostic(result, line, column, "semantic error", messagePart);
        Assert.Equal(input, stdin.ReadToEnd());
    }

    [Theory]
    [MemberData(nameof(ReadConsumptionData))]
    [MemberData(nameof(ShortCircuitData))]
    public void Run_Read_ConsumesOneLinePerCall(string source, string input, string expectedOutput, string expectedRemainingInput)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
        Assert.Equal(expectedRemainingInput, stdin.ReadToEnd());
    }

    [Theory]
    [MemberData(nameof(FrontEndStopsBeforeExecutionData))]
    [MemberData(nameof(RuntimeStopsOnErrorData))]
    public void Run_Error_PreservesExpectedInputAndOutput(
        string source,
        string input,
        int line,
        int column,
        string expectedErrorKind,
        string messagePart,
        string expectedOutput,
        string expectedRemainingInput)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        AssertDiagnostic(result, line, column, expectedErrorKind, messagePart);
        Assert.Equal(expectedRemainingInput, stdin.ReadToEnd());
    }

    private static string BranchOn(string condition)
    {
        return $"int main() {{ if ({condition}) {{ printInt(1); }} else {{ printInt(0); }} }}";
    }

    private static void AssertDiagnostic(
        InterpreterTestRunner.RunResult result, int line, int column, string kind, string messagePart)
    {
        string prefix = $"{result.SourcePath}:{line}:{column}: {kind}: ";
        using StringReader stderr = new(result.Error);
        string diagnostic = stderr.ReadLine() ?? string.Empty;

        Assert.StartsWith(prefix, diagnostic, StringComparison.Ordinal);
        Assert.Contains(messagePart, diagnostic[prefix.Length..], StringComparison.OrdinalIgnoreCase);
        Assert.Null(stderr.ReadLine());
    }
}