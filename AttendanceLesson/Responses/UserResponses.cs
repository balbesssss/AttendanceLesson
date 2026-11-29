using System;

namespace AttendanceLesson.Responses;

public class UserResponses
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Group { get; set; }
    public required string Role { get; set; }
}
