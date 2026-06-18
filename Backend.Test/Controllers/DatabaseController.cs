using Backend.Test.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Test.Controllers;

[ApiController]
[Route("api/database")]
public sealed class DatabaseController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet("health")]
    public async Task<ActionResult<object>> Health(CancellationToken cancellationToken)
    {
        var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);

        return Ok(new
        {
            database = dbContext.Database.GetDbConnection().Database,
            canConnect
        });
    }
}
