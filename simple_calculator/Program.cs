namespace simple_calculator
{
    internal class Program
    {

        static void add(int num1, int num2)
        {
            Console.WriteLine($"{num1}+{num2}= {num1 + num2}");
        }
        static void sub(int num1, int num2)
        {
            Console.WriteLine($"{num1}-{num2}= {num1 - num2}");
        }
        static void multi(int num1, int num2)
        {
            Console.WriteLine($"{num1}*{num2}= {num1 * num2}");
        }
        static void div(int num1, int num2)
        {
            if (num2 != 0)
                Console.WriteLine($"{num1}/{num2}= {num1 / num2}");
            else
                Console.WriteLine($"{num1}/{num2} invalid! ");
        }
        static void Main(string[] args)
        {
            string[] listItem = { "a.add", "b.sub", "c.multi", "d.div", "e.exit" };
            do
            {
                foreach (string item in listItem)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine("Enter Your Character:");
                string ch = Console.ReadLine().ToLower();
                if (ch == "e")
                {
                    Console.WriteLine("Thank you!");
                    break;
                }
                if (ch != "a" && ch != "b" && ch != "c" && ch != "d")
                {
                    Console.WriteLine("invalid input ,try again!!");
                    continue;
                }
                Console.Write("Enter number1:");
                int.TryParse(Console.ReadLine(), out int num1);
                Console.Write("Enter number2:");
                int.TryParse(Console.ReadLine(), out int num2);
                if (ch == "a")
                    add(num1, num2);
                else if (ch == "b")
                    sub(num1, num2);
                else if (ch == "c")
                    multi(num1, num2);
                else if (ch == "d")
                    div(num1, num2);

            } while (true);
        }

    }
}
