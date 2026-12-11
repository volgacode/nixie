using Xunit;

namespace InterpretationTests;

public class AcceptanceTests
{
    private const string InvoiceTotal = """
        // Amounts in cents. Price and quantity are non-negative.
        // Discount: 10% of the amount above 1000 cents, capped at 500 cents.
        // Tax: 20% of the discounted amount, rounded down to whole cents.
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
    };

    public static TheoryData<string, int, int, string> ProgramSyntaxErrorData() => new()
    {
        { string.Empty, 1, 1, "Expected 'int' or 'void' but found end of file" },
        { "main() { }", 1, 1, "Expected 'int' or 'void' but found 'main'" },
        { "int main {}", 1, 10, "Expected '(' but found '{'" },
        { "int main()", 1, 11, "Expected '{' but found end of file" },
        { "int main() { } x", 1, 16, "Expected end of file but found 'x'" },
        { "int main() { printInt(1) }", 1, 26, "Expected ';' but found '}'" },
        { "int main() { printInt(1; }", 1, 24, "Expected ')' but found ';'" },
        { "int main() { printInt(1);", 1, 26, "Expected '}' but found end of file" },
        { "int main() { printInt(1); } }", 1, 29, "Expected end of file but found '}'" },
        { "int main() { int x; }", 1, 19, "Expected '=' but found ';'" },
        { "int main() {\n    printInt(1);\n    printInt(2)\n}", 4, 1, "Expected ';' but found '}'" },
        { "int main() { int x = 1; x + 1 = 2; }", 1, 31, "Expected ';' but found '='" },
        { "int main() { int x = 1; int y = 2; x = y = 3; }", 1, 42, "Expected ';' but found '='" },
        { "int x = 1; int main() {}", 1, 7, "Expected '(' but found '='" },
    };

    public static TheoryData<string, int, int, string> ExpressionSyntaxErrorData() => new()
    {
        { "int main() { printInt(1 2); }", 1, 25, "Expected ')' but found '2'" },
        { "int main() { printInt(1);; }", 1, 26, "Expected expression but found ';'" },
        { "int main() { printInt(1); printInt(2) }", 1, 39, "Expected ';' but found '}'" },
        { "int main() { 1 + ; }", 1, 18, "Expected expression but found ';'" },
        { "int main() { 1 + 2 }", 1, 20, "Expected ';' but found '}'" },
        { "int main() { printInt((1 + 2); }", 1, 30, "Expected ')' but found ';'" },
        { "int main() { printInt(*2); }", 1, 23, "Expected expression but found '*'" },
        { "int main() { printInt(2 * * 3); }", 1, 27, "Expected expression but found '*'" },
        { "int main() { printInt(1); printInt(1 + ); printInt(2); }", 1, 40, "Expected expression but found ')'" },
        { "int main() { printInt(+1); }", 1, 23, "Expected expression but found '+'" },
        { "int main() { true; }", 1, 14, "Expected expression but found 'true'" },
        { "int main() { if (1) { } }", 1, 14, "Expected expression but found 'if'" },
        { "int main() { printInt(1 == 1); }", 1, 25, "Expected ')' but found '=='" },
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
        { "@", 1, 1, "Unexpected character '@'" },
        { "int main() {} @", 1, 15, "Unexpected character '@'" },
        { "int main() { printInt(1 @); }", 1, 25, "Unexpected character '@'" },
        { "int main() { printInt(inputInt(@)); }", 1, 32, "Unexpected character '@'" },
        { "int main() { @ }", 1, 14, "Unexpected character '@'" },
        { "int main() { printInt(1 & 2); }", 1, 25, "expected '&&'" },
        { "int main() { printInt(1 | 2); }", 1, 25, "expected '||'" },
        { "int main() { \"abc", 1, 14, "Unterminated string literal" },
        { "int main() { \"\\q\"; }", 1, 14, "Invalid escape sequence in string literal" },
    };

    public static TheoryData<string, string, int, int, string, string> ArithmeticErrorData() => new()
    {
        { "int main() { printInt(1 / 0); }", string.Empty, 1, 25, "Division by zero", string.Empty },
        { "int main() { printInt(2147483647 + 1); }", string.Empty, 1, 34, "Integer overflow in '+'", string.Empty },
        { "int main() { printInt(65536 * 65536); }", string.Empty, 1, 29, "Integer overflow in '*'", string.Empty },
        { "int main() { printInt(1); printInt(1 / 0); printInt(2); }", string.Empty, 1, 38, "Division by zero", "1\n" },
        { "int main() { 1 / 0; printInt(2); }", string.Empty, 1, 16, "Division by zero", string.Empty },
        { "int main() { printInt(-2147483647 + -1); }", string.Empty, 1, 35, "Integer overflow in '+'", string.Empty },
        { "int main() { printInt(-2147483647 - 1); }", string.Empty, 1, 35, "Integer overflow in '-'", string.Empty },
        { "int main() { printInt(-1073741824 * 2); }", string.Empty, 1, 35, "Integer overflow in '*'", string.Empty },
        { "int main() { printInt(2147483647 - -1); }", string.Empty, 1, 34, "Integer overflow in '-'", string.Empty },
        { "int main() { printInt((-2147483647 - 1) + -1); }", string.Empty, 1, 36, "Integer overflow in '-'", string.Empty },
    };

    public static TheoryData<string, string, int, int, string, string> InputErrorData() => new()
    {
        { "int main() { printInt(inputInt()); }", string.Empty, 1, 23, "unexpected end of input", string.Empty },
        { "int main() { printInt(inputInt()); }", "\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "abc\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "1 2\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "3000000000\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "-2147483648\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "   \n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "42\0\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "\v42\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "\u00A042\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "+\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "-\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "\u0661\u0662\n", 1, 23, "not a valid 32-bit integer", string.Empty },
        { "int main() { printInt(inputInt()); }", "+ 42\n", 1, 23, "not a valid 32-bit integer", string.Empty },
    };

    public static TheoryData<string, string, int, int, string, string> SemanticErrorData() => new()
    {
        { "int foo() { }", string.Empty, 1, 1, "Entry point 'main' was not found", string.Empty },
        { "void main() {}", string.Empty, 1, 6, "Entry point must be int main()", string.Empty },
        { "int Main() {}", string.Empty, 1, 1, "Entry point 'main' was not found", string.Empty },
        { "int main(int a) { }", string.Empty, 1, 5, "Entry point must be int main()", string.Empty },
        { "int main() {} int main() {}", string.Empty, 1, 19, "Duplicate function 'main'", string.Empty },
        { "int f() { return 1; } int f(int x) { return x; } int main() { f(); }", string.Empty, 1, 27, "Duplicate function 'f'", string.Empty },
        { "int main() {} int abs(int x) { return x; }", string.Empty, 1, 19, "Duplicate function 'abs'", string.Empty },
    };

    public static TheoryData<string, string, int, int, string, string> FunctionCallErrorData() => new()
    {
        { "int main() { printInt(); }", string.Empty, 1, 14, "Invalid argument count for 'printInt'", string.Empty },
        { "int main() { printInt(1, 2); }", string.Empty, 1, 14, "Invalid argument count for 'printInt'", string.Empty },
        { "int main() { abs(); }", string.Empty, 1, 14, "Invalid argument count for 'abs'", string.Empty },
        { "int main() { foo(1); }", string.Empty, 1, 14, "Unknown function 'foo'", string.Empty },
        { "int main() { int x = 1; x(); }", string.Empty, 1, 25, "'x' is not a function", string.Empty },
        { "int main() { int x = 1; { x(); } }", string.Empty, 1, 27, "'x' is not a function", string.Empty },
        { "void f(int x) { x(); } int main() { f(1); }", string.Empty, 1, 17, "'x' is not a function", string.Empty },
        { "int main() { { int x = 1; } x(); }", string.Empty, 1, 29, "Unknown function 'x'", string.Empty },
        { "int main() { main(); }", string.Empty, 1, 14, "Calling 'main' is not allowed", string.Empty },
        { "int main() { abs(1, 2); }", string.Empty, 1, 14, "Invalid argument count for 'abs'", string.Empty },
        { "int main() { inputInt(1); }", string.Empty, 1, 14, "Invalid argument count for 'inputInt'", string.Empty },
        { "int main() { PrintInt(1); }", string.Empty, 1, 14, "Unknown function 'PrintInt'", string.Empty },
        { "int f(int x) { return x; } int main() { f(); }", string.Empty, 1, 41, "Invalid argument count for 'f'", string.Empty },
        { "int f() { return 1; } int main() { f(2); }", string.Empty, 1, 36, "Invalid argument count for 'f'", string.Empty },
        { "int main() { min(); }", string.Empty, 1, 14, "Invalid argument count for 'min'", string.Empty },
        { "int main() { max(); }", string.Empty, 1, 14, "Invalid argument count for 'max'", string.Empty },
        { "int f() { return f(); } int main() { f(); }", string.Empty, 1, 18, "Recursive call to 'f' is not supported", string.Empty },
        { "int f() { return g(); } int g() { return f(); } int main() { f(); }", string.Empty, 1, 42, "Recursive call to 'f' is not supported", string.Empty },
    };

    public static TheoryData<string, string, int, int, string, string> NameResolutionErrorData() => new()
    {
        { "int main() { x = 1; }", string.Empty, 1, 14, "Unknown variable 'x'", string.Empty },
        { "int main() { printInt(x); }", string.Empty, 1, 23, "Unknown variable 'x'", string.Empty },
        { "int main() { int x = x + 1; }", string.Empty, 1, 22, "Unknown variable 'x'", string.Empty },
        { "int main() { int x = 1; int x = 2; }", string.Empty, 1, 29, "Name 'x' is already declared", string.Empty },
        { "int main() { int x = 1; { int x = 2; } }", string.Empty, 1, 31, "Name 'x' is already declared", string.Empty },
        { "int main() { { int x = 1; } printInt(x); }", string.Empty, 1, 38, "Unknown variable 'x'", string.Empty },
        { "int f() { return x; } int main() { int x = 1; printInt(f()); }", string.Empty, 1, 18, "Unknown variable 'x'", string.Empty },
        { "int f(int x) { int x = 2; return x; } int main() { f(1); }", string.Empty, 1, 20, "Name 'x' is already declared", string.Empty },
        { "int f(int x, int x) { return x; } int main() { f(1, 2); }", string.Empty, 1, 18, "Name 'x' is already declared", string.Empty },
        { "int f() { return 1; } int main() { int f = 2; }", string.Empty, 1, 40, "Name 'f' is already declared", string.Empty },
        { "int main() { int printInt = 1; }", string.Empty, 1, 18, "Name 'printInt' is already declared", string.Empty },
        { "int f(int max) { return max; } int main() { f(1); }", string.Empty, 1, 11, "Name 'max' is already declared", string.Empty },
        { "int main() { abs + 1; }", string.Empty, 1, 14, "Unknown variable 'abs'", string.Empty },
    };

    public static TheoryData<string, string, int, int, string, string> ReturnAndVoidErrorData() => new()
    {
        { "int main() { printInt(1) + 2; }", string.Empty, 1, 14, "A void function cannot be used as a value", string.Empty },
        { "int main() { 1 + printInt(2); }", string.Empty, 1, 18, "A void function cannot be used as a value", string.Empty },
        { "int f() { return; } int main() { f(); }", string.Empty, 1, 11, "A return value is required", string.Empty },
        { "void f() { return 1; } int main() { f(); }", string.Empty, 1, 12, "A void function cannot return a value", string.Empty },
        { "int f() {} int main() { printInt(f()); }", string.Empty, 1, 34, "Function 'f' did not return a value", string.Empty },
        { "void f() {} int main() { int x = f(); }", string.Empty, 1, 34, "A void function cannot be used as a value", string.Empty },
        { "int main() { return; }", string.Empty, 1, 14, "A return value is required", string.Empty },
        { "void f() {} int main() { printInt(f()); }", string.Empty, 1, 35, "A void function cannot be used as a value", string.Empty },
        { "int main() { int x = 1; x = printInt(2); }", string.Empty, 1, 29, "A void function cannot be used as a value", string.Empty },
        { "int main() { -printInt(2); }", string.Empty, 1, 15, "A void function cannot be used as a value", string.Empty },
        { "int main() { return (printInt(5)); }", string.Empty, 1, 22, "A void function cannot be used as a value", string.Empty },
    };

    public static TheoryData<string, string> MultiLineSourceData() => new()
    {
        { "int main()\n{\n    printInt(1);\n\tprintInt(2);\n}\n", "1\n2\n" },
        { "int main()\r\n{\r\n    printInt(1);\r\n\tprintInt(2);\r\n}\r\n", "1\n2\n" },
    };

    public static TheoryData<string, string, string, string> ReadConsumptionData() => new()
    {
        { "int main() { printInt(inputInt()); }", "1\n2\n3\n", "1\n", "2" },
        { "int main() { printInt(inputInt()); }", "-5\r\n7\r\n", "-5\n", "7" },
    };

    public static TheoryData<string, string, string, string, string, string> FrontEndStopsBeforeExecutionData() => new()
    {
        { "int main() { @ printInt(inputInt()); }", "7\n", "lexical error", "Unexpected character '@'", string.Empty, "7" },
        { "int main() { printInt(1); printInt(2 + ); printInt(inputInt()); }", "7\n", "syntax error", "Expected expression but found ')'", string.Empty, "7" },
        { "int main() { printInt(inputInt()); printInt(2 + ); printInt(inputInt()); }", "7\n8\n", "syntax error", "Expected expression but found ')'", string.Empty, "7" },
        { "int main() { printInt(inputInt()); } @", "7\n8\n", "lexical error", "Unexpected character '@'", string.Empty, "7" },
        { "int main() { printInt(1 / 0); printInt(2 + ); }", "7\n", "syntax error", "Expected expression but found ')'", string.Empty, "7" },
        { "int main() { printInt(1 / 0); @ }", "7\n", "lexical error", "Unexpected character '@'", string.Empty, "7" },
        { "int main() { printInt(inputInt()); } int f() { return 1 + ; }", "42\n", "syntax error", "Expected expression but found ';'", string.Empty, "42" },
    };

    public static TheoryData<string, string, string, string, string, string> RuntimeStopsOnErrorData() => new()
    {
        { "int main() { printInt(1); printInt(1 / 0); printInt(inputInt()); }", "7\n", "runtime error", "Division by zero", "1\n", "7" },
        { "int main() { printInt(inputInt()); printInt(1 / 0); printInt(inputInt()); }", "7\n8\n", "runtime error", "Division by zero", "7\n", "8" },
        { "int main() { foo(inputInt()); }", "7\n", "runtime error", "Unknown function 'foo'", string.Empty, "7" },
        { "int main() { abs(inputInt(), 1); }", "7\n", "runtime error", "Invalid argument count for 'abs'", string.Empty, "7" },
        { "int main() { int x = printInt(inputInt()); }", "7\n", "runtime error", "A void function cannot be used as a value", string.Empty, "7" },
        { "int main() { main(inputInt()); }", "7\n", "runtime error", "Calling 'main' is not allowed", string.Empty, "7" },
        { "int f(int x) { return f(inputInt()); } int main() { f(0); }", "7\n", "runtime error", "Recursive call to 'f' is not supported", string.Empty, "7" },
        { "void f(int a, int b) {} int main() { f(inputInt(), printInt(99)); }", "7\n8\n", "runtime error", "A void function cannot be used as a value", string.Empty, "8" },
        { "int main() { int x = 1; int x = inputInt(); }", "7\n", "runtime error", "Name 'x' is already declared", string.Empty, "7" },
        { "int main() { int x = 1; { int x = inputInt(); } }", "7\n", "runtime error", "Name 'x' is already declared", string.Empty, "7" },
        { "int main() { int printInt = inputInt(); }", "7\n", "runtime error", "Name 'printInt' is already declared", string.Empty, "7" },
        { "int f() { return 1; } int main() { int f = inputInt(); }", "7\n", "runtime error", "Name 'f' is already declared", string.Empty, "7" },
        { "int main() { x = inputInt(); }", "7\n", "runtime error", "Unknown variable 'x'", string.Empty, "7" },
        { "void f() { return inputInt(); } int main() { f(); }", "42\n", "runtime error", "A void function cannot return a value", string.Empty, "42" },
        { "int main() { int x = 1; x(inputInt()); }", "42\n", "runtime error", "'x' is not a function", string.Empty, "42" },
    };

    public static TheoryData<string, int, string> ExitCodeData() => new()
    {
        { "int main() { return 0; }", 0, string.Empty },
        { "int main() { return 1; }", 0, string.Empty },
        { "int main() { printInt(4); return 2; }", 0, "4\n" },
        { "int main() { { return 7; } printInt(2); }", 0, string.Empty },
        { "int main() { return f(); } int f() { return 9; }", 0, string.Empty },
        { "int main() { return 255; }", 0, string.Empty },
        { "int main() { return 256; }", 0, string.Empty },
        { "int main() { return 257; }", 0, string.Empty },
        { "int main() { return -1; }", 0, string.Empty },
        { "int main() { return -256; }", 0, string.Empty },
        { "int main() { return -2147483647; }", 0, string.Empty },
        { "int main() { return 2147483647; }", 0, string.Empty },
    };

    [Theory]
    [MemberData(nameof(ExitCodeData))]
    public void Run_MainReturnsValue_ReturnsSuccessExitCode(string source, int expectedExitCode, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(expectedExitCode, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(BasicProgramData))]
    [MemberData(nameof(ArithmeticData))]
    [MemberData(nameof(BuiltinFunctionData))]
    [MemberData(nameof(VariableAndScopeData))]
    [MemberData(nameof(UserFunctionData))]
    [MemberData(nameof(ReturnData))]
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
    public void Run_Read_UsesInputLines(string source, string input, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(CompleteProgramData))]
    public void Run_CompleteProgram_WritesExpectedOutput(string source, string input, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(MultiLineSourceData))]
    public void Run_MultiLineSource_IsAccepted(string source, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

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
        Assert.StartsWith($"{result.SourcePath}:{line}:{column}: syntax error: ", result.Error, StringComparison.Ordinal);
        Assert.Contains(messagePart, result.Error);
    }

    [Theory]
    [MemberData(nameof(LexicalErrorData))]
    public void Run_LexicalError_ReportsPositionAndMessage(
        string source, int line, int column, string messagePart)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        Assert.StartsWith($"{result.SourcePath}:{line}:{column}: lexical error: ", result.Error, StringComparison.Ordinal);
        Assert.Contains(messagePart, result.Error);
    }

    [Theory]
    [MemberData(nameof(ArithmeticErrorData))]
    [MemberData(nameof(InputErrorData))]
    [MemberData(nameof(FunctionCallErrorData))]
    [MemberData(nameof(NameResolutionErrorData))]
    [MemberData(nameof(ReturnAndVoidErrorData))]
    public void Run_RuntimeError_ReportsPositionAndMessage(
        string source, string input, int line, int column, string messagePart, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result =
            InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.StartsWith($"{result.SourcePath}:{line}:{column}: runtime error: ", result.Error, StringComparison.Ordinal);
        Assert.Contains(messagePart, result.Error);
    }

    [Theory]
    [MemberData(nameof(SemanticErrorData))]
    public void Run_SemanticError_ReportsPositionAndMessage(
        string source, string input, int line, int column, string messagePart, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result =
            InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.StartsWith(
            $"{result.SourcePath}:{line}:{column}: semantic error: ",
            result.Error,
            StringComparison.Ordinal);
        Assert.Contains(messagePart, result.Error);
    }

    [Theory]
    [MemberData(nameof(ReadConsumptionData))]
    public void Run_Read_ConsumesOneLinePerCall(string source, string input, string expectedOutput, string nextLine)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
        Assert.Equal(nextLine, stdin.ReadLine());
    }

    [Theory]
    [MemberData(nameof(FrontEndStopsBeforeExecutionData))]
    [MemberData(nameof(RuntimeStopsOnErrorData))]
    public void Run_Error_PreservesExpectedInputAndOutput(
        string source,
        string input,
        string expectedErrorKind,
        string expectedMessage,
        string expectedOutput,
        string nextLine)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.EndsWith(
            $": {expectedErrorKind}: {expectedMessage}{Environment.NewLine}",
            result.Error);
        Assert.Equal(nextLine, stdin.ReadLine());
    }
}