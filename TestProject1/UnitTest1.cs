namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void FizzBuzzDetector_ReturnsCorrectMessageForNullOrEmptyInput()
        {
            //arrange
            string p = FizzBuzzDetector("");

            //act
            string e = "Input is null or empty.";

            //assert
            Assert.Equal(p, e);
        }
        //[Fact]
        //public void FizzBuzzDetector_ReturnsCorrectOutputForInput()
        //{
        //    //arrange
        //    string input = "Mary had a little lamb Little lamb";
        //    string expectedOutput = "Mary had Fizz little Buzz Fizz lamb";
        //    //act
        //    string actualOutput = FizzBuzzDetector(input);
        //    //assert
        //    Assert.Equal(expectedOutput, actualOutput);
        //}

        [Fact]
        public void CountWords_ReturnsCorrectCountForFizzBuzzWords()
        {
            //arrange
            string input = "Mary had Fizz little Buzz Fizz lamb, little Fizz Buzz had Fizz little lamb FizzBuzz fleece was Fizz as Buzz";
           
            //act
            int actualCount = CountWords(input);
            //assert
            Assert.Equal(9, actualCount);
        }
        [Fact]
        public void CountWords_ReturnsZeroForNoFizzBuzzWords()
        {
            //arrange
            string input = "Hello World";
            int expectedCount = 0;
            //act
            int actualCount = CountWords(input);
            //assert
            Assert.Equal(expectedCount, actualCount);
        }

        //[Fact]
        //public void FizzBuzzDetectorAndCountWords_IsWorkingTogether()
        //{
        //    //arrange
        //    string input = "Mary had a little lamb Little lamb";

        //    //act 
        //    string actualOutput = FizzBuzzDetector(input);
        //    int con = CountWords(input);

        //    //assert
        //    Assert.Equal(9, con);
        //}


        public static string FizzBuzzDetector(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return "Input is null or empty.";
            }
            string res = "";
            int p = 0;
            string ss = "";
           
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
                        
                    }
                    else if (p % 3 == 0)
                    {
                        res += "Fizz ";
                        
                    }
                    else if (p % 5 == 0)
                    {
                        res += "Buzz ";
                        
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
                
            }
            else if (p % 3 == 0)
            {
                res += "Fizz ";
               
            }
            else if (p % 5 == 0)
            {
                res += "Buzz ";
                
            }
            else
            {
                res += ss + " ";
            }
            
            return res;
        }
        public static int CountWords(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return 0;
            }
            int count = 0;
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for(int i=0; i < words.Length; i++)
            {
                if (words[i] == "Fizz" || words[i] == "Buzz" || words[i] == "FizzBuzz")
                {
                    count++;
                }

            }
            Console.WriteLine(count);
            return count;
        }
    }
}
