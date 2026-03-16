using Microsoft.EntityFrameworkCore;
using UM.BLL.Services.Interfaces;
using UM.DAL.DTOs.Requests;
using UM.DAL.DTOs.Responses;
using UM.DAL.Helpers;
using UM.DAL.Models;
using UM.DAL.Repositories.Interfaces;

namespace UM.BLL.Services
{
    /// <summary>
    /// Provides implementation for user-related business logic and operations.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="userRepository">The repository used for user data access.</param>
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Creates a new user with a hashed password after validating that the email is unique.
        /// </summary>
        /// <param name="dto">The data transfer object containing new user details.</param>
        /// <returns>A <see cref="UserResponseDto"/> representing the created user.</returns>
        /// <exception cref="Exception">Thrown when the provided email already exists in the system.</exception>
        public async Task<UserResponseDto> CreateUserAsync(UserCreateDto dto)
        {
            if (await _userRepository.IsEmailExistAsync(dto.Email))
                throw new Exception("Email already exists.");
            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                // Using helper to hash the password securely before saving
                Password = PasswordHelper.HashPassword(dto.Password)
            };
            await _userRepository.CreateAsync(user);
            await _userRepository.SaveChangesAsync();
            return MapToResponse(user);
        }

        /// <summary>
        /// Retrieves a list of all users currently in the system.
        /// </summary>
        /// <returns>An asynchronous stream of <see cref="UserResponseDto"/> objects.</returns>
        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.FindAll(trackChanges: false).ToListAsync();
            return users.Select(MapToResponse);
        }

        /// <summary>
        /// Retrieves specific user details based on their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the user.</param>
        /// <returns>A <see cref="UserResponseDto"/> if found; otherwise, null.</returns>
        public async Task<UserResponseDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : MapToResponse(user);
        }

        /// <summary>
        /// Updates the profile information of an existing user.
        /// </summary>
        /// <param name="id">The unique identifier of the user to update.</param>
        /// <param name="dto">The object containing updated user information.</param>
        /// <returns>True if the update was successful; False if the user was not found.</returns>
        public async Task<bool> UpdateUserAsync(Guid id, UserUpdateDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;
            user.FullName = dto.FullName;
            // Assumes your base entity has this property
            user.UpdatedAt = DateTimeOffset.UtcNow; 
            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Permanently removes a user from the system based on their identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete.</param>
        /// <returns>True if the deletion was successful; False if the user was not found.</returns>
        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;
            await _userRepository.DeleteAsync(user);
            await _userRepository.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Helper method to map a <see cref="User"/> entity to a <see cref="UserResponseDto"/>.
        /// </summary>
        /// <param name="user">The user entity from the database.</param>
        /// <returns>A sanitized DTO safe for API responses.</returns>
        private UserResponseDto MapToResponse(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                // Assumes your base entity uses CreatedAt
                CreatedAt = user.CreatedAt
            };
        }
    }
}