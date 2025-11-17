namespace Schedule.Domain.Models;

using Schedule.Domain.Exceptions;

public class Person
{
    public readonly string Name;
    public string Title { get; set; }
    private static List<Person?> _allPeople = new List<Person?>();

    public Person(string name, string title = "student")
    {
        Name = name;
        Title = title;

        var id = _allPeople.IndexOf(null);
        if (id == -1)
        {
            _allPeople.Add(this);
        }
        else
        {
            _allPeople[id] = this;
        }
    }
    public void ShowInfo()
    {
        Console.WriteLine($"{Name}, id: {_allPeople.IndexOf(this)}, title: {Title}");
    }
    public static void ShowAll()
    {
        foreach (var person in _allPeople)
        {
            person.ShowInfo();
        }
    }
    public void Delete()
    {
        _allPeople[_allPeople.IndexOf(this)] = null;
    }
    static public Person FindById(int id)
    {
        if (id >= 0 && id < _allPeople.Count && _allPeople[id] is not null)
        {
            return _allPeople[id];
        }
        else
        {
            throw new StudentIdException(id);
        }
    }
    public static void Vipe()
    {
        _allPeople = [];
    }


}
