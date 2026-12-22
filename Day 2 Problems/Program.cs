using System.Text;

namespace Day_2_Problems
{
    internal class Program
    {


        #region Task 1 Long Distance
        static int ReadNumber(string message)
        {
            int num;
            do
            {
                Console.WriteLine(message);
                num = int.Parse(Console.ReadLine());
                if (num < 0)
                {
                    Console.WriteLine("Invaild Input ,Enter Positive Number ");
                }
            } while (num < 0);


            return num;
        }
        static void ReadArray(int[] numbers)
        {


            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"Enter Number [{i + 1}]: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

        }
        static int GetLongestDistance(int[] array)
        {
            int longDistance = 0;

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = array.Length - 1; j > i; j--)
                {
                    if (array[j] == array[i])
                    {
                        int distance = j - i - 1;
                        if (distance > longDistance)
                        {
                            longDistance = distance;
                        }

                        break;
                    }

                }

            }

            return longDistance;
        }
        //Optimized Version
        static int GetLongestDistanceV2(int[] array)
        {
            Dictionary<int, int> firstIndex = new Dictionary<int, int>();
            int maxDistance = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (firstIndex.ContainsKey(array[i]))
                {
                    int distance = i - firstIndex[array[i]] - 1;

                    if (distance > maxDistance)
                    {
                        maxDistance = distance;
                    }
                }
                else
                {
                    firstIndex[array[i]] = i;
                }
            }

            return maxDistance;
        }

        #endregion

        #region Task 2 Reversed Words
        static string ReadString(string message)
        {
            string text;

            Console.WriteLine(message);
            text = Console.ReadLine();

            return text;
        }

        static string[] ReverseWords(string text)
        {
            string[] words = text.Split(' ');

            string[] reversed = new string[words.Length];

            for (int i = 0; i < words.Length; i++)
            {
                reversed[i] = words[words.Length - 1 - i];
            }

            return reversed;
        }

        static string ReverseWordsV2(string text)
        {
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string result = "";

            for (int i = words.Length - 1; i >= 0; i--)
            {
                if (result.Length > 0)
                {
                    result += " ";
                }

                result += words[i];  //string is immutable -->once created never changed 
                                     //Any modifactin create new object
            }

            return result;
        }

        static string ReverseWordsV3(string text)
        {
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);


            StringBuilder result = new StringBuilder(); //mutable -->can modify on the same string without creat new object

            for (int i = words.Length - 1; i >= 0; i--)
            {
                if (result.Length > 0)
                {
                    result.Append(" ");
                }

                result.Append(words[i]);
            }

            return result.ToString();

        }
        #endregion

        #region Task3 Count OccurrancesOfOne
        static long CountOccurrencesOfOne()
        {
            long totalCount = 0;

            for (int number = 1; number <= 99_999_999; number++)
            {
                string text = number.ToString();

                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == '1')
                    {
                        totalCount++;
                    }
                }
            }

            return totalCount;
        }
        static long CountOccurrencesOfOneV2()
        {
            long totalCount = 0;

            for (int number = 1; number <= 99_999_999; number++)
            {
                int current = number;

                while (current > 0)
                {
                    if (current % 10 == 1) //check last digit
                    {
                        totalCount++;
                    }

                    current /= 10;  //delete last digit
                }
            }

            return totalCount;
        }

        static long CountOccurrencesOfOneV3(long limit)
        {
            long totalCount = 0;

            for (long place = 1; place <= limit; place *= 10)
            {
                long groupSize = place * 10;
                long fullGroups = (limit + 1) / groupSize;
                long remainder = (limit + 1) % groupSize;

                totalCount += fullGroups * place
                            + Math.Clamp(remainder - place, 0, place);
            }

            return totalCount;
        }
        #endregion



        static void Main(string[] args)
        {


            #region Test Task1 LongDestance In Array
            // int size = ReadNumber("Enter Array Size: ");
            // int[] numbers= new int[size];
            //ReadArray(numbers);
            // Console.WriteLine($"Long Distance : {GetLongestDistanceV2(numbers)}");
            #endregion

            #region Test Task2 Reverse Words

            //string[] reversedArray = ReverseWords(ReadString("Enter Any Text : "));

            //for (int i = 0; i < reversedArray.Length; i++)
            //{
            //    Console.Write(reversedArray[i] + " ");
            //}

            //Using V2

            //string reversedString = ReverseWordsV2(ReadString("Enter Any Text : "));

            //Console.WriteLine(reversedString);



            #endregion

            #region   Test Task3 count the occurrence of one
            //Console.WriteLine(CountOccurrencesOfOneV2());
           // Console.WriteLine(CountOccurrencesOfOneV3(99_999_999));

            #endregion














        }
    }
}
 