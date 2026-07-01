
using Microsoft.AspNetCore.Mvc;
using TechAssessment.Application;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService service;

    public UsersController(IUserService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
    {
        var result = await service.GetUsersAsync(page, pageSize);
        return Ok(result);
    }

    [HttpPost("seed")]
    public async Task<IActionResult> Seed()
    {
        await service.SeedDataAsync();
        return Ok("Seeded");
    }
}
