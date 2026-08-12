using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product.API.DTOs.Requests
{
    public record CreateProductRequest(
    string Name,
    decimal Price,
    int Stock);
}
