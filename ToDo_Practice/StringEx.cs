using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo_Practice
{
    internal class StringEx
    {
        public string ReverseString(string str)
        {
            // StringBuilder sb= new StringBuilder();
            string sb = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {

                //sb += str[i];
            }
            return sb.ToString();
        }


        public void FindDuplicate(string str)
        {
            int[] arr = new int[256];
            for (int i = 0; i < str.Length; i++)
            {
                arr[str[i]]++;
            }

            for (int i = 0; i < str.Length; i++)
            {
                if (arr[str[i]] >= 1)
                {
                    Console.WriteLine(str[i]);
                    arr[str[i]] = 0;
                }
            }
            Console.ReadLine();

        }

        public void Duplicate(string str)
        {
            int[] arr = new int[256];
            for (int i = 0; i < str.Length - 1; i++)
            {
                arr[str[i]]++;
            }
            for (int i = 0; i < str.Length; i++)
            {
                if (arr[str[i]] > 1)
                {
                    Console.WriteLine(str[i]);
                    arr[str[i]] = 0;
                }
            }
        }

        public void PlendromString(string str)
        {

            for (int i = 0; i < str.Length - 1 % 2; i++)
            {
                if (str[i] != str[str.Length - i - 1])
                {
                    Console.WriteLine("String is not polindrome !");
                    return;
                }
            }
            Console.WriteLine("String is polindrome !");
        }

        public void ChekPrime(int num)
        {
            if (num == 1 || num == 2)
            {
                Console.WriteLine("Number is prime");
            }
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    Console.WriteLine("Number is not a prime number");
                    return;
                }
            }
            Console.WriteLine("Number is a prime number");
        }
        public void FindVowels(string str)
        {
            string vowels = "aeiouAEIOU";
            int count = 0;
            foreach (char ch in str)
            {
                if (vowels.Contains(ch))
                {
                    count++;
                    Console.WriteLine(ch + " ");
                }
            }
            Console.WriteLine($"Total vowels {count}");
        }


        public void Occurence(string[] str)
        {
            Dictionary<string, int> charCount = new Dictionary<String, int>();
            foreach (var ch in str)
            {
                if (charCount.ContainsKey(ch))
                {
                    charCount[ch]++;

                }
                else
                {
                    charCount[ch] = 1;
                }
            }
            Console.WriteLine("Character occrences:");
            foreach (var items in charCount)
            {
                string displayChar = items.Key == " " ? "[Space]" : items.Key.ToString();
                Console.WriteLine($"Characte {displayChar} Occurence {items.Value} times");

            }
            Console.ReadLine();
        }

        public void Factorial(int n)
        {
            long result = 1;
            if (n == 1)
            {
                Console.WriteLine("Enter another number");
            }
            for (int i = n; i >= 1; i--)
            {
                Console.Write(result = result * i);


            }
            Console.WriteLine($"Factorial Of given number is {result}");


        }

        public void LeapYear(int year)
        {
            if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
            {
                Console.WriteLine("Year is leap year");
            }
            else
            {
                Console.WriteLine("Year is not leap year");
            }

            Console.ReadLine();
        }


        public void Fibbonacci(int num)
        {
            int a = 0; int b = 1;
            Console.WriteLine("Fibbonacci Series");
            for (int i = 0; i < num; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                b = a;
                a = temp;

            }
            Console.ReadLine();
        }


        public void SpyNumber(int num)
        {
            int sum = 0;
            int product = 1;
            while (num != 0)
            {
                int digit = num % 10;
                sum += digit;
                product *= digit;
                num = num / 10;

            }
            if (sum == product)
            {
                Console.WriteLine("Enter number is an Spy number");
            }
            else
            {

                Console.WriteLine("Enter number is not an spy number.");
            }
        }

        public void MergedTwoArray()
        {
            int[] arr1 = { 1, 3, 5, 7, 9, };
            int[] arr2 = { 2, 4, 6, 8, };
            int length1 = arr1.Length;
            int length2 = arr2.Length;
            int[] MergedArray = new int[length1 + length2];
            for (int i = 0; i < length1; i++)
            {
                MergedArray[i] = arr1[i];

            }
            for (int i = 0; i < length2; i++)
            {
                MergedArray[length1 + i] = arr2[i];
            }
            Array.Sort(MergedArray);
            Console.WriteLine("Merged and sorted array:");
            foreach (var item in MergedArray)
            {
                Console.Write(item);
            }
            Console.ReadLine();
        }

        public void Armstrong(int num)
        {
            int digits = num.ToString().Length;
            int sum = 0;
            int original = num;
            while (num != 0)
            {
                int digit = num % 10;
                sum += (int)Math.Pow(digit, digits);
                num = num / 10;

            }
            if (sum == original)
            {
                Console.WriteLine("Enter number is Armstrong");
            }
            else
            {
                Console.WriteLine("Enter number is not an Armstrong");
            }
        }

        public void DigitDuplicate()
        {
            int num = 1222345566;
            int[] arr = new int [10];
            while(num>0)
            {
                int digit = num % 10; //12345%10=5
                arr[digit]++; //arr[5]++
                num = num / 10; // 12345/10=1234 
            }
            for(int i = 0;i<10;i++)
            {
                if (arr[i]>1)
                {
                    Console.WriteLine(i);
                }
            }
        }


        //public int[] TwoSum(int target)
        //{
        //    int[] nums = { 2, 4, 6, 9, 7, 3 };
        //    Dictionary<int,int> map = new Dictionary<int,int>();
        //    for(int i=0;i<nums.Length;i++)
        //    {
        //        int sum = target - nums[i];
        //        if(map.ContainsKey(sum))
        //        {
        //            return new int[] { map[sum],i };
        //        }
        //        if (!map.ContainsKey(nums[i])) 
        //        {
        //            map[nums[i]] = nums[i]; 

        //        }
        //    }
        //    throw new ArgumentException("No two sum solution.");

        //}


        public List<int[]> TwoSumAll(int target)
        {
            int[] nums = { 2, 4, 6, 9, 7, 3 };
            Dictionary<int, List<int>> map = new Dictionary<int, List<int>>();
            List<int[]> result = new List<int[]>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                if (map.ContainsKey(complement))
                {
                    foreach (int index in map[complement])
                    {
                        result.Add(new int[] { index, i });
                    }
                }

                // Add the current index to the dictionary
                if (!map.ContainsKey(nums[i]))
                {
                    map[nums[i]] = new List<int>();
                }
                map[nums[i]].Add(i);
            }

            return result;
        }


        public void SearchBig()
        {
            int[] arr = { 2, 9, 4, 8, 3 };
            int max = int.MinValue;
            for (int i = 0; i < arr.Length; i++)
            {

                if (arr[i] > max)
                {
                    max = arr[i];


                }

            }
            Console.WriteLine($"Max value in array :{max}");

        }


        public void RemoveDuplicate()
        {
            List<int> nums = new List<int> { 1, 4, 2, 3, 2, 1, 4, 3, 6, 7, 6, 8 };
            List<int> Result = new List<int>();
           
            foreach (int i in nums)
            {
                if (!Result.Contains(i))
                {
                    Result.Add(i);
                }
            }
            Console.WriteLine("Remove Duplicate without using set");
            Console.WriteLine(string.Join(",", Result));
            Console.ReadLine();

        }

        public void RemoveDuplicateUsingHash()
        {
            List<int> Numbers = new List<int> { 2, 8, 5, 8, 2, 5, 9, };
            HashSet<int> Unique = new HashSet<int>(Numbers);
            List<int> Result = new List<int>(Unique);
            Console.WriteLine("Remove duplicate using set");
            Console.WriteLine(string.Join(",", Result));
            Console.ReadLine();
        }


        public void Shiftzero()
        {
            int[] arr = { 2, 8, 0, 6, 3, 0, 6, 8 };
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != 0)
                {
                    arr[count++] = arr[i];
                }
            }
            while (count < arr.Length)
            {
                arr[count++] = 0;
            }
            Console.WriteLine(string.Join(",", arr));
            Console.ReadLine();

        }


        public void SecondHighest()
        {
            int[] arr = { 2, 8, 6, 8, 9, 5 };
            int max1 = int.MinValue; int max2 = int.MaxValue;
            foreach (int num in arr)
            {
                if (num > max1)
                {
                    max2 = max1;
                    max1 = num;
                }
                else if (num > max2 && num != max1)
                {
                    max2 = num;
                }
            }
            Console.WriteLine($"Second highest number is:{max2}");
        }


        public void SortArray()
        {
            int[] arr = { 2, 6, 3, 8, 4 };
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] < arr[j + 1])
                    {
                        int tepm = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tepm;
                    }
                }
            }
            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
        }
        public void PrintDigit()
        {
            int num = 2314;
            char[] digit = num.ToString().ToCharArray();    
            for (int i = 0; i < digit.Length; i++)
            {
                for (int j = i + 1; j < digit.Length; j++)
                {
                    if(digit[j]> digit[i])
                    {
                        char temp = digit[i];
                        digit[i] = digit[j];
                        digit[j] = temp;


                    }



                }
            }
            int largest = int.Parse(new string(digit));
            Console.WriteLine("The largest digit from 2314 is :" + largest);
        }



        public class LcfHcf
        {
            public int Lcf(int a, int b)
            {
                while (b != 0)
                {
                    int temp = b;
                    b = a % b;
                    a = temp;

                }
                return a;
            }
            public int Hcf(int a, int b)
            {
                return (a * b) / Lcf(a, b);
            }
        }
    }

}
