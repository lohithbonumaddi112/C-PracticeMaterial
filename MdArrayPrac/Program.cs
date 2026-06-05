using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks.Dataflow;
namespace MdArrayPrac
{
    internal class Program
    {
        public class Countries
        {
            string[] arra1 = new string[10];

            public Countries(string[] array)
            {
                this.arra1 = array;
                // Constructor can be used to initialize the array if needed
            }

            public void SortCountries()
            {
                Array.Sort(arra1);
                Array.Reverse(arra1);
            }
            public int GetCountryIndex(string country)
            {         
                if (Array.IndexOf(arra1, country) >=0)
                {
                    return Array.IndexOf(arra1, country);
                }   
                else
                {
                    return -1; // Return -1 if the country is not found
                }
            }

            public void DisplayCountries()
            {
                foreach (string s in arra1)
                {
                    Console.WriteLine(s);
                }




            }
            static void Main(string[] args)
            {

                Countries countries = new Countries(new string[10] { "America", "India", "China", "Russia", "Japan", "Germany", "France", "Italy", "Brazil", "Australia" });
                countries.SortCountries();
                Console.WriteLine("Sorted Countries in Descending Order:");
                countries.DisplayCountries();
                Console.WriteLine("Type one of the countries to get its index:");
                string? inputCountry = Console.ReadLine();
                int index = countries.GetCountryIndex(inputCountry ?? string.Empty);
                Console.WriteLine(index != -1 ? $"The index of {inputCountry} is: {index}" : $"{inputCountry} not found in the array.");

                int n = 0;
                int[][] arr = new int[3][];
                arr[0] = new int[3];
                arr[1] = new int[2];
                arr[2] = new int[4];
                for (int i = 0; i < arr.Length; i++)
                {
                    for (int j = 0; j < arr[i].Length; j++)
                    {
                        arr[i][j] = n;
                        n++;
                        Console.Write(arr[i][j] + " ");
                    }
                    Console.WriteLine();
                }


                //2D array declaration and initialization
                int[,] a = new int[2, 2];
                int[,] b = {
                { 3, 5, 6 },
                { 7, 8, 9 },
                { 10, 11, 13 } };
                a[0, 0] = 1;// Correct way to assign a value in a multi-dimensional array
                a[0, 1] = 2;
                a[1, 0] = 3;
                a[1, 1] = 4;
                for (int i = 0; i < a.GetLength(0); i++)
                {
                    for (int j = 0; j < a.GetLength(1); j++)
                    {
                        Console.Write(a[i, j] + " ");
                    }
                    Console.WriteLine();
                }
                for (int i = 0; i < b.GetLength(0); i++)
                {
                    for (int j = 0; j < b.GetLength(1); j++)
                    {
                        Console.Write(b[i, j] + " ");
                    }

                }
                int[,] c = new int[2, 3];
                int value = 1;
                for (int i = 0; i < c.GetLength(0); i++)
                {
                    for (int j = 0; j < c.GetLength(1); j++)
                    {
                        c[i, j] = value;
                        value++;
                        Console.WriteLine(c[i, j] + " ");
                    }
                }
                //Square matrix
                int[,] d = new int[2, 2];
                d[0, 0] = 1;
                d[0, 1] = 2;
                d[1, 0] = 3;
                d[1, 1] = 4;
                int[,] e = new int[2, 2];
                e[0, 0] = 5;
                e[0, 1] = 6;
                e[1, 0] = 8;
                e[1, 1] = 7;

                int[,] f = new int[2, 2];
                for (int i = 0; i < d.GetLength(0); i++)
                {
                    for (int j = 0; j < d.GetLength(1); j++)
                    {
                        f[i, j] = d[i, j] + e[i, j];
                        Console.Write(f[i, j] + " ");
                    }
                    Console.WriteLine();
                }
                int[,] g = new int[2, 2];
                for (int i = 0; i < d.GetLength(0); i++)
                {
                    for (int j = 0; j < d.GetLength(1); j++)
                    {
                        int value1 = 0;
                        Console.WriteLine("Enter the value for g[{0}, {1}]: ", i, j);
                        while (!int.TryParse(Console.ReadLine(), out value1))
                        {
                            Console.WriteLine("Invalid input. Please enter an integer value.");
                        }

                        g[i, j] = value1;
                    }
                    Console.WriteLine();
                }
                for (int i = 0; i < g.GetLength(0); i++)
                {
                    for (int j = 0; j < g.GetLength(1); j++)
                    {
                        if (i == j)
                        {
                            Console.Write(g[i, j] + " ");
                        }

                    }
                    Console.WriteLine();
                }
                for (int i = 0; i < g.GetLength(0); i++)
                {
                    Console.Write(g[i, i] + " ");

                }
                int[,] h =  {
            { 1,2,3,4 },
            { 5,6,7,8 },
            { 9,10,11,12 },
            { 13,14,15,16 } };

                for (int i = 0; i < h.GetLength(0); i++)
                {
                    for (int j = 0; j < h.GetLength(1); j++)
                    {
                        if (i == j)
                        {

                            Console.Write(h[i, j]);

                        }

                    }
                }
                for (int i = 0; i < h.GetLength(0); i++)
                {
                    for (int j = h.GetLength(1) - 1; j >= 0; j--)
                    {
                        if (i + j == h.GetLength(1) - 1)
                        {
                            Console.Write(h[i, j] + " ");
                        }

                    }
                }


                //00,1122,33
                //03,12,21,30

            }
        }
    }
}