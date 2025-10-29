namespace GenericClass3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> number = new() { 1, 2, 3, 4, 5, 6 };
            List<string> word = new() { "tjena", "tjabba", "hallå" };
            List<double> doubles = new() { 0.22, 1.33, 2.44, 3.55 };

            PrintItems(number);
            PrintItems(word);
            PrintItems(doubles);

            bool numbersCheck = AreEqual(number);
            bool wordsCheck = AreEqual(word);
            bool doublesCheck = AreEqual(doubles);


            Console.WriteLine(numbersCheck);
            Console.WriteLine(wordsCheck);
            Console.WriteLine(doublesCheck);
        }
        static void PrintItems<T>(List<T> Items)
        {
            foreach (T item in Items)
            {
                Console.WriteLine(item);
            }
        }
        public static bool AreEqual<T>(List<T> items)
        {
            if (items.Count == 0) return true;

            T first = items[0];

            foreach(var item in items)
            {
                if (!first.Equals(item))
                    return false;
            }
            return true;
        }
    }   
}
