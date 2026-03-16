using UM.DAL.DTOs.Requests;
using UM.DAL.DTOs.Responses;

namespace UM.BLL.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for user-related business logic operations.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Creates a new user asynchronously.
        /// </summary>
        /// <param name="dto">The data transfer object containing new user details.</param>
        /// <returns>A <see cref="UserResponseDto"/> representing the created user.</returns>
        Task<UserResponseDto> CreateUserAsync(UserCreateDto dto);

        /// <summary>
        /// Retrieves all users asynchronously.
        /// </summary>
        /// <returns>A collection of <see cref="UserResponseDto"/>.</returns>
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();

        /// <summary>
        /// Retrieves a specific user by their unique identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the user.</param>
        /// <returns>A <see cref="UserResponseDto"/> if found; otherwise, null.</returns>
        Task<UserResponseDto?> GetUserByIdAsync(Guid id);

        /// <summary>
        /// Updates an existing user's information asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the user to update.</param>
        /// <param name="dto">The data transfer object containing updated details.</param>
        /// <returns>True if the update was successful; False if the user was not found.</returns>
        Task<bool> UpdateUserAsync(Guid id, UserUpdateDto dto);

        /// <summary>
        /// Deletes a user by their unique identifier asynchronously.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete.</param>
        /// <returns>True if the deletion was successful; False if the user was not found.</returns>
        Task<bool> DeleteUserAsync(Guid id);
    }
}