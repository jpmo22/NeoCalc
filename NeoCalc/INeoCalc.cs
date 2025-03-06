using NeoCalc.Structures;
using OutSystems.ExternalLibraries.SDK;

namespace NeoCalc
{
    [OSInterface(Description = "NeoCalc is a mathematical expression evaluator built using the NCalc component on the .NET platform. It can parse and evaluate any expression.", IconResourceName = "NeoCalc.resources.NeoCalcIcon512.png")]
    public interface INeoCalc
    {
        [OSAction(Description = "Evaluates the given logical expression.", IconResourceName = "NeoCalc.resources.NCalc32.png")]
        public void Evaluate(
            [OSParameter(DataType = OSDataType.Text, Description = "Expresion to be evaluated.", OriginalName = "Expression")]
            string Expression,
            [OSParameter(DataType = OSDataType.Text, Description = "The expression's result converted in Text.", OriginalName = "Result")]
            out string Result,
            [OSParameter(DataType = OSDataType.Boolean, Description = "Returns false if any error occurs", OriginalName = "Success")]
            out bool Success,
            [OSParameter(DataType = OSDataType.Text, Description = "The error message", OriginalName = "ErrorMessage")]
            out string ErrorMessage,
            [OSParameter(DataType = OSDataType.InferredFromDotNetType, Description = "Parameter list with their value.")]
            List<Structures.Parameter>? Parameters = default);

        [OSAction(Description = "Checks if the given logical expression is valid.", IconResourceName = "NeoCalc.resources.NCalc32.png")]
        public void IsValid(
            [OSParameter(DataType = OSDataType.Text, Description = "Expresion to be validated.", OriginalName = "Expression")]
            string Expression,
            [OSParameter(DataType = OSDataType.Boolean, Description = "Returns false if expression is invalid", OriginalName = "IsValid")]
            out bool IsValid,
            [OSParameter(DataType = OSDataType.Text, Description = "The error message", OriginalName = "ErrorMessage")]
            out string ErrorMessage,
            [OSParameter(DataType = OSDataType.InferredFromDotNetType, Description = "Parameter list with their value.", OriginalName = "Paramters")]
            List<Structures.Parameter>? Parameters = default);
    }
}