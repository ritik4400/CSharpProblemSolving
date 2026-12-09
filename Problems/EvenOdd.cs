using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;

class EvenOdd
{
    public static void check()
    {

        Console.WriteLine("Enter a number: ");

        int number = int.Parse(Console.ReadLine()!);

        if (number % 2 == 0)
        {
            Console.WriteLine($"{number} is even");
        }
        else
        {
            Console.WriteLine($"{number} is odd");
        }
    }

    public static void largest()
    {
        int a = 10, b = 25, c = 15;

        int largest = a;

        if (b > largest)
        {
            largest = b;
            Console.WriteLine($"{b} is largest");
        }
        else if (c > largest)
        {
            largest = c;
            Console.WriteLine($"{c} is largest");
        }
        else
        {
            Console.WriteLine("Largest now found");
        }
    }

    public static int sum(int num)
    {

        if (num < 0)
        {
            throw new ArgumentException("Number cannot be negative");
        }
        if (num == 0 || num == 1)
        {
            return num;
        }

        int sum = 0;

        for (int i = 1; i <= num; i++)
        {
            sum += i;
        }

        return sum;

    }

    public static void PrintTable(int number)
    {
        for (int i = 1; i <= 10; i++)
        {
            int result = number * i;
            Console.WriteLine(result);
        }
    }

    public static void FindFactorial(int number)
    {
        int factorial = 1;
        for (int i = number; i >= 1; i--)
        {
            factorial *= i;

        }
        Console.WriteLine(factorial);
    }

    public static void PrintFibonacciSeries(int num)
    {
        int a = 0, b = 1, c;
        Console.WriteLine(a);
        Console.WriteLine(b);

        for (int i = 2; i < num; i++)
        {
            c = a + b;
            Console.WriteLine(c);
            a = b;
            b = c;
        }

    }

    public static void CheckPrime(int num)
    {
        for (int i = 2; i < num; i++)
        {
            if (num % i == 0)
            {
                Console.WriteLine($"Not a Prime Number {num}");
                return;
            }
        }

        Console.WriteLine($"Prime Number {num}");
    }
    public static int ReverseDigit(int num)
    {
        int reversed = 0;
        int original = num;

        while (num != 0)
        {
            int lastDigit = num % 10;
            reversed = (reversed * 10) + lastDigit;
            num /= 10;
        }

        return reversed;

    }
    public static int sumOfDigits(int num)
    {
        int sum = 0;

        while (num != 0)
        {
            int last = num % 10;
            sum += last;
            num /= 10;
        }
        return sum;
    }

    public static string CheckPalindrome(int number)
    {
        int original = number;
        int reverse = 0;

        while (number != 0)
        {
            int last = number % 10;
            reverse = (reverse * 10) + last;
            number = number / 10;
        }

        if (original == reverse)
        {
            return "It is a palindrome";
        }
        else
        {
            return "not a palindrome";
        }
    }

    public static string IsArmstrong(int num)
    {
        int original = num;
        int sum = 0;

        int digit = num.ToString().Length;

        while (num > 0)
        {
            int last = num % 10;
            sum += (int)Math.Pow(last, digit);
            num = num / 10;
        }
        return original == sum ? "it is an Armstrong" : "Not an armstrong";
    }

    public static string LeapYear(int year)
    {
        if (year % 400 == 0)
        {
            return $"{year} is a Leap year";
        }
        else if (year % 100 == 0)
        {
            return $"{year} is not a leap year";
        }
        else if (year % 100 == 0)
        {
            return $"{year} is a Leap year";
        }
        else
        {
            return $"{year} not a leap year";
        }
    }

    public static void swapNum()
    {
        int a = 1, b = 2, c;

        c = a;
        a = b;
        b = c;

        Console.WriteLine($"a : {a} , b : {b}");
    }

    public static void swapWithoughTemp()
    {
        int a = 3, b = 2;

        a = a + b;
        b = a - b;
        a = a - b;

        Console.WriteLine($"a : {a} , b : {b}");
    }
    public static int FindGCD(int num1, int num2)
    {
        while (num2 != 0)
        {
            int temp = num2;
            num2 = num1 % num2;
            num1 = temp;
        }
        return num1;

    }
    public static int FindLCM(int n1, int n2)
    {
        int gcd = FindGCD(n1, n2);
        int lcm = (n1 * n2) / gcd;
        return lcm;
    }

    public static void PrintPrime(int num)
    {
        for (int J = 2; J <= num; J++)
        {
            bool isPrime = true;

            for (int i = 2; i * i <= J; i++)
            {
                if (J % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
            {
                Console.WriteLine($"{J} is a prime number");
            }
        }
    }

    public static int CountDigit(int num)
    {
        num = Math.Abs(num);
        int count = 0;

        do
        {
            count++;
            num = num / 10;
        } while (num > 0);

        return count;
    }

    public string CalculatePower(int bas, int exp)
    {
        int result = 1;

        for (int i = 1; i <= exp; i++)
        {
            result *= bas;
        }
        return $"{bas} ^ {exp} = {result}";
    }

    public static string PerfectNumber(int num)
    {
        int original = num;
        int divisor = 0;

        for (int i = 1; i < num; i++)
        {
            if (num % i == 0)
            {
                divisor += i;
            }
        }

        if (original == divisor)
        {
            return "It is a perfect number";
        }
        else
        {
            return "not an perfect number";
        }
    }

    public static int FindMaxArr()
    {
        int[] numbers = { 5, 3, 8, 1, 9, 2 };

        int max = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        return max;

    }
    public static int FindSmallestArr()
    {
        int[] numbers = { 5, 3, 8, 1, 9, 2 };

        int min = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] < min)
            {
                min = numbers[i];
            }
        }

