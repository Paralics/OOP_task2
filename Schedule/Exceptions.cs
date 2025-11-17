namespace Schedule.Domain.Exceptions;

public class StudentIdException : Exception
{
    public StudentIdException(int id) : base($"No student with such id: {id}") { }
}
public class CourseIdException : Exception
{
    public CourseIdException(int id) : base($"No course with such id: {id}") { }
}
public class CourseBuilderException : Exception
{
    public CourseBuilderException() : base("Course must have a name and a teacher") { }
}
