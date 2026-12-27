using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
{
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
        {
            """
            int main() {
                int i = 0;
                while (i < 3) {
                    while (i < 3) {
                        i = i + 1;
                        break;
                    }
                    printInt(i);
                    break;
                }
                printInt(7);
            }
            """,
            "1\n7\n"
        },
        {
            """
            int main() {
                for (int i = 0; i < 2; i = i / 0) {
                    for (int j = 0; j < 2; j = j / 0) {
                        printInt(j);
                        break;
                    }
                    printInt(7);
                    break;
                }
            }
            """,
            "0\n7\n"
        },
    };

    public static TheoryData<string, string, string, string> ShortCircuitData() => new()
    {
        { BranchOn("inputInt() > 0 && inputInt() < 0"), "0\n-2\n7\n", "0\n", "-2\n7\n" },
        { BranchOn("inputInt() > 0 && inputInt() < 0"), "1\n-2\n7\n", "1\n", "7\n" },
        { BranchOn("inputInt() > 0 || inputInt() < 0"), "1\n-2\n7\n", "1\n", "-2\n7\n" },
        { BranchOn("inputInt() > 0 || inputInt() < 0"), "0\n-2\n7\n", "1\n", "7\n" },
    };
}