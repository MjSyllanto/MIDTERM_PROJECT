using System;
using System.Text.RegularExpressions;

public class SinglyLinkedList
{
    private Node head;

    public SinglyLinkedList()
    {
        head = null;
    }

    // Add Student
    public void AddStudent()
    {
        Console.Write("Enter ID: ");
        int id = GetValidIntInput();

        if (SearchStudentByID(id) != null)
        {
            Console.WriteLine("Duplicate ID! Student already exists.");
            return;
        }

        Console.Write("Enter Name: ");
        string name = GetValidName();

        Console.Write("Enter Course: ");
        string course = GetValidCourse();

        Console.Write("Enter Year Level: ");
        int yearLevel = GetValidYearLevel();

        Console.Write("Enter GPA: ");
        float gpa = GetValidGPA();

        Student newStudent = new Student(id, name, course, yearLevel, gpa);
        Node newNode = new Node(newStudent);

        // Ask user where to insert
        Console.WriteLine("\nWhere do you want to add the student?");
        Console.WriteLine("1. At the beginning");
        Console.WriteLine("2. At the end");
        Console.WriteLine("3. At a specific position");
        Console.Write("Enter choice (1-3): ");

        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 3)
        {
            Console.WriteLine("Invalid choice! Please enter 1, 2, or 3.");
            Console.Write("Enter choice (1-3): ");
        }

        switch (choice)
        {
            case 1: // Beginning
                newNode.Next = head;
                head = newNode;
                break;

            case 2: // End
                if (head == null)
                {
                    head = newNode;
                }
                else
                {
                    Node current = head;
                    while (current.Next != null)
                    {
                        current = current.Next;
                    }
                    current.Next = newNode;
                }
                break;

            case 3: // Specific position
                Console.Write("Enter the position (1 = beginning): ");
                int position;
                while (!int.TryParse(Console.ReadLine(), out position) || position <= 0)
                {
                    Console.WriteLine("Invalid position! Enter a positive integer.");
                    Console.Write("Enter the position: ");
                }

                if (position == 1) // same as beginning
                {
                    newNode.Next = head;
                    head = newNode;
                }
                else
                {
                    Node current = head;
                    int count = 1;

                    while (current != null && count < position - 1)
                    {
                        current = current.Next;
                        count++;
                    }

                    if (current == null) // if position is greater than length, add at end
                    {
                        Console.WriteLine("Position is beyond the list length. Adding at the end instead.");
                        if (head == null)
                        {
                            head = newNode;
                        }
                        else
                        {
                            current = head;
                            while (current.Next != null)
                            {
                                current = current.Next;
                            }
                            current.Next = newNode;
                        }
                    }
                    else
                    {
                        newNode.Next = current.Next;
                        current.Next = newNode;
                    }
                }
                break;
        }

