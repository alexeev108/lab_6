using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите предложение, в котором слова через пробел");
            string str = Console.ReadLine();
            string[] strArray = str.Split();
            string max = strArray[0];
            foreach (string s in strArray)
            {
                if (s.Length > max.Length)
                    max = s;
            }
            Console.WriteLine("Слово максимальной длины: {0}", max);
            Console.ReadKey();
        }
    }
}
