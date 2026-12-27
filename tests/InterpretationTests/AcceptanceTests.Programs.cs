using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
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

    public static TheoryData<string, string> MultiLineSourceData() => new()
    {
        { "int main()\n{\n    printInt(1);\n\tprintInt(2);\n}\n", "1\n2\n" },
        { "int main()\r\n{\r\n    printInt(1);\r\n\tprintInt(2);\r\n}\r\n", "1\n2\n" },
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
}