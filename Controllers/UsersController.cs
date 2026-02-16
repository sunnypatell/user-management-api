using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(UserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// GET /api/users - retrieves all users with optional filtering and pagination.
        /// Query params: role, search, page, pageSize
        /// </summary>
        [HttpGet]
        public IActionResult GetAll(
            [FromQuery] string? role = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            // Validate pagination parameters
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var (users, totalCount) = _userService.GetAll(role, search, page, pageSize);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            _logger.LogInformation("Retrieved {Count} users (page {Page}/{TotalPages})", users.Count, page, totalPages);

            return Ok(new
            {
                success = true,
                message = $"Retrieved {users.Count} of {totalCount} users.",
                data = users,
                pagination = new
                {
                    currentPage = page,
                    pageSize,
                    totalCount,
                    totalPages,
                    hasNext = page < totalPages,
                    hasPrevious = page > 1
                }
            });
        }

        /// <summary>
        /// GET /api/users/{id} - retrieves a single user by ID.
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<User>.Fail("Invalid user ID. ID must be a positive integer."));
            }

            var user = _userService.GetById(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found", id);
                return NotFound(ApiResponse<User>.Fail($"User with ID {id} not found."));
            }

            return Ok(ApiResponse<User>.Ok(user, $"User '{user.Name}' retrieved successfully."));
        }

        /// <summary>
        /// POST /api/users - creates a new user.
        /// Requires X-Api-Key header. Validates input and checks for duplicate emails.
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] UserDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                _logger.LogWarning("Validation failed for user creation: {Errors}", string.Join(", ", errors));
                return BadRequest(ApiResponse<User>.Fail("Validation failed.", errors));
            }

            var (user, error) = _userService.Create(dto);
            if (user == null)
            {
                _logger.LogWarning("User creation failed: {Error}", error);
                return Conflict(ApiResponse<User>.Fail(error!));
            }

            _logger.LogInformation("Created user '{Name}' with ID {Id}", user.Name, user.Id);
            return CreatedAtAction(nameof(GetById), new { id = user.Id },
                ApiResponse<User>.Ok(user, $"User '{user.Name}' created successfully."));
        }

        /// <summary>
        /// PUT /api/users/{id} - updates an existing user.
        /// Requires X-Api-Key header. Validates input and checks for duplicate emails.
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UserDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<User>.Fail("Invalid user ID. ID must be a positive integer."));
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<User>.Fail("Validation failed.", errors));
            }

            var (user, error) = _userService.Update(id, dto);
            if (user == null)
            {
                if (error!.Contains("not found"))
                {
                    return NotFound(ApiResponse<User>.Fail(error));
                }
                return Conflict(ApiResponse<User>.Fail(error));
            }

            _logger.LogInformation("Updated user '{Name}' (ID: {Id})", user.Name, user.Id);
            return Ok(ApiResponse<User>.Ok(user, $"User '{user.Name}' updated successfully."));
        }

        /// <summary>
        /// DELETE /api/users/{id} - soft-deletes a user by ID.
        /// Requires X-Api-Key header.
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.Fail("Invalid user ID. ID must be a positive integer."));
            }

            var (success, error) = _userService.Delete(id);
            if (!success)
            {
                _logger.LogWarning("User deletion failed: {Error}", error);
                return NotFound(ApiResponse<object>.Fail(error!));
            }

            _logger.LogInformation("Deleted user with ID {Id}", id);
            return Ok(ApiResponse<object>.Ok(new { id }, $"User with ID {id} deleted successfully."));
        }
    }
}
