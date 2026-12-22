namespace _01_Lab_Day_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LongDistance  
            //Console.WriteLine("Enter The Size Of Array : ");
            //int size = int.Parse(Console.ReadLine());

            //int[] numbers = new int[size];

            //for (int i = 0; i < size; i++)
            //{
            //    Console.WriteLine($"Enter Number [{i + 1}]: ");
            //    numbers[i] = int.Parse(Console.ReadLine());

            //}
            //int maxDistance = 0;

            //for (int i = 0; i < size; i++)
            //{
            //    for (int j = size - 1; j > 0; j--)
            //    {
            //        if (numbers[i] == numbers[j])
            //        {
            //            int distance = j - i - 1;

            //            if (distance > maxDistance)
            //            {
            //                maxDistance = distance;
            //                break;
            //            }

            //        }

            //    }
            //}

            //Console.WriteLine($"Longest Distance : {maxDistance}");

            #endregion

            #region Using AI

            //Console.WriteLine("Enter The Size Of Array : ");
            //int size = int.Parse(Console.ReadLine());

            //int[] numbers = new int[size];

            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number [{i + 1}] : ");
            //    numbers[i] = int.Parse(Console.ReadLine());
            //}

            //int maxDistance = 0;

            //for (int i = 0; i < size; i++)
            //{
            //    //No j>0 why? Search only after current index --> No need to check before i
            //    for (int j = size - 1; j > i; j--)
            //    {
            //        if (numbers[i] == numbers[j])
            //        {

            //            int distance = j - i - 1;

            //            if (distance > maxDistance)
            //            {
            //                maxDistance = distance;
            //            }

            //            // No need to continue searching for this value

            //            break;
            //        }
            //    }
            //}

            // Console.WriteLine($"Longest Distance : {maxDistance}");
            #endregion

            #region reverse Text

            //Console.WriteLine("Enter A Text : ");
            //string text = Console.ReadLine();

            //string[] words = text.Split(' ');

            ////Array.Reverse(words);
            //string[] reversed = new string[words.Length];

            //for (int i = 0; i < words.Length; i++)
            //{
            //    reversed[i] = words[words.Length - 1 - i];
            //}

            //Console.WriteLine(string.Join(" ", reversed));






            #endregion

            #region count the occurrence of 1 from 1 to 99,999,999 

            //Case 1 Using ToString()

            //long totalCount = 0;

            //for (int number = 1; number <= 99_999_999; number++)
            //{
            //    string text = number.ToString();

            //    for (int i = 0; i < text.Length; i++)
            //    {
            //        if (text[i] == '1')
            //        {
            //            totalCount++;
            //        }
            //    }
            //}

            //Console.WriteLine(totalCount);

            //Method 2 Using Only Numeric values 

            //long totalCount = 0;

            //for (int number = 1; number <= 99_999_999; number++)
            //{
            //    int current = number;

            //    while (current > 0)
            //    {
            //        if (current % 10 == 1) //check last digit
            //        {
            //            totalCount++;
            //        }

            //        current /= 10;  //delete last digit
            //    }
            //}

            //Console.WriteLine(totalCount);



            //Case 3: Using AI Is There Any Other Way to Do it in Approximately 1 Second or less?


            long totalCount = 0;
            long limit = 99_999_999;

            for (long place = 1; place <= limit; place *= 10)
            {
                long groupSize = place * 10;
                long fullGroups = (limit + 1) / groupSize;
                long remainder = (limit + 1) % groupSize;

                totalCount += fullGroups * place
                            + Math.Clamp(remainder - place, 0, place);
            }

            Console.WriteLine(totalCount);

            #endregion


        }
    }
}
