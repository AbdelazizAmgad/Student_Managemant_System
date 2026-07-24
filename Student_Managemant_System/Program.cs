namespace Student_Managemant_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager SM = new StudentManager();

            bool exit = false;
            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("==========================");
                Console.WriteLine("Student Management System");
                Console.WriteLine("==========================");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. show all students");
                Console.WriteLine("6. show all courses");
                Console.WriteLine("7. show all instructors");
                Console.WriteLine("8. Find Student");
                Console.WriteLine("9. Find Course");
                Console.WriteLine("10. Update Student");
                Console.WriteLine("11. Delete Student");
                Console.WriteLine("12. Check Enrollment");//Bouns
                Console.WriteLine("13. Get instructor name by course title");//Bouns
                Console.WriteLine("14. Exit");
                Console.Write("Choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1":// Add Student
                        Console.Write("Enter the student ID: ");
                        int studentId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter the student name: ");
                        string studentName = Console.ReadLine();
                        Console.Write("Enter the student age: ");
                        int studentAge = Convert.ToInt32(Console.ReadLine());

                        Student newStudent = new Student(studentId, studentName, studentAge);

                        if (SM.AddStudent(newStudent))
                        {
                            Console.WriteLine("Student added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add student.");
                        }
                        break;
                    case "2":// Add Instructor
                        Console.Write("Enter Instructor ID: ");
                        int instructorId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Instructor Name: ");
                        string instructorName = Console.ReadLine();
                        Console.Write("Enter Specialization: ");
                        string specialization = Console.ReadLine();

                        Instructor newInstructor = new Instructor(instructorId, instructorName, specialization);

                        if (SM.AddInstructor(newInstructor))
                        {
                            Console.WriteLine("Instructor added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add instructor.");
                        }
                        break;
                    case "3":// Add Course

                        Console.Write("Enter Course ID: ");
                        int courseId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Course Title: ");
                        string courseTitle = Console.ReadLine();
                        Console.Write("Enter Instructor ID: ");
                        int instructorIdForCourse = Convert.ToInt32(Console.ReadLine());

                        Instructor instructorForCourse = SM.FindInstructor(instructorIdForCourse);// Find the instructor by ID

                        if (instructorForCourse == null)
                        {
                            Console.WriteLine("Instructor not found.");
                            break;
                        }

                        Course newCourse = new Course(courseId, courseTitle, instructorForCourse);

                        if (SM.AddCourse(newCourse))// Add the course to the system
                        {
                            Console.WriteLine("Course added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add course already exists!!.");
                        }
                        break;
                    case "4":// Enroll Student in Course 
                        Console.Write("Enter student ID: ");
                        int studentIdForEnrollment = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter course ID: ");
                        int courseIdForEnrollment = Convert.ToInt32(Console.ReadLine());

                        if (SM.EnrollStudentInCourse(studentIdForEnrollment, courseIdForEnrollment))
                        {
                            Console.WriteLine("Student enrolled in course successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to enroll student in course.");
                        }

                        break;
                    case "5":// Show all students 
                        if (SM.Students.Count == 0)
                        {
                            Console.WriteLine("No students found.");
                        }
                        else
                        {
                            for (int i = 0; i < SM.Students.Count; i++)
                                Console.WriteLine(SM.Students[i].PrintDetails());
                        }

                        break;
                    case "6":// Show all courses
                        if (SM.Courses.Count == 0)
                        {
                            Console.WriteLine("No courses found.");
                        }
                        else
                        {
                            for (int i = 0; i < SM.Courses.Count; i++)
                                Console.WriteLine(SM.Courses[i].PrintDetails());
                        }

                        break;
                    case "7":// Show all instructors 
                        if (SM.Instructors.Count == 0)
                        {
                            Console.WriteLine("No instructors found.");
                        }
                        else
                        {
                            for (int i = 0; i < SM.Instructors.Count; i++)
                                Console.WriteLine(SM.Instructors[i].PrintDetails());
                        }
                        break;
                    case "8":// Find Student 
                        Console.WriteLine("1. search by Id");
                        Console.WriteLine("2. search by Name");

                        int choice1 = Convert.ToInt32(Console.ReadLine());

                        if (choice1 == 1)
                        {
                            Console.Write("Enter student ID: ");
                            int id = Convert.ToInt32(Console.ReadLine());
                            Student student = SM.FindStudent(id);
                            if (student != null)
                            {
                                Console.WriteLine(student.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("Student not found.");
                            }
                        }
                        else if (choice1 == 2)
                        {
                            Console.Write("Enter student name: ");
                            string name = Console.ReadLine();
                            Student student = SM.FindStudent(name);
                            if (student != null)
                            {
                                Console.WriteLine(student.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("Student not found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice.");
                        }

                        break;
                    case "9":// Find Course 
                        Console.WriteLine("1. search by Id");
                        Console.WriteLine("2. search by Title");

                        int choice2 = Convert.ToInt32(Console.ReadLine());

                        if (choice2 == 1)
                        {
                            Console.Write("Enter course ID: ");
                            int id = Convert.ToInt32(Console.ReadLine());
                            Course course = SM.FindCourse(id);
                            if (course != null)
                            {
                                Console.WriteLine(course.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("Course not found.");
                            }
                        }
                        else if (choice2 == 2)
                        {
                            Console.Write("Enter course title: ");
                            string title = Console.ReadLine();
                            Course course = SM.FindCourse(title);
                            if (course != null)
                            {
                                Console.WriteLine(course.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("Course not found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice.");
                        }
                        break;
                    case "10":// Update Student 
                        Console.Write("Enter student ID: ");
                        int UpdateStudentId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter new student name: ");
                        string newName = Console.ReadLine();
                        Console.Write("Enter new student Age: ");
                        int newAge = Convert.ToInt32(Console.ReadLine());

                        if (SM.UpdateStudent(UpdateStudentId, newName, newAge))
                        {
                            Console.WriteLine("Student updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to update student.");
                        }

                        break;
                    case "11":// Delete Student
                        Console.Write("Enter student ID: ");
                        int studentIdToDelete = Convert.ToInt32(Console.ReadLine());

                        if (SM.DeleteStudent(studentIdToDelete))
                        {
                            Console.WriteLine("Student deleted successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to delete student not found!!.");
                        }

                        break;
                    case "12":// Check Enrollment by student ID and course ID(Bouns)
                        Console.Write("Enter student ID: ");
                        int studentCheckId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter course ID: ");
                        int courseCheckId = Convert.ToInt32(Console.ReadLine());
                        Student studentToCheck = SM.FindStudent(studentCheckId);
                        Course courseToCheck = SM.FindCourse(courseCheckId);

                        if (SM.IsStudentEnrolledInCourse(studentCheckId, courseCheckId))
                        {
                            Console.WriteLine($"{studentToCheck.Name} is enrolled in {courseToCheck.Title}");
                        }
                        else
                        {
                            Console.WriteLine("Student is not enrolled in the course.");
                        }

                        break;
                    case "13":
                        // Get instructor name by course title logic(Bonus)
                        Console.Write("Enter course title: ");
                        string searchTitle = Console.ReadLine();

                        string instNameResult = SM.GetInstructorName(searchTitle);

                        if (instNameResult != null)
                        {
                            Console.WriteLine($"Instructor for course '{searchTitle}': {instNameResult}");
                        }
                        else
                        {
                            Console.WriteLine("Course not found.");
                        }

                        break;
                    case "14":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }

        }
    }
}
