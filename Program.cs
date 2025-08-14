using Microsoft.AspNetCore.Mvc;

namespace CalculatorWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();
            
            app.MapGet("/api/v1/calculator", (int a, int b, string operation) =>
            {
                int result = 0;
                switch (operation)
                {
                    case "+":
                        result = a + b;
                        break;
                    case "-":
                        result = a - b;
                        break;
                    case "*":
                        result = a * b;
                        break;
                    case "/":
                        if (b == 0)
                            return Results.BadRequest();
                        result = a / b;
                        break;
                    default:
                        return Results.BadRequest();
                }

                return Results.Ok(result);
            });
            app.Run();
        }
    }
}
