using Swashbuckle.AspNetCore.Annotations;
using AirlineTicketSystem.Api.Dtos.InvoiceItems;
using AirlineTicketSystem.Application.UseCases.InvoiceItem;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineTicketSystem.Api.Controllers;

[ApiController]
[Route("api/items-factura")]
[SwaggerTag("Items de Factura")]
public sealed class InvoiceItemsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public InvoiceItemsController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet, SwaggerOperation(Summary = "Obtener lista de items-factura")]
    [ProducesResponseType(typeof(IReadOnlyList<InvoiceItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<InvoiceItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await _sender.Send(new GetInvoiceItemsQuery(), cancellationToken);

        return Ok(_mapper.Map<IReadOnlyList<InvoiceItemDto>>(entities));
    }

    [HttpGet("{id:guid}"), SwaggerOperation(Summary = "Obtener items-factura por ID")]
    [ProducesResponseType(typeof(InvoiceItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceItemDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await _sender.Send(new GetInvoiceItemByIdQuery(id), cancellationToken);

        return Ok(_mapper.Map<InvoiceItemDto>(entity));
    }

    [HttpPost, SwaggerOperation(Summary = "Crear nuevo registro en items-factura")]
    [ProducesResponseType(typeof(InvoiceItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InvoiceItemDto>> Create(CreateInvoiceItemRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(new CreateInvoiceItemCommand(request.InvoiceId, request.InvoiceItemTypeId, request.Description, request.Amount, request.Currency), cancellationToken);
        var entity = await _sender.Send(new GetInvoiceItemByIdQuery(id), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, _mapper.Map<InvoiceItemDto>(entity));
    }

    [HttpPut("{id:guid}"), SwaggerOperation(Summary = "Actualizar registro en items-factura")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateInvoiceItemRequest request, CancellationToken cancellationToken)
    {
        await _sender.Send(new UpdateInvoiceItemCommand(id, request.InvoiceId, request.InvoiceItemTypeId, request.Description, request.Amount, request.Currency, request.IsActive), cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}"), SwaggerOperation(Summary = "Eliminar registro en items-factura")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteInvoiceItemCommand(id), cancellationToken);

        return NoContent();
    }
}


