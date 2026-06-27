using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace WebApplication19.services
{
    public class calculatorservices
    {
        public string Calculate(string expression, string mode, string angleUnit)
        {
            try
            {
                // Clean up the expression
                expression = expression.Replace("×", "*").Replace("÷", "/").Replace(" ", "");

                if (string.IsNullOrWhiteSpace(expression))
                    return "Please enter an expression";

                if (mode == "Basic")
                {
                    return EvaluateBasic(expression);
                }
                else
                {
                    return EvaluateScientific(expression, angleUnit);
                }
            }
            catch (DivideByZeroException)
            {
                return "Cannot divide by zero";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        private string EvaluateBasic(string expression)
        {
            try
            {
                var dt = new DataTable();
                var result = dt.Compute(expression, "");

                if (result is double doubleResult)
                {
                    return doubleResult.ToString("0.##########");
                }
                return result.ToString();
            }
            catch
            {
                return "Invalid expression";
            }
        }

        private string EvaluateScientific(string expression, string angleUnit)
        {
            var lowerExpr = expression.ToLower();

            // Factorial
            if (lowerExpr.Contains("factorial("))
            {
                var value = ExtractValue(lowerExpr, "factorial");
                if (value < 0 || value % 1 != 0)
                    return "Factorial requires a positive integer";
                if (value > 20)
                    return "Number too large for factorial";
                return Factorial((int)value).ToString();
            }

            // Trigonometric functions
            if (lowerExpr.Contains("sin("))
            {
                var value = ExtractValue(lowerExpr, "sin");
                var radians = angleUnit == "Degrees" ? ToRadians(value) : value;
                return Math.Sin(radians).ToString("F6");
            }

            if (lowerExpr.Contains("cos("))
            {
                var value = ExtractValue(lowerExpr, "cos");
                var radians = angleUnit == "Degrees" ? ToRadians(value) : value;
                return Math.Cos(radians).ToString("F6");
            }

            if (lowerExpr.Contains("tan("))
            {
                var value = ExtractValue(lowerExpr, "tan");
                var radians = angleUnit == "Degrees" ? ToRadians(value) : value;
                var result = Math.Tan(radians);
                return double.IsInfinity(result) || double.IsNaN(result) ? "Undefined" : result.ToString("F6");
            }

            // Logarithmic functions
            if (lowerExpr.Contains("log("))
            {
                var value = ExtractValue(lowerExpr, "log");
                return value > 0 ? Math.Log10(value).ToString("F6") : "Invalid input (positive number required)";
            }

            if (lowerExpr.Contains("ln("))
            {
                var value = ExtractValue(lowerExpr, "ln");
                return value > 0 ? Math.Log(value).ToString("F6") : "Invalid input (positive number required)";
            }

            // Square root
            if (lowerExpr.Contains("sqrt("))
            {
                var value = ExtractValue(lowerExpr, "sqrt");
                return value >= 0 ? Math.Sqrt(value).ToString("F6") : "Invalid input (non-negative number required)";
            }

            // Power
            if (lowerExpr.Contains("pow("))
            {
                var match = Regex.Match(lowerExpr, @"pow\(([^,]+),([^)]+)\)");
                if (match.Success)
                {
                    var baseVal = double.Parse(match.Groups[1].Value);
                    var expVal = double.Parse(match.Groups[2].Value);
                    return Math.Pow(baseVal, expVal).ToString("F6");
                }
            }

            // Fallback to basic
            return EvaluateBasic(expression);
        }

        private double ExtractValue(string expression, string functionName)
        {
            var start = expression.IndexOf(functionName + "(") + functionName.Length + 1;
            var end = expression.IndexOf(")", start);
            if (start >= expression.Length || end < 0)
                throw new ArgumentException("Invalid function syntax");

            var valueStr = expression.Substring(start, end - start).Trim();
            return double.Parse(valueStr);
        }

        private long Factorial(int n)
        {
            if (n < 0) throw new ArgumentException("Factorial not defined for negative numbers");
            if (n == 0 || n == 1) return 1;

            long result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        public bool ValidateExpression(string expression, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(expression))
            {
                errorMessage = "Please enter an expression";
                return false;
            }

            if (Regex.IsMatch(expression, @"/\s*0\b"))
            {
                errorMessage = "Cannot divide by zero";
                return false;
            }

            if (Regex.IsMatch(expression, @"[+\-*/]{2,}"))
            {
                errorMessage = "Invalid expression format";
                return false;
            }

            return true;
        }

        public double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }

        public double ToDegrees(double radians)
        {
            return radians * 180 / Math.PI;
        }
    }
    }