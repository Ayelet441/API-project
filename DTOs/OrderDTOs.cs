using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderDTORequest(int UserId, decimal totalPrice, DateOnly date, List<OrderItemDTO> orderItems);

    public record OrderDTOResponse(int OrderId, int UserId, decimal totalPrice, DateOnly date, List<OrderItemDTO> orderItems);
}
