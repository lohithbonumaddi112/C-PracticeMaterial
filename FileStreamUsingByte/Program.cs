using System;
using System.IO;
using System.Text;

namespace FileStreamUsingByte 
{

    public class Program 
    { 
        static void CopyFile(string Source,string Destination)
        {
           
           using FileStream fsp= new FileStream(Source, FileMode.Open, FileAccess.Read);
           using FileStream fsd= new FileStream(Destination,FileMode.Create, FileAccess.Write);
            byte [] buffer = new byte[1024];
            int bytesRead;
            while ((bytesRead = fsp.Read(buffer, 0, buffer.Length)) > 0)
            {
                fsd.Write(buffer, 0, bytesRead);
            }
            Console.WriteLine("File copied successfully!");
        }
        public static void Main(string[] args) 
        {
            string Source = @"C:\Users\bonumadd\Downloads\default (36).txt";
            string SR1= @"C:\Users\bonumadd\Downloads\xmldata1.txt";
            string Destination = @"C:\Users\bonumadd\Downloads\copied.xml\";
            try { CopyFile(SR1, Destination); } catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
                       
            Console.WriteLine("File copied successfully!");
            // WRITE BYTES
            Console.WriteLine("=== Writing Bytes ===");

            // Convert string to bytes
            string message = "Hello Lohith!";
            byte[] bytes = Encoding.UTF8.GetBytes(message);

            Console.WriteLine($"Message: {message}");
            Console.WriteLine($"Bytes: {string.Join(", ", bytes)}");
            Console.WriteLine($"Total bytes: {bytes.Length}");

            // Write bytes to file
            using (FileStream fs = new FileStream(
                Source, FileMode.Create, FileAccess.Write))
            {
                fs.Write(bytes, 0, bytes.Length);
                Console.WriteLine("Bytes written to file! ");
            }

            // READ BYTES
            Console.WriteLine("\n=== Reading Bytes ===");

            using (FileStream fs = new FileStream(
                Source, FileMode.Open, FileAccess.Read))
            {
                // Create buffer same size as file
                byte[] buffer = new byte[fs.Length];

                // Read bytes into buffer
                fs.ReadExactly(buffer, 0, buffer.Length);

                // Print raw bytes
                Console.WriteLine($"Raw bytes: {string.Join(", ", buffer)}");

                // Convert bytes back to string
                string result = Encoding.UTF8.GetString(buffer);
                Console.WriteLine($"Converted back: {result}");
            }


        }

    }
}