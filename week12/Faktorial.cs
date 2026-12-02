namespace faktorial
{
    internal class Program
    {
    static long FaktorialRekursiv(int n)
        {
            if (n <= 1)
                return 1;
            return n * FaktorialRekursiv(n - 1);
        }

        static long FaktorialIterativ(int n)
        {
            long natija = 1;
            for (int i = 2; i <= n; i++)
            {
                natija *= i;
            }
            return natija;
        }

        static void Main()
        {
            Console.Write("Son kiriting (n >= 0): ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            {
                long rekNatija = FaktorialRekursiv(n);
                long itNatija = FaktorialIterativ(n);

                Console.WriteLine($"Rekursiv natija: {rekNatija}");
                Console.WriteLine($"Iterativ natija: {itNatija}");

                if (rekNatija == itNatija)
                {
                    Console.WriteLine("Natijalar bir xil (mos keldi).");
                }
                else
                {
                    Console.WriteLine("Natijalar farq qildi.");
                }
            }
            else
            {
                Console.WriteLine("Noto'g'ri son kiritildi.");
            }
        }
    }
}
