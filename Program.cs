/// <summary>
/// Write a program and ask the user to enter a series of numbers separated by comma. Find the maximum of the 
/// numbers and display it on the result. For example, if the user enters “5, 3, 8, 1, 4", the program should 
/// display 8 on the console.
/// </summary>


namespace C_sharp_course_Controlflow_ex5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter series of numbers eparated by comma: ");
            var input = Console.ReadLine();
            var numbers = input.Split(',');

            var max = Convert.ToInt32(numbers[0]);

            foreach(var str in numbers)
            {
                var number = Convert.ToInt32(str);
                if (number > max)
                {
                    max=number;
                }
            }
            Console.WriteLine("Max value is " + max);
        }
    }
}
