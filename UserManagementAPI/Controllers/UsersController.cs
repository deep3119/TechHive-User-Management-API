using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john@example.com" }
        };
        private static int _nextId = 2;

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            return await Task.FromResult(Ok(_users));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return await Task.FromResult(Ok(user));
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            user.Id = _nextId++;
            _users.Add(user);
            return await Task.FromResult(CreatedAtAction(nameof(GetUser), new { id = user.Id }, user));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existingUser = _users.FirstOrDefault(u => u.Id == id);
            if (existingUser == null) return NotFound();
            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            return await Task.FromResult(NoContent());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            _users.Remove(user);
            return await Task.FromResult(NoContent());
        }
    }
}