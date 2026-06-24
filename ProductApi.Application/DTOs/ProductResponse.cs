using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRNProductApi.Application.DTOs
{
    public class ProductResponse
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public List<ItemResponse> Items { get; set; } = new();
    }
    public class ItemResponse
    {
        public int Id { get; set; }

        public int Quantity { get; set; }
    }
}
