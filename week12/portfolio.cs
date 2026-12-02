namespace Portfolio
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n=== MENING PORTFOLIO DASTURIM ===");
                Console.WriteLine("1. Parolni maxsus belgiga tekshirish (!@#$%)");
                Console.WriteLine("2. Faktorial (Rekursiv vs Iterativ)");
                Console.WriteLine("3. Eng katta sonni topish (params)");
                Console.WriteLine("0. Chiqish");
                Console.Write("Tanlovingiz: ");

                string? tanlov = Console.ReadLine();

                switch (tanlov)
                {
                    case "1":
                        Console.Write("Parol kiriting: ");
                        string parol = Console.ReadLine() ?? "";
                        if (MaxsusBelgiBorMi(parol))
                        {
                            Console.WriteLine("Natija: Parolda maxsus belgi (!@#$%) mavjud.");
                        }
                        else
                        {
                            Console.WriteLine("Natija: Parolda !@#$% belgilaridan kamida bittasi bo'lishi kerak!");
                        }
                        break;

                    case "2":
                        Console.Write("Son kiriting (n >= 0): ");
                        if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
                        {
                            long rek = FaktorialRekursiv(n);
                            long iter = FaktorialIterativ(n);
                            Console.WriteLine($"Rekursiv natija: {rek}");
                            Console.WriteLine($"Iterativ natija: {iter}");
                            Console.WriteLine($"Natijalar bir xilmi: {(rek == iter ? "Ha" : "Yo'q")}");
                        }
                        else
                        {
                            Console.WriteLine("Noto'g'ri son kiritildi.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("Namuna sonlar: 15, 72, 4, 91");
                        double engKatta = Kalkulyator.EngKattaSon(15, 72, 4, 91);
                        Console.WriteLine($"Eng katta son: {engKatta}");
                        break;

                    case "0":
                        Console.WriteLine("Dastur yakunlandi.");
                        return;

                    default:
                        Console.WriteLine("Noto'g'ri tanlov, qayta urinib ko'ring.");
                        break;
                }
            }
        }

        static bool MaxsusBelgiBorMi(string parol)
        {
            string maxsusBelgilar = "!@#$%";
            foreach (char c in parol)
            {
                if (maxsusBelgilar.Contains(c))
                    return true;
            }
            return false;
        }

        static long FaktorialRekursiv(int n)
        {
            if (n <= 1) return 1;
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
    }

    class Kalkulyator
    {
        public static double EngKattaSon(params double[] sonlar)
        {
            if (sonlar == null || sonlar.Length == 0)
                throw new ArgumentException("Kamida bitta son kiritilishi shart!");

            double max = sonlar[0];
            for (int i = 1; i < sonlar.Length; i++)
            {
                if (sonlar[i] > max)
                {
                    max = sonlar[i];
                }
            }
            return max;
        }
    }
}
