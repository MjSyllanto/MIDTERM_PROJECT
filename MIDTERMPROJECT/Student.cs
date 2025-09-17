public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Course { get; set; }
    public int YearLevel { get; set; }
    public float GPA { get; set; }

    public Student(int id, string name, string course, int yearLevel, float gpa)
    {
        Id = id;
        Name = name;
        Course = course;
        YearLevel = yearLevel;
        GPA = gpa;
    }
}
