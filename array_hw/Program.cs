namespace array_hw
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task 1");
            Console.Write("Enter amount of numbers in array :: ");
            int num = int.Parse(Console.ReadLine());
            int[] array = new int[num];
            for (int i = 0; i < num; i++)
            {
                Console.Write($"Enter number #{i + 1} :: ");
                array[i] = int.Parse(Console.ReadLine());
            }
            int even = 0;
            int odd = 0;
            int unique = 0;
            for (int i = 0; i < num; i++)
            {
                if (array[i] % 2 == 0)
                    even++;
                else
                    odd++;

                bool isUnique = true;
                for (int j = 0; j < num; j++)
                {
                    if (i != j && array[i] == array[j])
                    {
                        isUnique = false;
                        break;
                    }
                }
                if (isUnique)
                    unique++;
            }

            Console.WriteLine("Your array :: ");
            for (int i = 0; i < num; i++)
            { 
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine($"Amount of even numbers :: {even}");
            Console.WriteLine($"Amount of odd numbers :: {odd}");
            Console.WriteLine($"Amount of unique numbers :: {unique}");

            Console.WriteLine();
            Console.WriteLine("Task 2");

            Console.Write("Enter amount of numbers in array :: ");
            int lenght = int.Parse(Console.ReadLine());
            int[] array2 = new int[lenght];

            for (int i = 0; i < lenght; i++)
            {
                Console.Write($"Enter number #{i + 1} :: ");
                array2[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("Enter number :: ");
            int userNum = int.Parse(Console.ReadLine());

            int counter = 0;

            foreach (int item in array2)
            {
                if (item < userNum)
                {
                    counter++;
                }
            }

            Console.WriteLine($"Amount of numbers smaller then {userNum} :: {counter}");

        }
    }
}
