namespace Schedule.Tests;

using Schedule.Domain.Models;
using Schedule.Domain.Exceptions;

public class CourseTests
{
    [Fact]
    public void EnrollOne()
    {
        var builder = new CourseBuilder
        {
            Teacher = new Person("Margaret Teacher"),
            CourseName = "Vot eto class"
        };
        var course = builder.Build();
        var student = new Person("Ian");

        course.Enroll(student);

        Assert.Contains(student, course.Students);

        Person.Vipe();
        Course.Vipe();
    }

    [Fact]
    public void EnrollMany()
    {
        var builder = new CourseBuilder
        {
            Teacher = new Person("Margaret Teacher"),
            CourseName = "Vot eto class"
        };
        var course = builder.Build();
        var student1 = new Person("Ian");
        var student2 = new Person("IIan");
        var student3 = new Person("IIIan");
        var student4 = new Person("IVan");

        course.Enroll([student1, student2, student3, student4]);

        Assert.Contains(student1, course.Students);
        Assert.Contains(student2, course.Students);
        Assert.Contains(student3, course.Students);
        Assert.Contains(student4, course.Students);

        Person.Vipe();
        Course.Vipe();
    }

}
