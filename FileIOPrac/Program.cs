using System.Text;

namespace FileIOPrac
{
    class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Department { get; set; }
        public string? Email { get; set; }
    }

    class Program
    { 
        static void SaveEmployees(List<Employee> ls,string filePath)
        {
            StreamWriter writer = new StreamWriter(filePath);
            using (writer)
            {
                foreach (Employee emp in ls)
                {
                    writer.WriteLine($"{emp.Id},{emp.Name},{emp.Department},{emp.Email}");
                }
            }
            writer.Close();
        }
        static List<Employee> LoadEmployee(string filePath)
        { 
            Employee emp = new Employee();
            StreamReader reader = new StreamReader(filePath);
            var r =reader.ReadLine(); // Skip header line
            
            while ((r = reader.ReadLine()) != null)
            { 
                var parts = r.Split(',');
                emp.Id = int.Parse(parts[0]);
                emp.Name = parts[1];
                emp.Department = parts[2];
                emp.Email = parts[3];
            }
            reader.Close();
            return new List<Employee> { emp };
        }
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\bonumadd\Downloads\default (37).xml";
            File.WriteAllText(filePath, "Hello Dheeru!\nThis is a test file.");
            Console.WriteLine("File written!");
            if (File.Exists(filePath)) Console.WriteLine("File exists!");


            Console.WriteLine("------------------------------");
            string fileContent = File.ReadAllText(filePath);
            Console.WriteLine($"File content:\n{fileContent}");

            File.AppendAllText(filePath, "\nNew line added!");
            Console.WriteLine("File content after appending:");

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines) Console.WriteLine(line);
            Console.WriteLine(fileContent);
            StreamWriter writer = new StreamWriter(filePath);
            writer.WriteLine("This is written using StreamWriter.");
            writer.WriteLine("StreamWriter allows for more control over writing.");
            writer.WriteLine("You can write multiple lines and manage resources better.");
            writer.Close();

            StreamReader reader = new StreamReader(filePath);
            using (reader)
            {
                string? line;
                Console.WriteLine("------------------------------");
                Console.WriteLine("Reading file using StreamReader:");
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
            File.Delete(filePath);
            Console.WriteLine("File deleted!");

            Console.WriteLine("------------------------------");
            string dirPath = @"C:\Users\bonumadd\Downloads\TestDir";
            Directory.CreateDirectory(dirPath);
            Console.WriteLine("Directory created!");
            File.WriteAllText($"{dirPath}\\testfile1.txt", "This is a test file 1 inside the directory.");
            File.WriteAllText($"{dirPath}\\testfile2.txt", "This is a test file 2 inside the directory.");
            File.WriteAllText($"{dirPath}\\testfile3.txt", "This is a test file 3 inside the directory.");

           if(Directory.Exists(dirPath)) Console.WriteLine("Directory exists!");
            string[] files = Directory.GetFiles(dirPath);
            Console.WriteLine("Files in the directory:");
            foreach (string file in files) Console.WriteLine(file);
            Directory.Delete(dirPath, true);
            Console.WriteLine("Directory deleted!");
            Console.WriteLine("------------------------------");

            string? empFilePath = @"C:\Users\bonumadd\Downloads\employees.csv";
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Dheeru", Department = "IT", Email = "Dheeru@example.com" },
                new Employee { Id = 2, Name = "Ram", Department = "HR", Email = "Ram@example.com" },
                new Employee { Id = 3, Name = "Shyam", Department = "Finance", Email = "Shyam@example.com" },
                new Employee{ Id = 4, Name = "Mohan", Department = "Marketing", Email = "Mohan@example.com" }
            };
            SaveEmployees(employees, empFilePath);
            List<Employee> loadedEmployees = LoadEmployee(empFilePath);
            foreach (var emp in loadedEmployees)
            { Console.WriteLine($"Employee ID: {emp.Id}\nEmployee Name: {emp.Name}\nDepartment : {emp.Department}\nEmail : {emp.Email}"); }


         

        }

    }
}