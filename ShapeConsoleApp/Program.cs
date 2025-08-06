using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FeatureManagement;
using ShapeLibrary;

namespace ShapeConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Step 1: Set up Feature Flags in memory
            var featureManagement = new Dictionary<string, string>
            {
                { "FeatureManagement:Square", "true" },
                { "FeatureManagement:Rectangle", "false" }, // Disabled on purpose
                { "FeatureManagement:Triangle", "true" }
            };

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(featureManagement)
                .Build();

            // Step 2: Setup DI and Feature Management
            var services = new ServiceCollection();
            services.AddFeatureManagement(configuration);
            var serviceProvider = services.BuildServiceProvider();

            var featureManager = serviceProvider.GetRequiredService<IFeatureManager>();

            // Step 3: User Input
            Console.WriteLine("Choose a shape: Square, Rectangle, Triangle");
            string choice = Console.ReadLine()?.Trim().ToLower();

            switch (choice)
            {
                case "square":
                    if (await featureManager.IsEnabledAsync("Square"))
                    {
                        Console.Write("Enter the side length of the square: ");
                        if (double.TryParse(Console.ReadLine(), out double side))
                        {
                            var square = new Square(side);
                            Console.WriteLine($"Area: {square.CalculateArea()}");
                            Console.WriteLine($"Perimeter: {square.CalculatePerimeter()}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for side.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Square feature is disabled.");
                    }
                    break;

                case "rectangle":
                    if (await featureManager.IsEnabledAsync("Rectangle"))
                    {
                        Console.Write("Enter width: ");
                        if (!double.TryParse(Console.ReadLine(), out double width))
                        {
                            Console.WriteLine("Invalid width input.");
                            break;
                        }

                        Console.Write("Enter height: ");
                        if (!double.TryParse(Console.ReadLine(), out double height))
                        {
                            Console.WriteLine("Invalid height input.");
                            break;
                        }

                        var rectangle = new Rectangle(width, height);
                        Console.WriteLine($"Area: {rectangle.CalculateArea()}");
                        Console.WriteLine($"Perimeter: {rectangle.CalculatePerimeter()}");
                    }
                    else
                    {
                        Console.WriteLine("Rectangle feature is disabled.");
                    }
                    break;

                case "triangle":
                    if (await featureManager.IsEnabledAsync("Triangle"))
                    {
                        Console.Write("Enter side A: ");
                        if (!double.TryParse(Console.ReadLine(), out double a)) { Console.WriteLine("Invalid input."); break; }

                        Console.Write("Enter side B: ");
                        if (!double.TryParse(Console.ReadLine(), out double b)) { Console.WriteLine("Invalid input."); break; }

                        Console.Write("Enter side C: ");
                        if (!double.TryParse(Console.ReadLine(), out double c)) { Console.WriteLine("Invalid input."); break; }

                        var triangle = new Triangle(a, b, c);
                        Console.WriteLine($"Area: {triangle.CalculateArea():F2}");
                        Console.WriteLine($"Perimeter: {triangle.CalculatePerimeter()}");
                    }
                    else
                    {
                        Console.WriteLine("Triangle feature is disabled.");
                    }
                    break;

                default:
                    Console.WriteLine("Shape not recognized.");
                    break;
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
