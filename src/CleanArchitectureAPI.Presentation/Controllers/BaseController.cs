namespace CleanArchitectureAPI.Presentation.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Base controller for all API controllers
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected readonly IMediator _mediator;
    protected readonly ILogger<BaseController> _logger;

    protected BaseController(IMediator mediator, ILogger<BaseController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
}
