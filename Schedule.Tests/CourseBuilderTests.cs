namespace Schedule.Tests;

using Schedule.Domain.Models;
using Schedule.Domain.Exceptions;

public class CourseBuilderTests
{
    [Fact]
    public void NamelessBuilder()
    {
        var coursebuilder = new CourseBuilder();
        coursebuilder.Teacher = new Person("Margaret Teacher");
        Assert.Throws<CourseBuilderException>(() => coursebuilder.Build());
        Person.Vipe();
        Course.Vipe();
    }

    [Fact]
    public void TeacherlessBuilder()
    {
        var coursebuilder = new CourseBuilder();
        coursebuilder.CourseName = "Asstrophysics";
        Assert.Throws<CourseBuilderException>(() => coursebuilder.Build());
        Person.Vipe();
        Course.Vipe();
    }

    [Fact]
    public void CorrectPropperties()
    {
        var teacher = new Person("Teacher", "teacher");
        var student = new Person("Student");
        var builder = new CourseBuilder
        {
            Teacher = teacher,
            CourseName = "Math",
            Format = "lecture",
            Description = "Mathematics course"
        };
        builder.StartingStudents.Add(student);
        var course = builder.Build();

        Assert.Equal("Math", course.CourseName);
        Assert.Equal(teacher, course.Teacher);
        Assert.Equal("lecture", course.Format);
        Assert.Equal("Mathematics course", course.Description);
        Assert.Contains(student, course.Students);

        Person.Vipe();
        Course.Vipe();
    }
}
