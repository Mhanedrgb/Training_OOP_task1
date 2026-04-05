//namespace OOPTask1
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Student student1 = new Student
//            {
//                Id = 1,
//                Name = "Ahmed",
//                Level = StudentLevel.Junior,
//                Address = new Address("Nasr City", "Cairo", 12345)
//            };

//            Student student2 = new Student
//            {
//                Id = 2,
//                Name = "Mai",
//                Level = StudentLevel.Senior,
//                Address = new Address("Dokki", "Giza", 54321)
//            };

//            List<Student> students = new List<Student> { student1, student2 };

//            foreach (var student in students) {
//                student.DisplayInfo();
//                Console.WriteLine();
//            }
//        }
//    }
//}



namespace OOPTask1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();

            Console.Write("How many students? ");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++) {
                Console.WriteLine($"\nEnter data of student {i+1} ");
                Student student = new Student();

                Console.Write("Enter ID: ");
                student.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                student.Name = Console.ReadLine();

                Console.WriteLine("Choose Level: Freshman, Sophomore, Junior, Senior");
                while (true)
                {
                    Console.Write("Enter Level: ");
                    string levelInput = Console.ReadLine();

                    if(Enum.TryParse(levelInput, true, out StudentLevel level))
                    {
                        student.Level = level;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid level, try again.");
                    }
                }

                Console.Write("Enter City: ");
                string city = Console.ReadLine();

                Console.Write("Enter Street: ");
                string street = Console.ReadLine();

                Console.Write("Enter Zip Code: ");
                int zip = int.Parse(Console.ReadLine());

                student.Address = new Address(street, city, zip);

               students.Add(student);
            }

            foreach (var student in students) {
                Console.WriteLine();
                student.DisplayInfo();
            }
        }
    }
}