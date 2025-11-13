using System;

namespace ProgramMatematyczny
{
    class Program
    {
        static void Main(string[] args)
        {
            int wybor;
            do
            {
                Console.Clear();
                Console.WriteLine("program matematyczny");
                Console.WriteLine("1 potęga");
                Console.WriteLine("2 pole trójkąta");
                Console.WriteLine("3 silnia");
                Console.WriteLine("0. Zakończ");
                Console.Write("Wybierz opcję: ");
                wybor = int.Parse(Console.ReadLine());

                switch (wybor)
                {

                    case 1:
                        ObliczPotege();
                        break;
                    case 2:
                        ObliczPoleTrojkata();
                        break;
                    case 3:
                        ObliczSilnie();
                        break;
                    case 0:
                        Console.WriteLine("Koniec programu!");
                        break;
                    default:
                        Console.WriteLine("Nieprawidłowy wybór!");
                        break;
                }

                if (wybor != 0)
                {
                    Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
                    Console.ReadKey();
                }

            } while (wybor != 0);
        }
        static void ObliczPotege()
        {
            Console.Write("Podaj podstawę: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Podaj wykładnik: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine($"{a}^{b} = {Potega(a, b)}");
        }

        static double Potega(double podstawa, double wykladnik)
        {
            return Math.Pow(podstawa, wykladnik);
        }
        static void ObliczPoleTrojkata()
        {
            Console.Write("Podaj długość podstawy a: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Podaj wysokość h: ");
            double h = double.Parse(Console.ReadLine());
            Console.WriteLine($"Pole trójkąta wynosi: {PoleTrojkata(a, h)}");
        }

        static double PoleTrojkata(double a, double h)
        {
            return 0.5 * a * h;
        }
        static void ObliczSilnie()
        {
            Console.Write("Podaj liczbę całkowitą: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"Silnia z {n} = {Silnia(n)}");
        }

        static double Silnia(int n)
        {
            if (n < 0) return double.NaN;
            if (n == 0) return 1;

            double wynik = 1;
            for (int i = 1; i <= n; i++)
                wynik *= i;

            return wynik;
        }
    }
}
