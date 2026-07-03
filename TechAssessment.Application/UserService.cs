
using Microsoft.EntityFrameworkCore;
using TechAssessment.Application;
using TechAssessment.Infrastructure;
public class UserService : IUserService
{
    private readonly AppDbContext context;

    public UserService(AppDbContext context)
    {
        this.context = context;
    }

    /*Review the following API and:
    ///Identify performance concerns.
    ///Determine whether it suffers from an N+1 problem.
    ///Explain the SQL likely generated.
    ///Optimize the query.
    ///Suggest database indexes.
    /// Measure and explain expected improvements.*/
    public async Task<List<UserDto>> GetUsersAsync(int page, int pageSize)
    {
        return await context.Users
            .Where(u => u.IsActive)
            .Select(u => new UserDto
            {
                Name = u.Name,
                TotalAmount = u.Orders.Sum(o => o.Amount)
            })
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task SeedDataAsync()
    {
        if (context.Users.Any()) return;

        var users = Enumerable.Range(1, 10000).Select(i => new User
        {
            Name = $"User{i}",
            IsActive = i % 2 == 0,
            Orders = Enumerable.Range(1, 5).Select(o => new Order
            {
                Amount = o * 100
            }).ToList()
        }).ToList();

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
    }
}
