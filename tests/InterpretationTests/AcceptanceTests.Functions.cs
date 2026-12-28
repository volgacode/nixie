using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
{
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
        {
            """
            int f(int x) {
                while (x > 0) {
                    x = x - 1;
                    return x;
                }
                return -1;
            }

            int main() {
                int x = 4;
                printInt(f(x));
                printInt(x);
            }
            """,
            "3\n4\n"
        },
        {
            """
            int step(int i) {
                printInt(i);
                return i + 1;
            }

            int f() {
                for (int i = 1; i <= 3; i = step(i)) {
                    if (i == 2) {
                        return i;
                    }
                }
                return -1;
            }

            int main() {
                printInt(f());
                printInt(7);
            }
            """,
            "1\n2\n7\n"
        },
    };
}