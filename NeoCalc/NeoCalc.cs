using NeoCalc.Structures;
using OutSystems.ExternalLibraries.SDK;
using NCalc;
using Parlot.Fluent;

namespace NeoCalc
{
    public class NeoCalc : INeoCalc
    {
        
        public NeoCalc() { }

        private static Expression BuildExpression(string Expression,
                               List<Structures.Parameter>? Parameters = default)
        {
            var exp = new Expression(Expression);
            Parameters?.ForEach(p => {
                                        switch (p.Type)
                                        {
                                            case "TEXT":
                                                exp.Parameters[p.Name] = p.TextValue;
                                                break;
                                            case "INTEGER":
                                                exp.Parameters[p.Name] = p.LongIntegerValue;
                                                break;
                                            case "DECIMAL":
                                                exp.Parameters[p.Name] = p.DoubleValue;
                                                break;
                                            case "BOOLEAN":
                                                exp.Parameters[p.Name] = p.BooleanValue;
                                                break;
                                            case "DATETIME":
                                                exp.Parameters[p.Name] = p.DateTimeValue;
                                                break;
                                            default:
                                                break;
                                        }
                                    });
            return exp;
        }

        void INeoCalc.IsValid(string Expression, 
                                out bool IsValid, 
                                out string ErrorMessage,
                                List<Structures.Parameter>? Parameters)
        {
            var exp = BuildExpression(Expression, Parameters);

            if (exp.HasErrors())
            {
                IsValid = false;
                ErrorMessage = exp.Error.Message ?? "Unknown error";
            }
            else
            {
                IsValid = true;
                ErrorMessage = string.Empty;
            }
        }

        void INeoCalc.Evaluate(string Expression, 
                                out string Result, 
                                out bool Success, 
                                out string ErrorMessage,
                                List<Structures.Parameter>? Parameters)
        {
            Result = "";
            ErrorMessage = "";
            Success = false;
            try
            {
                var exp = BuildExpression(Expression, Parameters);
                
                if (exp.HasErrors())
                {
                    ErrorMessage = exp.Error.Message ?? "Unknown error";
                }
                else
                {
                    object? evaluateResult = exp.Evaluate();

                    if (evaluateResult != null)
                    {
                        Result = Convert.ToString(evaluateResult) ?? string.Empty; ;
                    }
                    Success = true;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }
    }
}