        Console.WriteLine("Student added successfully!");
    }

    // Delete Student
    public void DeleteStudent()
    {
        Console.Write("Enter ID to delete: ");
        int id = GetValidIntInput();

        if (head == null)
        {
            Console.WriteLine("No student records available.");
            return;
        }

        if (head.Student.Id == id)
        {
            head = head.Next;
            Console.WriteLine($"Student with ID {id} deleted successfully!");
            return;
        }

        Node current = head;
        while (current.Next != null)
        {
            if (current.Next.Student.Id == id)
            {
                current.Next = current.Next.Next;
                Console.WriteLine($"Student with ID {id} deleted successfully!");
                return;
            }
            current = current.Next;
        }

        Console.WriteLine("Student with that ID not found.");
    }

    // Search Student
    public void SearchStudent()
    {
        Console.WriteLine("Search by: 1. ID 2. Name");
        int choice = GetValidIntInput();

        if (choice == 1)
        {
            Console.Write("Enter ID: ");
            int id = GetValidIntInput();
            Node result = SearchStudentByID(id);

            if (result != null)
                PrintStudentInfo(result.Student);
            else
                Console.WriteLine("Student not found.");
        }
        else if (choice == 2)
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Node current = head;
            bool found = false;

            while (current != null)
            {
                if (current.Student.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    PrintStudentInfo(current.Student);
                    found = true;
                }
                current = current.Next;
            }

            if (!found)
            {
                Console.WriteLine("No students found with that name.");
            }
        }
    }

    // Update Student
    public void UpdateStudent()
    {
        Console.Write("Enter ID to update: ");
        int id = GetValidIntInput();

        Node current = head;

        while (current != null)
        {
            if (current.Student.Id == id)
            {
                Console.WriteLine("Student found. Current Information:");
                PrintStudentInfo(current.Student);

                Console.Write("Enter new Name (current: {0}): ", current.Student.Name);
                current.Student.Name = GetValidName();

                Console.Write("Enter new Course (current: {0}): ", current.Student.Course);
                current.Student.Course = GetValidCourse();

                Console.Write("Enter new Year Level (current: {0}): ", current.Student.YearLevel);
                current.Student.YearLevel = GetValidYearLevel();

                Console.Write("Enter new GPA (current: {0}): ", current.Student.GPA);
                current.Student.GPA = GetValidGPA();

                Console.WriteLine($"Student with ID {id} updated successfully!");
                return;
            }
            current = current.Next;
        }

        Console.WriteLine("Student with that ID not found.");
    }

    // Display All Students Method (step-by-step)
    public void DisplayAllStudents()
    {
        if (head == null)
        {
            Console.WriteLine("No student records available.");
            return;
        }

        Console.WriteLine("\nAll Student Information:");

        Node current = head;
        int count = 1;

        while (current != null)
        {
            Console.WriteLine($"\n--- Student #{count} ---");
            PrintStudentInfo(current.Student);

            current = current.Next;
            count++;

            if (current != null) // ✅ if there’s still another student
            {
                Console.WriteLine("\nPress any key to see the next student...");
                Console.ReadKey();
            }
        }

        Console.WriteLine("\nEnd of student list.");
    }

    // Helper: Search by ID
    private Node SearchStudentByID(int id)
    {
        Node current = head;
        while (current != null)
        {
            if (current.Student.Id == id)
                return current;
            current = current.Next;
        }
        return null;
    }

    // Validation Helpers
    private int GetValidIntInput()
    {
        int result;
        while (!int.TryParse(Console.ReadLine(), out result) || result <= 0)
        {
            Console.WriteLine("Invalid input! Please enter a positive integer.");
        }
        return result;
    }

    private string GetValidName()
    {
        string name;
        while (true)
        {
            name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"^[A-Za-z\s]+$"))
                Console.WriteLine("Invalid Name! Only letters and spaces allowed.");
            else
                break;
        }
        return name;
    }

    private string GetValidCourse()
    {
        string course;
        while (true)
        {
            course = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(course) || !Regex.IsMatch(course, @"^[A-Za-z]+$"))
                Console.WriteLine("Invalid Course! Only letters allowed.");
            else
                break;
        }
        return course;
    }

    private int GetValidYearLevel()
    {
        int yearLevel;
        while (!int.TryParse(Console.ReadLine(), out yearLevel) || yearLevel <= 0)
        {
            Console.WriteLine("Invalid Year Level! Please enter a positive integer.");
        }
        return yearLevel;
    }

    private float GetValidGPA()
    {
        float gpa;
        while (!float.TryParse(Console.ReadLine(), out gpa) || gpa < 0.0f || gpa > 5.0f)
        {
            Console.WriteLine("Invalid GPA! Please enter a number between 0.0 and 5.0.");
        }
        return gpa;
    }

    public void PrintStudentInfo(Student student)
    {
        Console.WriteLine($"ID: {student.Id}");
        Console.WriteLine($"Name: {student.Name}");
        Console.WriteLine($"Course: {student.Course}");
        Console.WriteLine($"Year Level: {student.YearLevel}");
        Console.WriteLine($"GPA: {student.GPA:F2}"); // Format GPA to 2 decimal places
    }
}