
namespace ConsoleApp1.class2
{
    public class task6
    {
        public void GenericCollectionExample()
        {
            List<string> fruits = new List<string> { "Mango", "Durian", "Grapes" };

            // Adding and removing elements
            fruits.Add("Banana");

            fruits.Remove("Grapes");

            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            // Dictionary example
            Dictionary<int, string> fruitsDict = new Dictionary<int, string>
            {
                { 1, "Mango" },
                { 2, "Durian" },
                { 3, "Banana" }
            };

            fruitsDict.Add(4, "Apple");

            foreach (var pair in fruitsDict)
            {
                Console.WriteLine($"Key: {pair.Key}, Value: {pair.Value}");
            }

        }

    }
}
