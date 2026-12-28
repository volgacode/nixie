using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
{
    public static TheoryData<string, int, int, string> SemanticErrorData() => new()
    {
        { "int foo() { printInt(inputInt()); return 0; }", 1, 1, "main" },
        { "void main() { printInt(inputInt()); }", 1, 6, "int main()" },
        { "int Main() { return 0; }", 1, 1, "main" },
        { "int main(int a) { printInt(inputInt()); }", 1, 5, "int main()" },
        { "int main() { printInt(inputInt()); }\nint main() {}", 2, 5, "Duplicate" },
        { "int f() { return 1; } int f(int x) { return x; } int main() { f(); }", 1, 27, "Duplicate" },
        { "int main() { printInt(inputInt()); }\nint abs(int x) { return x; }", 2, 5, "Duplicate" },
        { "int main() { if (1) { } }", 1, 18, "bool" },
        { "int main() { while (0) {} }", 1, 21, "bool" },
        { "int main() { for (int i = 0; i; i = i + 1) {} }", 1, 30, "bool" },
        { "int main() { break; }", 1, 14, "break" },
        { "int main() { return 0; break; }", 1, 24, "break" },
        { "int main() { while (false) {} break; }", 1, 31, "break" },
        { "int main() { for (int i = 0; i < 1; i = i + 1) {} break; }", 1, 51, "break" },
        { "int main() { for (int i = 0; i < 1; i = i + 1) {} i = 2; }", 1, 51, "Unknown variable" },
        { "int main() { for (int i = 0; i < 1; i = x) { int x = 1; } }", 1, 41, "Unknown variable" },
        { "int f(int x) { if (x > 0) { return x; } } int main() {}", 1, 5, "return" },
        { "int f() { while (1 < 2) { return 1; } } int main() {}", 1, 5, "return" },
        { "int f(bool b) { if (b) { return 1; } else {} } int main() {}", 1, 5, "does not return" },
        { "int f(bool b) { if (b) {} else { return 1; } } int main() {}", 1, 5, "does not return" },
        { "int f(bool b) { if (b) {} else {} } int main() {}", 1, 5, "does not return" },
        { "int f() { for (int i = 0; true; i = i + 1) { return i; } } int main() {}", 1, 5, "does not return" },
        { "int main() { if (1 < 0) { printInt(missing); } }", 1, 36, "Unknown variable" },
        { "int main() { if ((1 < 2) == 1) {} }", 1, 21, "int" },
    };

    public static TheoryData<string, int, int, string> BooleanTypeErrorData() => new()
    {
        { "int main() { bool b = 1; }", 1, 23, "Expected bool but found int" },
        { "int main() { int x = false; }", 1, 22, "Expected int but found bool" },
        { "int main() { bool b = true; b = 0; }", 1, 33, "Expected bool but found int" },
        { "int main() { int x = 0; x = true; }", 1, 29, "Expected int but found bool" },
        { "void f(bool b) {} int main() { f(1); }", 1, 34, "Expected bool but found int" },
        { "void f(int x) {} int main() { f(true); }", 1, 33, "Expected int but found bool" },
        { "int main() { printInt(false); }", 1, 23, "Expected int but found bool" },
        { "bool f() { return 1; } int main() {}", 1, 19, "Expected bool but found int" },
        { "int f() { return true; } int main() {}", 1, 18, "Expected int but found bool" },
        { "bool f() { return; } int main() {}", 1, 12, "return value" },
        { "bool f(bool b) { if (b) { return true; } } int main() {}", 1, 6, "does not return" },
        { "bool main() { return true; }", 1, 6, "int main()" },
    };

    public static TheoryData<string, int, int, string> BooleanOperatorErrorData() => new()
    {
        { "int main() { !1; }", 1, 15, "Expected bool but found int" },
        { "int main() { -true; }", 1, 15, "Expected int or float but found bool" },
        { "int main() { true + 1; }", 1, 14, "Expected int or float but found bool" },
        { "int main() { 1 < false; }", 1, 18, "Expected int but found bool" },
        { "int main() { true == false; }", 1, 14, "Expected int or float but found bool" },
        { "int main() { 1 && true; }", 1, 14, "Expected bool but found int" },
        { "int main() { 0 || false; }", 1, 14, "Expected bool but found int" },
        { "int main() { false && 1; }", 1, 23, "Expected bool but found int" },
        { "int main() { true || 0; }", 1, 22, "Expected bool but found int" },
        { "int main() { false && printInt(1); }", 1, 23, "void" },
        { "int main() { true || missing; }", 1, 22, "Unknown variable" },
        { "int main() { printInt(inputInt());\n    false && !1; }", 2, 15, "Expected bool but found int" },
    };

    public static TheoryData<string, int, int, string> NumericTypeErrorData() => new()
    {
        { "int main() { float x = 1; }", 1, 24, "Expected float but found int" },
        { "int main() { int x = 1.0; }", 1, 22, "Expected int but found float" },
        { "int main() { float x = 0.0; x = 1; }", 1, 33, "Expected float but found int" },
        { "int main() { int x = 0; x = 1.0; }", 1, 29, "Expected int but found float" },
        { "int main() { float x = true; }", 1, 24, "Expected float but found bool" },
        { "int main() { bool b = 1.0; }", 1, 23, "Expected bool but found float" },
        { "int main() { printInt(inputInt());\n    1 + 2.0; }", 2, 9, "Expected int but found float" },
        { "int main() { 2.0 - 1; }", 1, 20, "Expected float but found int" },
        { "int main() { 2 * 1.5; }", 1, 18, "Expected int but found float" },
        { "int main() { 3.0 / 2; }", 1, 20, "Expected float but found int" },
        { "int main() { 3.0 % 2.0; }", 1, 14, "Expected int but found float" },
        { "int main() { 3 % 2.0; }", 1, 18, "Expected int but found float" },
        { "int main() { 1 == 1.0; }", 1, 19, "Expected int but found float" },
        { "int main() { 1.0 < 2; }", 1, 20, "Expected float but found int" },
        { "int main() { if (1.0) {} }", 1, 18, "Expected bool but found float" },
        { "int main() { !1.0; }", 1, 15, "Expected bool but found float" },
        { "int main() { false && 1.0; }", 1, 23, "Expected bool but found float" },
        { "int main() { true || 0.0; }", 1, 22, "Expected bool but found float" },
        { "int main() { while (1.0) {} }", 1, 21, "Expected bool but found float" },
        { "int main() { for (int i = 0; 1.0; i = i + 1) {} }", 1, 30, "Expected bool but found float" },
        { "int main() { for (int i = 0; i < 1; i = 1.0) {} }", 1, 41, "Expected int but found float" },
    };

    public static TheoryData<string, int, int, string> NumericFunctionErrorData() => new()
    {
        { "int main() { toFloat(1.0); }", 1, 22, "Expected int but found float" },
        { "int main() { toInt(1); }", 1, 20, "Expected float but found int" },
        { "int main() { toFloat(true); }", 1, 22, "Expected int but found bool" },
        { "int main() { toInt(false); }", 1, 20, "Expected float but found bool" },
        { "int main() { printFloat(1); }", 1, 25, "Expected float but found int" },
        { "int main() { printInt(1.0); }", 1, 23, "Expected int but found float" },
        { "int main() { abs(1.0); }", 1, 18, "Expected int but found float" },
        { "int main() { min(1, 2.0); }", 1, 21, "Expected int but found float" },
        { "int main() { max(1.0, 2); }", 1, 18, "Expected int but found float" },
        { "int main() { toInt(printFloat(1.0)); }", 1, 20, "void" },
        { "int main() { toInt(); }", 1, 14, "argument count" },
        { "int main() { toFloat(1, 2); }", 1, 14, "argument count" },
        { "int main() { inputFloat(1); }", 1, 14, "argument count" },
        { "int main() { printFloat(); }", 1, 14, "argument count" },
        { "void f(float x) {} int main() { f(1); }", 1, 35, "Expected float but found int" },
        { "void f(int x) {} int main() { f(1.0); }", 1, 33, "Expected int but found float" },
        { "float f() { return 1; } int main() {}", 1, 20, "Expected float but found int" },
        { "int f() { return 1.0; } int main() {}", 1, 18, "Expected int but found float" },
        { "float f() { return; } int main() {}", 1, 13, "return value" },
        { "float f(bool b) { if (b) { return 1.0; } } int main() {}", 1, 7, "does not return" },
        { "float main() { return 0.0; }", 1, 7, "int main()" },
    };

    public static TheoryData<string, int, int, string> FunctionCallErrorData() => new()
    {
        { "int main() { printInt(); }", 1, 14, "argument" },
        { "int main() { printInt(1, 2); }", 1, 14, "argument" },
        { "int main() { abs(); }", 1, 14, "argument" },
        { "int main() { foo(1); }", 1, 14, "Unknown function" },
        { "int main() { int x = 1; x(); }", 1, 25, "not a function" },
        { "int main() { int x = 1; { x(); } }", 1, 27, "not a function" },
        { "void f(int x) { x(); } int main() { f(1); }", 1, 17, "not a function" },
        { "int main() { { int x = 1; } x(); }", 1, 29, "Unknown function" },
        { "int main() { main(); }", 1, 14, "main" },
        { "int main() { abs(1, 2); }", 1, 14, "argument" },
        { "int main() { inputInt(1); }", 1, 14, "argument" },
        { "int main() { PrintInt(1); }", 1, 14, "Unknown function" },
        { "int f(int x) { return x; } int main() { f(); }", 1, 41, "argument" },
        { "int f() { return 1; } int main() { f(2); }", 1, 36, "argument" },
        { "int main() { min(); }", 1, 14, "argument" },
        { "int main() { max(); }", 1, 14, "argument" },
        { "int main() { printInt(1 == 1); }", 1, 25, "bool" },
    };

    public static TheoryData<string, int, int, string> NameResolutionErrorData() => new()
    {
        { "int main() { x = 1; }", 1, 14, "Unknown variable" },
        { "int main() { printInt(x); }", 1, 23, "Unknown variable" },
        { "int main() { int x = x + 1; }", 1, 22, "Unknown variable" },
        { "int main() { int x = 1; int x = 2; }", 1, 29, "already declared" },
        { "int main() { int x = 1; { int x = 2; } }", 1, 31, "already declared" },
        { "int main() { int i = 0; for (int i = 0; i < 1; i = i + 1) {} }", 1, 34, "already declared" },
        { "int main() { for (int i = 0; i < 1; i = i + 1) { int i = 2; } }", 1, 54, "already declared" },
        { "int main() { { int x = 1; } printInt(x); }", 1, 38, "Unknown variable" },
        { "int f() { return x; } int main() { int x = 1; printInt(f()); }", 1, 18, "Unknown variable" },
        { "int f(int x) { int x = 2; return x; } int main() { f(1); }", 1, 20, "already declared" },
        { "int f(int x, int x) { return x; } int main() { f(1, 2); }", 1, 18, "already declared" },
        { "int f() { return 1; } int main() { int f = 2; }", 1, 40, "already declared" },
        { "int main() { int f = 2; } int f() { return 1; }", 1, 18, "already declared" },
        { "int main() { int printInt = 1; }", 1, 18, "already declared" },
        { "int f(int max) { return max; } int main() { f(1); }", 1, 11, "already declared" },
        { "int main() { abs + 1; }", 1, 14, "not a variable" },
        { "int main() { x; }", 1, 14, "Unknown variable" },
        { "int f() { return 1; } int main() { f = 2; }", 1, 36, "not a variable" },
        { "int main() { printInt(x); int x = 1; }", 1, 23, "Unknown variable" },
        { "int main() { { int x = 1; } x = 2; }", 1, 29, "Unknown variable" },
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
        { "int main() { return 0; x = 1; }", 1, 24, "Unknown variable" },
        { "int main() { return 0; return; }", 1, 24, "return value" },
        { "int main() { printInt(inputInt());\n    missing();\n}", 2, 5, "Unknown function" },
        { "int main() { printInt(1 / 0); printInt(x); }", 1, 40, "Unknown variable" },
        { "int main() { printInt(inputInt()); }\nint f() { return x; }", 2, 18, "Unknown variable" },
        { "int main() {}\nint f() {}", 2, 5, "return" },
        { "int main() {}\nvoid f(int x, int x) {}", 2, 19, "already declared" },
        { "int main() {}\nvoid f() { main(); }", 2, 12, "main" },
    };
}