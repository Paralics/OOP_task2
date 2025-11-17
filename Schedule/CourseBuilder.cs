namespace Schedule.Domain.Models;

using Schedule.Domain.Exceptions;

public class CourseBuilder
{
    public Person? Teacher { get; set; }
    public string? Description { get; set; }
    public string? Format { get; set; }
    public string? CourseName { get; set; }
    public List<Person> StartingStudents { get; set; } = [];
    public CourseBuilder() { }
    public Course Build()
    {
        if (Teacher is null || CourseName is null)
        {
            throw new CourseBuilderException();
        }

        var course = new Course(CourseName, Teacher, Format, Description);
        course.Enroll(StartingStudents);
        return course;
    }
}
