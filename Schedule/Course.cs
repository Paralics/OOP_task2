namespace Schedule.Domain.Models;

using Schedule.Domain.Exceptions;


public class Course
{
    private static List<Course?> _allCourses = new List<Course?>();
    public HashSet<Person> Students = [];
    public readonly Person Teacher;
    public readonly string CourseName;
    public string? Description;
    public string? Format;
    public Course(string courseName, Person teacher, string? format = null, string? description = null)
    {
        Teacher = teacher;
        CourseName = courseName;
        Format = format;
        Description = description;
        var id = _allCourses.FindIndex(item => item is null);
        if (id == -1)
        {
            _allCourses.Add(this);
        }
        else
        {
            _allCourses[id] = this;
        }
    }
    public void Enroll(Person student)
    {
        Students.Add(student);
    }
    public void Enroll(List<Person> students)
    {
        foreach (var student in students)
        {
            Students.Add(student);
        }
    }
    public void Expel(Person student)
    {
        Students.Remove(student);
    }
    public void Expel(List<Person> students)
    {
        foreach (var student in students)
        {
            Students.Remove(student);
        }
    }
    public void ShowCourse()
    {
        Console.WriteLine("=======================================");
        Console.WriteLine($"{_allCourses.IndexOf(this)}) {CourseName}, {Format}");
        Console.Write($"Taught by ");
        Teacher.ShowInfo();
        if (Description is not null)
        {
            Console.WriteLine("---------------------------------------");
            Console.WriteLine(Description);
        }
    }
    public void ShowStudents()
    {
        foreach (var person in Students)
        {
            person.ShowInfo();
        }
    }
    public static Course FindById(int id)
    {
        if (id >= 0 && id < _allCourses.Count && _allCourses[id] is not null)
        {
            return _allCourses[id];
        }
        else
        {
            throw new CourseIdException(id);
        }
    }
    public void Delete()
    {
        _allCourses[_allCourses.IndexOf(this)] = null;
    }
    public static List<Course> GetCoursesByTeacher(Person teacher)
    {
        var fitting_courses = from c in _allCourses
                              where c.Teacher == teacher
                              select c;
        return fitting_courses.ToList<Course>();
    }
    public static List<Course> GetCoursesByStudent(Person student)
    {
        var fitting_courses = from c in _allCourses
                              where c.Students.Contains(student)
                              select c;
        return fitting_courses.ToList<Course>();
    }
    public static void ShowAll()
    {
        foreach (var course in _allCourses)
        {
            course.ShowCourse();
        }
    }
    public static void ShowAll(List<Course> courses)
    {
        foreach (var course in courses)
        {
            course.ShowCourse();
        }
    }

    public static void Vipe()
    {
        _allCourses = [];
    }

}
