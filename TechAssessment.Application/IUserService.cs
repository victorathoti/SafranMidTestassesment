namespace TechAssessment.Application;
public interface IUserService
{
    Task<List<UserDto>> GetUsersAsync(int page, int pageSize);
    Task SeedDataAsync();
}
