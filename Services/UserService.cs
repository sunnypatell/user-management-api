using UserManagementApi.Models;

namespace UserManagementApi.Services
{
    /// <summary>
    /// In-memory user management service with CRUD operations,
    /// duplicate email detection, and pagination support.
    /// </summary>
    public class UserService
    {
        private readonly List<User> _users = new();
        private int _nextId = 1;

        public UserService()
        {
            SeedData();
        }

        private void SeedData()
        {
            _users.AddRange(new[]
            {
                new User { Id = _nextId++, Name = "Alice Johnson", Email = "alice@example.com", Role = "Admin", CreatedAt = DateTime.UtcNow.AddDays(-30) },
                new User { Id = _nextId++, Name = "Bob Smith", Email = "bob@example.com", Role = "User", CreatedAt = DateTime.UtcNow.AddDays(-20) },
                new User { Id = _nextId++, Name = "Carol Davis", Email = "carol@example.com", Role = "Manager", CreatedAt = DateTime.UtcNow.AddDays(-10) },
                new User { Id = _nextId++, Name = "Dan Wilson", Email = "dan@example.com", Role = "User", CreatedAt = DateTime.UtcNow.AddDays(-5) },
                new User { Id = _nextId++, Name = "Eve Martinez", Email = "eve@example.com", Role = "User", CreatedAt = DateTime.UtcNow.AddDays(-1) }
            });
        }

        // GET all users with optional filtering and pagination
        public (List<User> Users, int TotalCount) GetAll(string? role = null, string? search = null, int page = 1, int pageSize = 10)
        {
            IEnumerable<User> query = _users.Where(u => u.IsActive);

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u =>
                    u.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var totalCount = query.Count();
            var users = query
                .OrderBy(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (users, totalCount);
        }

        // GET single user by ID
        public User? GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id && u.IsActive);
        }

        // POST create new user
        public (User? User, string? Error) Create(UserDto dto)
        {
            // Check for duplicate email
            if (_users.Any(u => u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase) && u.IsActive))
            {
                return (null, $"A user with email '{dto.Email}' already exists.");
            }

            var user = new User
            {
                Id = _nextId++,
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                Role = dto.Role,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _users.Add(user);
            return (user, null);
        }

        // PUT update existing user
        public (User? User, string? Error) Update(int id, UserDto dto)
        {
            var user = GetById(id);
            if (user == null)
            {
                return (null, $"User with ID {id} not found.");
            }

            // Check for duplicate email (excluding self)
            if (_users.Any(u => u.Id != id && u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase) && u.IsActive))
            {
                return (null, $"A different user with email '{dto.Email}' already exists.");
            }

            user.Name = dto.Name.Trim();
            user.Email = dto.Email.Trim().ToLowerInvariant();
            user.Role = dto.Role;

            return (user, null);
        }

        // DELETE user (soft delete)
        public (bool Success, string? Error) Delete(int id)
        {
            var user = GetById(id);
            if (user == null)
            {
                return (false, $"User with ID {id} not found.");
            }

            user.IsActive = false;
            return (true, null);
        }
    }
}
