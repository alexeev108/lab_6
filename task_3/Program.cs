using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace task_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите предложение, в котором слова записаны в фигурных скобках");
            string str = Console.ReadLine();        
            string new_str = Regex.Replace(str, @"({+)(\w+||[аёА-яЁЯ]+)(}+)", "{}");
            Console.WriteLine("Предложение с удаленными словами: {0}", new_str);
            Console.ReadKey();            
        }
    }
}
