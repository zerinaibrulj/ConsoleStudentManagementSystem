
namespace SimpleConsoleProject
{
    public class Program
    {
        const int MAX_STUDENTS = 100;               //ova varijabla je dostupna u cijelom programu 

        static string[] studentNames = new string[MAX_STUDENTS];
        static string[] studentEmails = new string[MAX_STUDENTS];
        static string[] studentPhoneNumbers = new string[MAX_STUDENTS];

        static int currentStudentCount = 0;


        static void Main(string[] args)
        {
            bool running = true;
            while (running == true)
            {
                Console.Clear();

                DisplayHeader();
                DisplayMenu();

                Console.Write("Please select an option (1-6): ");
                string option = Console.ReadLine();     //korisnik unosi opciju od 1 do 6


                if (option == "1")
                {
                    DisplayStudentManagmentMenu();
                }
                else if (option == "6")
                {
                    running = false;   //zaustavlja program
                }
                else
                {
                    Console.WriteLine("Option is not valid! Please try again.");
                }
            }
            Console.ReadKey();  //pauza da korisnik vidi rezultat
        }

             
        
        private static void DisplayHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║         STUDENT GRADE MANAGEMENT SYSTEM              ║");
            Console.WriteLine("║                   Version 1.0                        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\n");

            Console.WriteLine($"Current Students: {currentStudentCount}/{MAX_STUDENTS}");
            Console.WriteLine($"Current Date: {DateTime.Now.ToString("dd.MM.yyyy.")}");
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("\n");
            Console.WriteLine("┌─── MAIN MENU ─────────────────────────────────┐");
            Console.WriteLine("│ 1. Student Management                         │");
            Console.WriteLine("│ 2. Reports & Grades                           │");
            Console.WriteLine("│ 3. Analytics & Statistics                     │");
            Console.WriteLine("│ 4. Financial Management                       │");
            Console.WriteLine("│ 5. Data Import/Export                         │");
            Console.WriteLine("│ 6. Exit                                       │");
            Console.WriteLine("└───────────────────────────────────────────────┘");
        }

        private static void DisplayStudentManagmentMenu()
        {
            bool runningStudentManagementMenu = true;
            while (runningStudentManagementMenu)
            {
                Console.Clear();
                Console.WriteLine("\n┌─── STUDENTS MANAGEMENT ─────────────────────┐");
                Console.WriteLine("│ 1. Add New Student                            │");
                Console.WriteLine("│ 2. Edit Student Information                   │");
                Console.WriteLine("│ 3. Delete Student                             │");
                Console.WriteLine("│ 4. Search Student                             │");
                Console.WriteLine("│ 5. Record Attendance                          │");
                Console.WriteLine("│ 6. Add Student Notes                          │");
                Console.WriteLine("│ 7. Back to Main Menu                         │");
                Console.WriteLine("└───────────────────────────────────────────────┘");
                Console.WriteLine("\n");


                Console.Write("Select options: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewStudent();
                        break;
                    case "2":
                        EditStudent();
                        break;
                    case "3":
                        DeleteStudent();
                        break;
                    case "4":
                        SearchStudent();
                        break;
                    case "7":
                        runningStudentManagementMenu = false;
                        break;
                    default:
                        Console.WriteLine("Option is not valid! Please try again.");
                        break;
                }

                if (runningStudentManagementMenu == true && choice != "7")
                {
                    Console.ReadKey();
                }
            }
        }

        private static void SearchStudent()
        {
            Console.Write("\n Enter search term: ");
            string serachTerm = Console.ReadLine();

            serachTerm = serachTerm.ToLower();

            bool nothing = true;
            for (int i = 0; i < currentStudentCount; i++)
            {
                var found = studentNames[i].ToLower().Contains(serachTerm) ||
                            studentEmails[i].ToLower().Contains(serachTerm);

                if (found)
                {
                    nothing = false;
                    Console.WriteLine($"{i + 1}. {studentNames[i]} {studentEmails[i]}");
                }
            }

            if (nothing)
            {
                Console.WriteLine("\nNo students found.");
            }
        }

        private static void DeleteStudent()
        {
            if (currentStudentCount == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There is no students in the system.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\n ========= DELETE STUDENT =========");
            DisplayStudents();
            Console.Write("\nSelect student number to delete (0 to cancel)");
            int inputValue = int.Parse(Console.ReadLine());
            if (inputValue <= 0)
            {
                return;
            }

            int studentEditIndex = inputValue - 1;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\nAre you sure you want to delete {studentNames[studentEditIndex]}? (y/n)");
            Console.ResetColor();

            string choice = Console.ReadLine();

            if (choice == "y")
            {
                for (int i = studentEditIndex; i < currentStudentCount - 1; i++)
                {
                    studentNames[i] = studentNames[i + 1];
                    studentEmails[i] = studentEmails[i + 1];
                    studentPhoneNumbers[i] = studentPhoneNumbers[i + 1];
                }

                currentStudentCount = currentStudentCount - 1;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Student deleted successfully!");
                Console.ResetColor();
            }
        }

        private static void EditStudent()
        {
            if (currentStudentCount == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There is no students in the system.");
                Console.ResetColor();
                return;
            }

            Console.Clear();
            Console.WriteLine("\n ========= EDIT STUDENT =========");
            DisplayStudents();
            Console.Write("Select student number to edit (0 to cancel)");
            int inputValue = int.Parse(Console.ReadLine());
            if (inputValue <= 0)
            {
                return;
            }

            int studentEditIndex = inputValue - 1;

            Console.WriteLine($"\nEditing: {studentNames[studentEditIndex]}");
            Console.WriteLine("1. Edit Name");
            Console.WriteLine("2. Edit Email");
            Console.WriteLine("3. Edit Phone Number");
            Console.WriteLine("4. Cancel");
            Console.Write("Select option: ");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                Console.WriteLine("New name: ");
                studentNames[studentEditIndex] = Console.ReadLine();
            }
            else if (choice == "2")
            {
                Console.WriteLine("New Email: ");
                studentEmails[studentEditIndex] = Console.ReadLine();
            }
            else if (choice == "3")
            {
                Console.WriteLine("New Phone Number: ");
                studentPhoneNumbers[studentEditIndex] = Console.ReadLine();
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Student edited successfully!");
            Console.ResetColor();
        }

        private static void DisplayStudents()
        {
            for (int i = 0; i < currentStudentCount; i++)
            {
                Console.WriteLine($"{i + 1}. {studentNames[i]}");
            }
        }

        private static void AddNewStudent()
        {
            if (currentStudentCount == MAX_STUDENTS)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There is no more space for adding new student!");
                Console.ResetColor();
                return;
            }

            Console.Clear();
            Console.WriteLine("\n ========= ADD NEW STUDENT =========");
            Console.Write("Student Name: ");
            studentNames[currentStudentCount] = Console.ReadLine();

            Console.Write("Student Email: ");
            studentEmails[currentStudentCount] = Console.ReadLine();

            Console.Write("Student Phone Number: ");
            studentPhoneNumbers[currentStudentCount] = Console.ReadLine();

            // Increase currentStudentCounter (mark that student is added successfully) 
            currentStudentCount = currentStudentCount + 1;
            //currentStudentCount += 1;
            //currentStudentCount++;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Student added successfully!");
            Console.ResetColor();
        }
    }
}
