using AutoMapper;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;
using DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_hm_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IMapper _mapper)
        {
            this._orderService = orderService;
            this._mapper = _mapper;
        }

        // POST api/<OrdersController>
        [HttpPost]
        //The assignment asks all functions to use async/await: return Task<IActionResult> and await the service call
        public IActionResult Post([FromBody] OrderDTORequest orderDTORequest)
        {
            Order order = _mapper.Map<OrderDTORequest, Order>(orderDTORequest);
            OrderDTOResponse orderDTOResponse = this._mapper.Map<Order, OrderDTOResponse>(this._orderService.AddOrder(order));
            return CreatedAtAction(nameof(Get),new { id = orderDTOResponse.OrderId }, orderDTOResponse);
        }

        // GET api/<LoginController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            Order order = await _orderService.GetOrderById(id);
            if (order != null)
            {
                OrderDTOResponse orderDTOResponse = _mapper.Map<Order, OrderDTOResponse>(order);
                return Ok(orderDTOResponse);
            }
            return NotFound();
        }
    }
}
