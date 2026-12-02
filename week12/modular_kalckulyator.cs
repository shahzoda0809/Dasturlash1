namespace modular_kalkulyator
{
    internal class Program
    {
        class Kalculator
        {
            public static double EngKattaSon(params double[] sonlar)
            {
                if (sonlar == null || sonlar.Length == 0)
                {
                    throw new ArgumentException("Kamida bitta son kiritilishi shart!");
                }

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

        class Progra
        {
            static void Main()
            {
                Console.WriteLine("Eng katta son: " + Kalculator.EngKattaSon(12, 45, 7, 89, 23));
                Console.WriteLine("Eng katta son: " + Kalculator.EngKattaSon(-5, -1, -10));
            }
        }
    }
    
}
