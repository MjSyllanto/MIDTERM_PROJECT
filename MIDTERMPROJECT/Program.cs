using System;

class Program
{
    static void Main()
    {
        SinglyLinkedList list = new SinglyLinkedList();
        int choice;

        do
        {
            Console.Clear(); // ✅ Clears the screen before showing the menu again

            // Display menu
            Console.WriteLine("\nMAIN MENU");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Delete Student");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Display All Students");
            Console.WriteLine("5. Update Student");
            Console.WriteLine("6. Exit");

            // Validate menu choice input
            Console.Write("Enter choice (1-6): ");
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 6)
            {
                Console.WriteLine("Invalid choice! Please enter a number between 1 and 6.");
                Console.Write("Enter choice (1-6): ");
            }

            Console.Clear(); // ✅ Clears before running the chosen action

            // Execute based on menu choice
            switch (choice)
            {
                case 1:
                    list.AddStudent();
                    break;
                case 2:
                    list.DeleteStudent();
                    break;
                case 3:
                    list.SearchStudent();
                    break;
                case 4:
                    list.DisplayAllStudents();
                    break;
                case 5:
                    list.UpdateStudent();
                    break;
            }

            if (choice != 6)
            {
                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey(); // Wait for user input before clearing again
            }

        } while (choice != 6);

        Console.WriteLine("Exiting the program. Goodbye!");
    }
}