
using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;
using UserManagementApi.Models.Dtos;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUsersRepository _repo;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUsersRepository repo, ILogger<UsersController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    // GET /api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(_repo.ListUsers());
    }

    // GET /api/users/{id}
    [HttpGet("{id:guid}")]
    public ActionResult<User> GetById(Guid id)
    {
        var user = _repo.GetUser(id);
        if (user is null) return NotFound(new { error = "User not found" });
        return Ok(user);
    }

    // POST /api/users
    [HttpPost]
    public ActionResult<User> Create([FromBody] CreateUserDto input)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var created = _repo.CreateUser(new User
        {
            Id = Guid.NewGuid(),
            Name = input.Name!,
            Email = input.Email!,
            Role = input.Role ?? "user",
            CreatedAt = DateTime.UtcNow
        });

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/users/{id}
    [HttpPut("{id:guid}")]
    public ActionResult<User> Update(Guid id, [FromBody] UpdateUserDto input)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var updated = _repo.UpdateUser(id, input);
        if (updated is null) return NotFound(new { error = "User not found" });

        return Ok(updated);
    }

    // DELETE /api/users/{id}
    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var ok = _repo.DeleteUser(id);
        if (!ok) return NotFound(new { error = "User not found" });
        return NoContent();
    }
}
