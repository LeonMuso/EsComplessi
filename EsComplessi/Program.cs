using Library;
namespace EsComplessi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Complex c1 = Complex.Parse("4 < 45");
            Complex c2 = Complex.Parse("3 + 1i");
            Console.WriteLine($"c1 = {c1.ToString("c", null)}");
            Console.WriteLine($"c2 = {c2.ToString("p", null)}");
        }
    }
}
