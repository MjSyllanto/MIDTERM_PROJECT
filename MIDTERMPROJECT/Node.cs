public class Node
{
    public Student Student { get; set; }
    public Node Next { get; set; }

    public Node(Student student)
    {
        Student = student;
        Next = null;
    }
}