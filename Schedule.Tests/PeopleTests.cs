namespace Schedule.Tests;

using Schedule.Domain.Models;

public class PeopleTests
{
    [Fact]
    public void PersonCreation()
    {
        var person = new Person("Ivan", "Arch bishop of Bhaal");
        Assert.Equal("Ivan", person.Name);
        Assert.Equal("Arch bishop of Bhaal", person.Title);
        Person.Vipe();
    }

    [Fact]
    public void UpdatingId()
    {
        var person1 = new Person("1");
        var person2 = new Person("2");

        person1.Delete();
        var person3 = new Person("3");
        Assert.Same(person3, Person.FindById(0));
        Assert.NotSame(person2, Person.FindById(0));
        Person.Vipe();
    }

    [Fact]
    public void FindById()
    {
        var person = new Person("Arseny", "Archbishop of Arch linux");
        Assert.Same(person, Person.FindById(0));
        Person.Vipe();
    }
}
