using Microsoft.AspNetCore.Mvc;
using ProductsPublisher.Application.Publish;

namespace ProductsPublisher.Api.Controllers;

[ApiController]
[Route("api/publish")]
public class PublishController : ControllerBase
{
    private readonly IPublishProductsUseCase _useCase;

    public PublishController(IPublishProductsUseCase useCase)
    {
        _useCase = useCase;
    }

    [HttpPost("products")]
    public async Task<ActionResult<PublishSummary>> Publish(CancellationToken ct)
    {
        var result = await _useCase.ExecuteAsync(ct);
        return Ok(result);
    }

    [HttpGet("health")]
    public ActionResult Health() => Ok("I'm healthy");
}
