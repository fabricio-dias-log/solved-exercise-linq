using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SolvedExerciseLinq.Entities;

namespace SolvedExerciseLinq;

class Program {
    static void Main(string[] args) {
        // C:\temp\ws-rider\course-csharp\SolvedExerciseLinq\products.csv
        Console.Write("Enter full file path: ");
        string path = Console.ReadLine();
        
        List<Product> products = new List<Product>();
        
        try {
            using (StreamReader sr = File.OpenText(path)) {
                while (!sr.EndOfStream) {
                    string[] fields = sr.ReadLine().Split(',');
                    string name = fields[0];
                    double price = double.Parse(fields[1], CultureInfo.InvariantCulture);
                    products.Add(new Product(name, price));
                }
            }

            var avg = products.Select(p => p.Price).DefaultIfEmpty(0.0).Average();
            Console.WriteLine($"Average Price: {avg.ToString("F2", CultureInfo.InvariantCulture)}");
            
            var names = products.Where(p => p.Price < avg).OrderByDescending(p => p.Name).Select(p => p.Name);
            foreach (var name in names) {
                Console.WriteLine(name);
            }
        }
        catch (IOException e) {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(e.Message);
        }
    }
}