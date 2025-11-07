namespace ConsoleApp1.class2
{
    public class task3
    {
        public void DataTypes()
        {
            // Declaring variables of different data types
            byte byteVar = 123; // 1 byte
            short shortVar = 10109; // 2 bytes
            int intVar = 910193743; // 4 bytes
            long longVar = 2732839900392838843; // 8 bytes
            float floatVar = 3.673892611E+29F; // 4 bytes
            double doubleVar = 1.5489999236217237E+124; // 8 bytes
            decimal decimalVar = 8323904349738743988374777377M; // 16 bytes
            char charVar = 'A'; // 2 bytes
            bool boolVar = true; // 1 byte
            string stringVar = "Hello, World!"; // reference type

            string intToString = intVar.ToString(); // Converting int to string
            double stringToDouble = Convert.ToDouble("12345.67"); // Converting string to double

            // Displaying the values
            Console.WriteLine("Data Types and Their Values:");
            Console.WriteLine($"Byte: {byteVar}");
            Console.WriteLine($"Short: {shortVar}");
            Console.WriteLine($"Int: {intVar}");
            Console.WriteLine($"Long: {longVar}");
            Console.WriteLine($"Float: {floatVar}");
            Console.WriteLine($"Double: {doubleVar}");
            Console.WriteLine($"Decimal: {decimalVar}");
            Console.WriteLine($"Char: {charVar}");
            Console.WriteLine($"Bool: {boolVar}");
            Console.WriteLine($"String: {stringVar}");
            Console.WriteLine($"Int to String: \"{intToString}\" (Type: {intToString.GetType()})");
            Console.WriteLine($"String to Double: {stringToDouble} (Type: {stringToDouble.GetType()})   ");
        } 
    }
}