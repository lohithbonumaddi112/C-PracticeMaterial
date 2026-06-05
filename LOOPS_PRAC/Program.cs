using System.Globalization;

namespace LOOPS_PRACS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string star = "*";
            int num = 20;
            string[] even = { "Apple", "Mango", "Orange" };
            //For loop to print the star pattern
            for (int i = 0; i < num; i++)
            {

                Console.WriteLine(star);
                star += "*";
            }
            //for loop to print the star pattern in reverse order
            for (int i = num; i > 0; i--)
            {
                string star1 = new string('*', i);
                Console.WriteLine(star1);
            }
            //for loop to print pyramid pattern
            for (int i = 1; i <= num; i++)
            {
                string spaces = new string(' ', num - i);
                string stars = new string('*', 2 * i - 1);
                Console.WriteLine(spaces + stars);
            }
            for (int i = num; i >= 1; i--)
            {
                string space = new string(' ', num - i);
                string stars = new string('*', 2 * i - 1);
                Console.WriteLine(space + stars);
            }


            //foreach loop to print the fruits in the array
            foreach (string fruit in even)
            {
                Console.WriteLine("Fruit: {0}", fruit);
            }
            //while loop to print the even numbers from 1 to 20
            int n = 2;
            while (n < 20)
            {
                Console.WriteLine(n);
                n += 2;
            }
            int j = 1;
            int sum = 0;
            while (j <= 10)
            {
                sum += j;
                j++;
            }
            Console.WriteLine("The sum of numbers from 1 to 10 is: {0}", sum);
            int k = 1234;
            //reverse the number
            int reverse = 0;
            while (k > 0)
            {
                int digit = k % 10;
                reverse = reverse * 10 + digit;
                k /= 10;
            }
            Console.WriteLine("The reverse of the number is: {0}", reverse);
            //palindrome number for integer
            int num1 = 12321;
            int reverse1 = 0;
            int dg2 = 0;
            int ord1 = num1;//store the original number for comparison num1 will be modified in the loop
            while (num1 > 0)
            {
                dg2 = num1 % 10;
                reverse1 = reverse1 * 10 + dg2;
                num1 /= 10;
            }
            Console.WriteLine("The reverse of the number is: {0}", reverse1);
            if (ord1.Equals(reverse1))
            {
                Console.WriteLine("The number is a palindrome.");
            }
            else
            {
                Console.WriteLine("The number is not a palindrome.");
            }

            //palindrome number for string
            string word = "LeveL";
            string reversedWord = "";
            for (int i = word.Length - 1; i >= 0; i--)
            {
                reversedWord += word[i];
            }
            if (word == reversedWord)
            {
                Console.WriteLine("The word is a palindrome.");
            }
            else
            {
                Console.WriteLine("The word is not a palindrome.");
            }
            //do-while loop to print the numbers from 1 to 10
            int a = 0;
            int sumdo = 0;
            do { sumdo += a; a++; } while (a <= 10);
            Console.WriteLine("The sum of numbers from 1 to 10 is: {0}", sumdo);
            //do-while loop to print the even numbers from 1 to 20
            int b = 2;
            do { Console.WriteLine(b); b += 2; } while (b <= 20);
            // do -while loop to reverse a number
            int c = 1234;
            int reversec = 0;
            int ord = c;
            do { int dig = c % 10; reversec = reversec * 10 + dig; c /= 10; } while (c > 0);
            Console.WriteLine("The reverse of the number is: {0}", reversec);
            //do-while loop check even or odd
            int d = 0;

            do { if (d % 2 == 0) { Console.WriteLine("The number is even " + d); } else { Console.WriteLine("The number is odd." + d); } d++; } while (d <= 25);
            //do- while loop for mulplication table
            int u = 1;
            int table = 5;
            do
            {
                Console.WriteLine("{0}*{1}={2}", table, u, table * u);
                u++;
            }
            while (u <= 10);
            //do-while loop to print the star pattern
            int e = 1;
            int r = 20;
            do { string space = new string(' ', r - e); string stardo = new string('*', 2 * e); Console.WriteLine(space + stardo); e++; } while (e <= r);
            int w = 20;
            int f = 1;
            do
            {
                string space = new string(' ', 20 - w);
                string sars = new string('*', 2 * w - 1);
                Console.WriteLine(space + sars); w--;
            } while (w >= f);

        }
    }
}