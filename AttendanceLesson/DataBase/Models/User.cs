using System.Reflection;
using AttendanceLesson.DTO;

namespace AttendanceLesson.DataBase.Models;

public class User
{
    public int Id { get; private set; }
    private string _name = string.Empty;
    private string _passwordHash = string.Empty;
    private int _roleId;
    private int? _groupId;
    public string Name
    {
        get => _name;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("name must not be empty");
            _name = value;
        }
    }
    public int RoleId
    {
        get => _roleId;
        private set
        {
            if (value < 0)
                throw new ArgumentException("roleId must be greater than 0");
            _roleId = value;
        }
    }
    public Role? Role { get; private set; } = null!;
    public string PasswordHash
    {
        get => _passwordHash;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("passwordHash must not be empty");
            _passwordHash = value;
        }
    }
    public int? GroupId
    {
        get => _groupId;
        private set
        {
            if (value < 0)
                throw new ArgumentException("groupId must be greater than 0");
            _groupId = value;
        }
    }
    public Group? Group { get; private set; } = null!;
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpires { get; private set; }
    public bool IsArchive { get; private set; }
    public DateTime? ArchivedAt { get; private set; } = null!;
    private User() { }

    public User(string name, int roleId, string passwordHash, int? groupId = null)
    {
        Name = name;
        RoleId = roleId;
        PasswordHash = passwordHash;
        GroupId = groupId;
    }

    public void SetGroup(int groupId) => GroupId = groupId;

    public void Archived()
    {
        if (IsArchive) throw new InvalidOperationException("entity already archived");
        IsArchive = true;
        ArchivedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);
    }

    public void ChangePassword(string oldPasswordHash, string newPasswordHash)
    {
        if (PasswordHash != oldPasswordHash) throw new InvalidOperationException("old password incorrent");
        PasswordHash = newPasswordHash;
    }

    public void UpdateRefreshInfo(string refreshToken, DateTime expires)
    {
        RefreshToken = refreshToken;
        RefreshTokenExpires = expires;
    }

    public void RevokeRefresh()
    {
        RefreshToken = null;
        RefreshTokenExpires = null;
    }

    public void UnArchived()
    {
        if (!IsArchive) throw new InvalidOperationException("entity already unarchived");
        IsArchive = false;
        ArchivedAt = null;
    }

    public void SetFields(UpdateUser dto)
    {
        var updateGroup = typeof(User).GetProperties();
        foreach (var p in updateGroup)
        {
            var dtoProp = typeof(UpdateUser).GetProperty(p.Name);
            if (dtoProp == null) continue;
            var dtoValue = dtoProp.GetValue(dto);
            if (dtoValue == null) continue;
            p.SetValue(this, dtoValue, BindingFlags.SetProperty | BindingFlags.NonPublic | BindingFlags.Instance, null, null, null);

        }
    }
}