        return min;

    }

    public static void SortArray()
    {
        int[] numbers = { 5, 3, 8, 1, 9, 2 };// 3 5 1 8 2 9

        for (int i = 0; i < numbers.Length - 1; i++)
        {
            for (int j = 0 ; j < numbers.Length - 1 - i ; j++)
            {
                if (numbers[j] > numbers[j + 1])
                {
                    int temp = numbers[j];
                    numbers[j] = numbers[j + 1];
                    numbers[j + 1] = temp;
                }
            }
        }
        Console.WriteLine(string.Join(" ", numbers));

    }

    public static string ReverseString()
    {
        string text = "Hello";

        string reversed = "";

        for(int i = text.Length - 1 ; i >= 0 ; i--)
        {
            reversed += text[i];
            // Console.WriteLine("reversed  : " + reversed);
        }

        return reversed;
 
    }

    public static void ReverseCharArray(string text)
    {

        char[] chars = text.ToCharArray();

        int left = 0;
        int right = chars.Length - 1;

        while(left < right)
        {
            char temp = chars[left];
            chars[left] = chars[right];
            chars[right] = temp;

            left++;
            right--;
        }

        string reverse = new string(chars);

        Console.WriteLine(reverse);
    }

    public static void CheckPalindromeOne()
    {
        string text = "heeH";



        char[] chars = text.ToLower().ToCharArray();
        Console.WriteLine("chars" + chars);

        bool isPalindrome = true;

        int left = 0;
        int right = chars.Length - 1;
        Console.WriteLine(right);

        while(left < right)
        {
            if(chars[left] != chars[right])
            {
                isPalindrome = false;
                break;
            }
            left++;
            right--;
        }

        if (isPalindrome)
        {
            Console.WriteLine("It is a Palindrome");
        }
        else
        {
            Console.WriteLine("It is not a Palindrome");
        }

    }

    public static void checkPalindromeNumber()
    {
        int number = -123;

        if( number < 0)
        {
            Console.WriteLine("Invalid");
            return;
        }

        int original = number;
        int reversed = 0;

        while(number > 0)
        {
            int digit = number % 10;
            reversed = reversed * 10 + digit;
            number = number / 10;
        }

        if (original == reversed)
        {
            Console.WriteLine("It is a palindome : "+ reversed);
        }
        else
        {
            Console.WriteLine("Not a palindrome : "+ reversed);
        }
        


    }

    public static bool Anagram()
    {
        string first = "listen";
        string second = "silent";

        if(first.Length != second.Length)
        {
            return false;
        }

        char[] arr1 = first.ToCharArray();
        char[] arr2 = second.ToCharArray();

        Array.Sort(arr1);
        Array.Sort(arr2);


        for(int i = 0 ; i < arr1.Length ; i++)
        {
            if(arr1[i] != arr2[i])
            {
                return false;
            }
        }
            
        return true;
    }

    public static void FindDuplicates()
    {
        int[] numbers = {1, 2, 3, 3, 4, 5, 1, 4};

        for(int i = 0 ; i < numbers.Length ; i++)
        {
            for(int j = i + 1 ; j < numbers.Length ; j++)
            {
                if(numbers[i] == numbers[j])
                {
                    Console.WriteLine($"Duplicate : {numbers[j]}");
                    break;
                }
            }
        }
    }

    public static void FirstNonRepeatWords()
    {
        string text = "aabbcde";

        for(int i = 0 ; i < text.Length; i++)
        {
            int count = 0;

            for(int j = 0 ; j < text.Length; j++)
            {
                if(text[i] == text[j])
                {
                    count++;
                }
            }
            if(count== 1)
            {
                Console.WriteLine($"First Non repeating character  : {text[i]}");
                break;
            }
        }
    }

    public static void countCharFrequency()
    {
        string text = "abbcccdddd";

        Dictionary<char,int> frequency = new Dictionary<char, int>();

        foreach(char c in text)
        {
            if (frequency.ContainsKey(c))
            {
                frequency[c]++;
            }
            else
            {
                frequency[c] = 1;
            }
        }

        foreach(var item in frequency)
        {
            Console.WriteLine($"{item.Key} : {item.Value}");
        }
    }

    public static void RemoveDuplicatesFromString(string text)
    {
        // string text = "Programming";

        HashSet<char> seen = new HashSet<char>();

        string result = "";

        foreach (var c in text)
        {
            if (!seen.Contains(c))
            {
                seen.Add(c);
                result += c;
            }
        }
        Console.WriteLine(result);
    }

    public static void RemoveDuplicatesFromArray()
    {
        int[] num = {1, 2, 3, 3, 4, 5, 1, 4};

        int [] newarray = new HashSet<int>(num).ToArray();

        foreach (var i in newarray)
        {
            Console.WriteLine(i);
        }
    }


    public static void TwoSum()
    {
        int[] numbers = {2 , 7 , 11 , 15};

        int target = 9;

        Dictionary<int,int> seen = new Dictionary<int, int>();

        for(int i = 0 ; i < numbers.Length ; i++)
        {
            int complement = target - numbers[i];

            if (seen.ContainsKey(complement))
            {
                Console.WriteLine($"Indeces: {seen[complement]} : {i}");
                return;
            }
            seen[numbers[i]] = i;
        }

        Console.WriteLine("No pair found");
    }

    public static void SumAndAverage()
    {
        int [] numbers = { 10, 20, 30, 40, 50 };

        int sum = 0;
        int length = numbers.Length;

        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
        }

        int average = sum / length ;

        Console.WriteLine($"sum : {sum} . average : {average} : Length : {length}");
    }

}

