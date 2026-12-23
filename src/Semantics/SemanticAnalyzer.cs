using Ast;

namespace Semantics;

public static class SemanticAnalyzer
{
    public static void Analyze(ProgramNode program)
    {
        DeclarationPass declarations = new();

        program.Accept(declarations);
        program.Accept(new NameResolutionPass(declarations.Functions));
        program.Accept(new TypeCheckingPass());
        program.Accept(new ControlFlowPass());

        program.EntryPoint = declarations.EntryPoint;
    }
}