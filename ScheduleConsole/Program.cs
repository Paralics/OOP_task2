using Schedule.Domain.Models;
using Schedule.Domain.Exceptions;

public class Program
{
    static void Main()
    {
        var teacher1 = new Person("Galina Petrovna Zhirkova", "Theology PhD");
        var teacher2 = new Person("Anton Sergeevich Selemenchuk", "Math anti-PhD");
        var teacher3 = new Person("Stepan Trofimovich Verchovenskiy", "Absolutely Nothing PhD");

        var student1 = new Person("Vovochka");
        var student2 = new Person("Kael'thas the Sunstrider");
        var student3 = new Person("Ivan Andreevich Maslov");
        var student4 = new Person("Wallace Wells");

        var course_builder = new CourseBuilder();
        course_builder.CourseName = "9 chapters of quantum cosmology";
        course_builder.Teacher = teacher2;
        course_builder.Description = "Prerequisites: Galois theory for dummies, Tensor calculus for dumdums, Lie algebras for catboys";
        course_builder.StartingStudents = [student3, student4];
        course_builder.Format = "In space";
        course_builder.Build();

        var course2_builder = new CourseBuilder();
        course2_builder.CourseName = "Homologies for pre-schoolers";
        course2_builder.Description = "Self-explanatory";
        course2_builder.Teacher = teacher2;
        course2_builder.StartingStudents = [student3, student4, student1];
        course2_builder.Build();

        var course3_builder = new CourseBuilder();
        course3_builder.CourseName = "Moscow conceptualism as the only  right way of life";
        course3_builder.Description = "Unfortunately in the inconceivably tremendously non-moscow conceptualistic world of today many students forget that it is indeed undoubtedly the most important thing in the world whereas anything that is remotely useful is actually worthless. As Varpholomeus the Ventriloquist once said, ``et loquiem sagrada prirum est, evoco sol invictus, voco castro judicum, o lonceratis et voco, et vici, es prae dae men``. Perhaps, his words have never been truer then in regards to modern IT students...";
        course3_builder.Format = "OFFLINE";
        course3_builder.Teacher = teacher1;
        course3_builder.Build();

        var course4_builder = new CourseBuilder();
        course4_builder.CourseName = "French 101";
        course4_builder.Teacher = teacher3;
        course4_builder.StartingStudents = [student1, student2];
        course4_builder.Build();

        while (true)
        {
            try
            {
                Console.Write(">>> ");
                string action = Console.ReadLine();
                switch (action.ToLower())
                {
                    case "people":
                        Person.ShowAll();
                        break;
                    case "courses":
                        Course.ShowAll();
                        break;
                    case "student courses":
                        Console.WriteLine("Insert student ID");
                        Console.Write(">>> ");
                        var id = int.Parse(Console.ReadLine());
                        Course.ShowAll(Course.GetCoursesByStudent(Person.FindById(id)));
                        break;
                    case "teacher courses":
                        Console.WriteLine("Insert teacher ID");
                        Console.Write(">>> ");
                        var teacher_id = int.Parse(Console.ReadLine());
                        Course.ShowAll(Course.GetCoursesByTeacher(Person.FindById(teacher_id)));
                        break;
                    case "add course":
                        var builder = new CourseBuilder();
                        Console.WriteLine("Insert course name");
                        Console.Write(">>> ");
                        builder.CourseName = Console.ReadLine();
                        Console.WriteLine("Insert teacher id");
                        Console.Write(">>> ");
                        builder.Teacher = Person.FindById(int.Parse(Console.ReadLine()));
                        Console.WriteLine("Specify format");
                        Console.Write(">>> ");
                        builder.Format = Console.ReadLine();
                        Console.WriteLine("Add description");
                        Console.Write(">>> ");
                        builder.Description = Console.ReadLine();
                        builder.Build();
                        Console.WriteLine("Build successful");
                        break;
                    case "enrol":
                        Console.WriteLine("Select course id");
                        Console.Write(">>> ");
                        var course_id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Select student id");
                        Console.Write(">>> ");
                        Course.FindById(course_id).Enroll(Person.FindById(int.Parse(Console.ReadLine())));
                        break;
                    case "add person":
                        Console.WriteLine("Insert name");
                        Console.Write(">>> ");
                        var name = Console.ReadLine();
                        Console.WriteLine("Add title");
                        Console.Write(">>> ");
                        string? title = Console.ReadLine();
                        if (title is null)
                        {
                            title = "student";
                        }
                        new Person(name, title);
                        break;
                    case "see person":
                        Console.WriteLine("Insert id");
                        Console.Write(">>> ");
                        var person_id = int.Parse(Console.ReadLine());
                        var person = Person.FindById(person_id);
                        person.ShowInfo();
                        break;
                    case "see course":
                        Console.WriteLine("Insert id");
                        var class_id = int.Parse(Console.ReadLine());
                        var course = Course.FindById(class_id);
                        course.ShowCourse();
                        break;
                    default:
                        Console.WriteLine("Unknown command. List of known commands:");
                        Console.WriteLine("add course, add person, courses, enrol, people, see course, see person, student courses, teacher courses");
                        break;
                }
            }
            catch (StudentIdException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (CourseIdException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (CourseBuilderException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
