
using UserManagementApi.Models;
using UserManagementApi.Models.Dtos;

namespace UserManagementApi.Services;

public interface IUsersRepository
{
    IEnumerable<User> ListUsers();
    User? GetUser(Guid id);
    User CreateUser(User user);
    User? UpdateUser(Guid id, UpdateUserDto updates);
    bool DeleteUser(Guid id);
}

public class UsersRepository : IUsersRepository
{
    // In-memory store for demo
    private readonly Dictionary<Guid, User> _users = new();

    public IEnumerable<User> ListUsers() => _users.Values.OrderBy(u => u.CreatedAt);

    public User? GetUser(Guid id) => _users.TryGetValue(id, out var user) ? user : null;

    public User CreateUser(User user)
    {
        _users[user.Id] = user;
        return user;
    }

    public User? UpdateUser(Guid id, UpdateUserDto updates)
    {
        if (!_users.TryGetValue(id, out var existing))
            return null;

        // Require at least one field (defensive check if DTO validation was bypassed)
        if (updates.Name is null && updates.Email is null && updates.Role is null)
            return existing; // or return null / throw; keeping gentle for demo

        if (updates.Name is not null) existing.Name = updates.Name;
        if (updates.Email is not null) existing.Email = updates.Email;
        if (updates.Role is not null) existing.Role = updates.Role;
        existing.UpdatedAt = DateTime.UtcNow;

        _users[id] = existing;
        return existing;
    }

    public bool DeleteUser(Guid id) => _users.Remove(id);
}
