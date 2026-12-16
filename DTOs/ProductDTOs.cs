using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record ProductDTOResponse(int productId, string productName, decimal price, int categoryId, int qantity, string description, string imageName);
}
