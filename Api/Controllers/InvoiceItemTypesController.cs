using Swashbuckle.AspNetCore.Annotations;
using AirlineTicketSystem.Api.Dtos.InvoiceItemTypes;
using AirlineTicketSystem.Application.UseCases.InvoiceItemType;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/tipos-item-factura")]
[SwaggerTag("Tipos de Item de Factura")]
public sealed class InvoiceItemTypesController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public InvoiceItemTypesController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet, SwaggerOperation(Summary = "Obtener lista de tipos-item-factura")]
    [ProducesResponseType(typeof(IReadOnlyList<InvoiceItemTypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<InvoiceItemTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await _sender.Send(new GetInvoiceItemTypesQuery(), cancellationToken);

        return Ok(_mapper.Map<IReadOnlyList<InvoiceItemTypeDto>>(entities));
    }

    [HttpGet("{id:guid}"), SwaggerOperation(Summary = "Obtener tipos-item-factura por ID")]
    [ProducesResponseType(typeof(InvoiceItemTypeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceItemTypeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await _sender.Send(new GetInvoiceItemTypeByIdQuery(id), cancellationToken);

        return Ok(_mapper.Map<InvoiceItemTypeDto>(entity));
    }

    [HttpPost, SwaggerOperation(Summary = "Crear nuevo registro en tipos-item-factura")]
    [ProducesResponseType(typeof(InvoiceItemTypeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InvoiceItemTypeDto>> Create(CreateInvoiceItemTypeRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(new CreateInvoiceItemTypeCommand(request.Name), cancellationToken);
        var entity = await _sender.Send(new GetInvoiceItemTypeByIdQuery(id), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, _mapper.Map<InvoiceItemTypeDto>(entity));
    }

    [HttpPut("{id:guid}"), SwaggerOperation(Summary = "Actualizar registro en tipos-item-factura")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateInvoiceItemTypeRequest request, CancellationToken cancellationToken)
    {
        await _sender.Send(new UpdateInvoiceItemTypeCommand(id, request.Name, request.IsActive), cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}"), SwaggerOperation(Summary = "Eliminar registro en tipos-item-factura")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteInvoiceItemTypeCommand(id), cancellationToken);

        return NoContent();
    }
}


