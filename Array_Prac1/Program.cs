using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace Array_Prac1
{
    internal class Program
    {
        public class Book
        {
            public string Isbn { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public decimal Price { get; private set; }
            public int Stock { get; private set; } = 0;
            public Book(string isbn, string title, string author, decimal price, int stk)
            {
                this.Isbn = isbn;
                this.Title = title;
                this.Author = author;
                this.Price = price;
                this.Stock = stk;
            }
            public void UpdatePrice(decimal newPrice)
            {
                if (newPrice <= 0)
                {
                    throw new ArgumentException("Price cannot be negative or zero.");

                }
                this.Price = newPrice;
            }
            public bool ReduceStock(int quantity)
            {
                if (quantity <= 0 || quantity > Stock)
                    return false;

                Stock -= quantity;
                return true;
            }


        }
        static void Main(string[] args)
        {
            Book book1 = new Book("978-3-16-148410-0", "The Great Gatsby", "F. Scott Fitzgerald", 10.99m, 5);
            Book book2 = new Book("978-0-14-118263-6", "To Kill a Mockingbird", "Harper Lee", 7.99m, 3);
            Book book3 = new Book("978-0-452-28423-4", "1984", "George Orwell", 8.99m, 0);
            Book[] books = new Book[3];
            books[0] = book1;
            books[1] = book2;
            books[2] = book3;

            Console.WriteLine("Please select the book with isbn:");
            string? selectedIsbn = Console.ReadLine() ?? null;
            bool foundIsbn = false;
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i].Isbn == selectedIsbn)
                {
                    foundIsbn = true;
                    Console.WriteLine("Title: {0}, Author: {1}, Price: {2}, Stock: {3}", books[i].Title, books[i].Author, books[i].Price, books[i].Stock);

                    Console.WriteLine("How much quantity if needed");
                    int quantity = Convert.ToInt32(Console.ReadLine());
                    if (quantity > books[i].Stock)
                    {
                        Console.WriteLine("Sorry, we only have {0} in stock.", books[i].Stock);
                    }
                    else
                    {
                        ;
                        if (books[i].ReduceStock(quantity))
                        {

                            decimal totalPrice = quantity * books[i].Price;
                            Console.WriteLine("Total price: {0}", totalPrice);
                        }
                        else
                        {
                            Console.WriteLine("Sorry, we don't have enough stock.");
                        }
                    }
                    break;
                }
            }
            if (!foundIsbn)
            {
                {
                    Console.WriteLine("Sorry, we don't have the book with isbn {0}.", selectedIsbn);
                }
            }

            //Single Dimensional Array in C#
            // An array is a data structure that can hold a fixed number of values of the same type.
            // It is used to store multiple values in a single variable, instead of declaring separate variables for each value.
            // The values stored in an array are called elements, and each element can be accessed using its index.
            // The index of an array starts from 0, which means the first element is at index 0, the second element is at index 1, and so on.
            // The size of an array is fixed, which means you cannot change the size of an array after it has been created.
            // This declares an array of integers named numbers. However, it does not allocate memory for the array or assign any values to it.

            //Intialization of array
            int[] numbers;
                //Assigning values to the array method 1
                numbers = new int[] { 1, 2, 3 };
                //assigning values to the array method 2
                numbers[0] = 1;
                numbers[1] = 2;
                numbers[2] = 3;
                //intialization and meme=ory allocation in one line
                string[] friuts = new string[3];
                //indexing of array starts from 0
                friuts[0] = "Apple";
                friuts[1] = "Mango";
                friuts[2] = "Orange";
                //intialization and assigning values to the array in one line
                string[] vegetables = new string[] { "Tomato", "Potato", "Onion" };
                //or in simple way
                string[] veg = { "Tomato", "Potato", "Onion" };
                //to access the elements of the array we can use the index of the array
                Console.WriteLine(veg[0]); // Output: Tomato
                                           //to get the length of the array we can use the Length property of the array
                Console.WriteLine(veg.Length);
                //to loop through the elements of the array we can use the for loop

                string[] veggies = veg;
                veggies[1] = "Ramen";
                Console.WriteLine(veg[1]);
                //to loop through the elements of the array we can use the foreach loop
                foreach (var item in vegetables)
                {
                    Console.WriteLine(item);
                }
                //to sort the array we can use the Array.Sort() method
                Array.Sort(veg);
                //to display the sorted array
                foreach (var item in veg)
                {
                    Console.WriteLine(item);
                }
                //Multidimensional Array in C#
                // A multidimensional array is an array that can hold more than one dimension. It is used to store data in a tabular form, such as a matrix or a table.
                // The most common type of multidimensional array is a two-dimensional array, which can be thought of as a table with rows and columns. Each element in a two-dimensional array is accessed using two indices: one for the row and one for the column.
                //multidimenesional array can have dimension 32 maximum in c#
                //there are two types of multidimensional arrays in c#:
                //rectangular arrays and jagged arrays.
                //A rectangular array is a multidimensional array where all the rows have the same number of columns,
                //while a jagged array is a multidimensional array where the rows can have different numbers of columns.
                //Declaring a two-dimensional array


            }
        }

    }
