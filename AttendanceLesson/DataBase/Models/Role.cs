namespace AttendanceLesson.DataBase.Models;

public class Role
{
    public int Id { get; private set; }
    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        private set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("name of role must not be empty");
            _name = value;
        }
    }
    private Role() { }
    public Role(string name)
    {
        Name = name;
    }
    public void SetRole(string name)
    {
        Name = name;
    }
}