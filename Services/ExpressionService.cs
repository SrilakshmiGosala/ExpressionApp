using NCalc;


namespace ExpressionApp.Services
{
    public class ExpressionService
    {
        public async Task<double> Calculate(string expression, double a, double b, double c)
        {
            try
            {
                // Create expression
                var exp = new AsyncExpression(expression);

                // Assign values
                exp.Parameters["a"] = a;
                exp.Parameters["b"] = b;
                exp.Parameters["c"] = c;

                // Evaluate expression
                var result = await exp.EvaluateAsync();

                return Convert.ToDouble(result);
            }
            catch (Exception ex)
            {
                // Handle error properly
                throw new Exception("Error while calculating expression: " + ex.Message);
            }
        }
    }
}