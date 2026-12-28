using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
{
    public static TheoryData<string, int, int, string> LexicalErrorData() => new()
    {
        { "@", 1, 1, "@" },
        { "int main() {} @", 1, 15, "@" },
        { "int main() { printInt(1 @); }", 1, 25, "@" },
        { "int main() { printInt(inputInt(@)); }", 1, 32, "@" },
        { "int main() { @ }", 1, 14, "@" },
        { "int main() { printInt(1 & 2); }", 1, 25, "&&" },
        { "int main() { printInt(1 | 2); }", 1, 25, "||" },
        { "int main() { \"abc", 1, 14, "Unterminated" },
        { "int main() { \"\\q\"; }", 1, 14, "escape" },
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
}