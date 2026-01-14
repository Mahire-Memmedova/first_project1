namespace Ncapsulation.Modes;

public class Person
{
    private string _name { get; set; }

    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            if(value.Length>2)
                {
                _name = value;
                return;
                }
            Console.WriteLine("yalnisdir");
        }
    }
    public string Surname { get; set; }
    private int _age { get; set; }

    public int Age
    {
        get
        {
            return _age;
        }
        set
        {
            if(value>16)
                {
                _age = value;
                return;
                }
            Console.WriteLine("yalnisdir");
        }
    }
    public int BirthYear { get; set; }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    public string GetName()
    {
        return _name;
    }
    public void SetName(string name)
    {
        if(name.Length>2)
        {
            _name = name;
            return;
        }
        Console.WriteLine($"{name} is not a valid name");
    }
    
    public int GetAge()
    {
        return _age;
    }
    public void SetAge(int age)
    {
        if (age>16)
        {
            _age = age;
            return;
        }
        Console.WriteLine("yasiniz kicikdir");
    }
}