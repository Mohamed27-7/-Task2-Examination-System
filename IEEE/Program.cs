using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Intrinsics.Arm;

namespace IEEE
{
    public class Program
    {
        static void Main()
        {
            
            // Run And Enjoy :)

            int choice;
            bool v;
            Console.Clear();
            Subject[] Subjects = new Subject[100];
            int indx = 0;

            int Subjects_Counter = 0;

            do
            {
                System.Console.WriteLine("\n============= Examination System =============\n");
                System.Console.WriteLine("1. Add Subject");
                System.Console.WriteLine("2. Display Subjects");
                System.Console.WriteLine("3. Create Exam form Subject");
                System.Console.WriteLine("4. Start the Created Exam");
                System.Console.WriteLine("5. Exit.....");

                System.Console.WriteLine("\nEnter your Choice:");
                v = int.TryParse(Console.ReadLine(), out choice);





                switch (choice)
                {
                    case 1: // Adding Subject
                        {
                            if (Subjects[99] != null)
                            {
                                System.Console.WriteLine("\nSubjects Limit Reached\n");
                                break;
                            }
                            int id;
                            bool v2;
                            do
                            {
                                System.Console.WriteLine("\nEnter Subject ID");
                                v2 = int.TryParse(Console.ReadLine(), out id);

                                if (!v2 || id < 1)
                                {
                                    System.Console.WriteLine("\nInvalid ID!\n");
                                }
                            } while (!v2 || id < 1);
                            string name;
                            do
                            {
                                System.Console.WriteLine("Enter Subject Name:");
                                name = Console.ReadLine();
                            } while (name == "");
                            Subjects[Subjects_Counter] = new Subject(id, name);
                            Subjects_Counter++;
                            System.Console.WriteLine("\nSubject Added!");

                            break;
                        }

                    case 2: // Display created subjects
                        {
                            if (Subjects[0] == null)
                            {

                                System.Console.WriteLine("\nNo Subjects Added\n");
                                break;
                            }

                            System.Console.WriteLine("\nSubjects:");
                            for (int i = 0; i < Subjects.Length; i++)
                            {
                                if (Subjects[i] == null)
                                {
                                    break;
                                }
                                System.Console.Write($"{Subjects[i].subID} {Subjects[i].subName}    ");
                            }
                            System.Console.WriteLine("\n");
                            break;
                        }

                    case 3: //Creating Exam from a Subject
                        {
                            int id;
                            bool v2;
                            do
                            {
                                System.Console.WriteLine("Enter Subject ID:");
                                v2 = int.TryParse(Console.ReadLine(), out id);
                                if (!v2 || id < 1)
                                {
                                    System.Console.WriteLine("Invalid ID!\nEnter a Positive Integer\n");
                                }
                            } while (!v2 || id < 1);

                            System.Console.WriteLine("Searching for The Subject....\n");
                            //Searching for ID

                            bool found = false;
                            for (int i = 0; i < Subjects.Length; i++)
                            {
                                if (Subjects[i] == null)
                                {
                                    if (i == 0)
                                    {
                                        System.Console.WriteLine("No Subject Added");
                                        break;
                                    }
                                    System.Console.WriteLine("Not Found!");
                                    found = false;
                                    break;
                                }
                                if (Subjects[i].subID == id)
                                {
                                    System.Console.WriteLine($"Found!  {Subjects[i].subName}");
                                    indx = i;
                                    found = true;
                                    break;
                                }
                            }
                            if (!found) { break; }


                            int type;
                            bool v3;
                            do
                            {
                                System.Console.WriteLine("Enter Exam Type:");
                                System.Console.WriteLine("1. Final Exam             2.Practical Exam");
                                v3 = int.TryParse(Console.ReadLine(), out type);
                                if (!v3 || type < 1 || type > 2)
                                {
                                    System.Console.WriteLine("Invalid Type");
                                }
                            } while (!v3 || type < 1 || type > 2);

                            int time;
                            bool v4;
                            do
                            {
                                System.Console.WriteLine("Enter Exam time by minutes:");
                                v4 = int.TryParse(Console.ReadLine(), out time);
                                if (!v4 || time < 1)
                                {
                                    System.Console.WriteLine("Invalid Time");
                                    System.Console.WriteLine("Enter a Positive integer time");
                                }
                            } while (!v4 || time < 1);

                            Subjects[indx].CreateExam(type, time);
                            Console.Clear();
                            break;
                        }

                    case 4: // Start The Exam
                        {
                            if (Subjects[indx] == null)
                            {
                                System.Console.WriteLine("\nThere is no subject Added\n");
                                System.Console.WriteLine("First Add a Subject then Create an Exam.");
                                break;
                            }
                            else
                            {
                                if (!Subjects[indx].ExamCreated)
                                {
                                    System.Console.WriteLine("You have to create exam First");
                                    break;
                                }
                            }
                            Subjects[indx].subExam.ShowExam();

                            // Console.Clear();
                            // System.Console.WriteLine($"\n Your Result: {Subjects[indx].subExam.result}");
                            // Subjects[indx].subExam.result = 0;
                            break;
                        }

                    case 5:
                        {
                            System.Console.WriteLine("Exiting System....\n");
                            break;
                        }
                    default:
                        {
                            Console.Clear();
                            System.Console.WriteLine("\nInvalid Choice!\n");
                            break;
                        }
                }

            } while (!v || choice != 5);
        }
    };
}