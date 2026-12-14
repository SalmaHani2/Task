using System;
using System.Collections.Generic;
using System.Text;

namespace Task
{
    public class FizzBuzz
    {
        public static string FizzBuzzDetector(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return "Input is null or empty.";
            }
            string res = "";
            int p = 0;
            string ss = "";
            int con = 0;
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] != ' ')
                {
                    ss += input[i];

                }
                else
                {
                    p++;
                    if (p % 3 == 0 && p % 5 == 0)
                    {
                        res += "FizzBuzz ";
                        con++;
                    }
                    else if (p % 3 == 0)
                    {
                        res += "Fizz ";
                        con++;
                    }
                    else if (p % 5 == 0)
                    {
                        res += "Buzz ";
                        con++;
                    }
                    else
                    {
                        res += ss + " ";
                    }
                    ss = "";

                }

            }
            // Console.WriteLine(ss);
            //Console.WriteLine(p);
            p++;
            if (p % 3 == 0 && p % 5 == 0)
            {
                res += "FizzBuzz ";
                con++;
            }
            else if (p % 3 == 0)
            {
                res += "Fizz ";
                con++;
            }
            else if (p % 5 == 0)
            {
                res += "Buzz ";
                con++;
            }
            else
            {
                res += ss + " ";
            }
            string result = res + "\n" + "count: " + con;
            return result;
        }
    }
}
