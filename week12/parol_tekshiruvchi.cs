namespace parol_tekshiruvchi
{
    internal class Program
    {
        static bool MaxsusBelgiBorMi(string parol)
        {
            if (string.IsNullOrEmpty(parol))
                return false;

            string maxsusBelgilar = "!@#$%";
            foreach (char belgi in parol)
            {
                if (maxsusBelgilar.Contains(belgi))
                {
                    return true;
                }
            }
            return false;
        }

        static void Main()
        {
            Console.Write("Parolni kiriting: ");
            string parol = Console.ReadLine();

            if (MaxsusBelgiBorMi(parol))
            {
                Console.WriteLine("Parolda maxsus belgi (!@#$%) mavjud.");
            }
            else
            {
                Console.WriteLine("Diqqat: parolda !@#$% belgilaridan kamida bittasi bo'lishi kerak!");
            }
        }
    }
}
