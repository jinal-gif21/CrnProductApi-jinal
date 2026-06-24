using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRNProductApi.Application.DTOs
{
    public class UpdateProductRequest
    {
        public string ProductName { get; set; } = string.Empty;
        public List<UpdateItemRequest> Items { get; set; } = new();
    }
    public class UpdateItemRequest
    {
        public int Id { get; set; }

        public int Quantity { get; set; }
    }
}
