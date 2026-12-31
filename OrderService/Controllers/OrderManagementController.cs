using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Services;

namespace OrderService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderManagementController : ControllerBase
{
    private readonly IOrderManagementService _orderManagementService;

    public OrderManagementController(IOrderManagementService orderManagementService)
    {
        _orderManagementService = orderManagementService;
    }

    [HttpPost("")]
    public async Task<IActionResult> CreateOrder(OrderRequestDTO orderRequest, CancellationToken ct)
    {   
        try
        {
            var result = await _orderManagementService.CreateOrder(
                orderRequest.model,
                orderRequest.amount,
                ct);

            return Accepted(result);
        }
        catch (Confluent.Kafka.KafkaException e)
        {
            return Problem(
                title: "Order submission failed",
                detail: "Kafka publishing failed or is uncertain",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }   
        
    }

}

