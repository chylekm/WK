using WK.Application.Dtos; 
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WK.Application.Commands.Employee.CreateEmployeeCommand;
using WK.Application.Commands.Employee.UpdateEmployeeCommand; 

namespace WK.API.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeeController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeController(IMediator mediator)
    {
        _mediator = mediator;
    }
 
    [HttpPost]
    public async Task Create([FromBody] CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        Ok(result);
    }
    
    [HttpPut]
    public async Task Update([FromBody] UpdateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        Ok(result);
    }
}