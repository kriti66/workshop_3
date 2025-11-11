namespace workshop_3
{
   
    internal class Program
    {
        static void Main(string[] args)

        {
            Operators _operators = new Operators();
            
            Console.WriteLine("add:" + _operators.Add(4, 4));
            Console.WriteLine("Subtract:" + _operators.Subtract(4, 5));
            Console.WriteLine("Multiply:" + _operators.Multiply(4, 5));
            Console.WriteLine("Divide:" + _operators.Divide(4, 5));
            _operators.OddEven(7);
            _operators.Input(50);
            _operators.Day(4);
            _operators.Sum(5);
            _operators.PrintNumbers();
            int[] numbers = { 10, 20, 30, 40 };
            _operators.ArraySum(numbers);
            _operators.ConvertToInt("123");
            _operators.ConvertToInt("abc");
            _operators.ValidatePassword("hi");
            _operators.ValidatePassword("hello123");

            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();
            nullOps.CheckWithNullCoalescing();



        }


    }
}


