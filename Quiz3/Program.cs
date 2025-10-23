using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter a word: ");
                string word = Console.ReadLine();

                if (word == "0")
                {                 
                    break;
                }
                Stack<char> stack = new Stack<char>();
                foreach (char c in word)
                {
                    stack.Push(c);
                }
                string reversed = "";
                while (stack.Count > 0)
                {
                    reversed += stack.Pop();
                }

                if (word.ToLower() == reversed.ToLower())
                {
                    Console.WriteLine($"'{word}'palindrome word.\n");
                }
                else
                {
                    Console.WriteLine($"'{word}'not a palindrome word.\n");
                }
            }
        }
    }
}


