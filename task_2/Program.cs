using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите предложение, в котором слова через пробел");
            string str = Console.ReadLine().ToLower().Replace(" ", "");
            string str_2 = "";
            foreach (char c in str)
            {
                str_2 = c + str_2;
            }
            if (str == str_2)
                Console.WriteLine("Строка является палиндромом");
            else
                Console.WriteLine("Строка НЕ является палиндромом");
            Console.ReadLine();
        }
    }
}
