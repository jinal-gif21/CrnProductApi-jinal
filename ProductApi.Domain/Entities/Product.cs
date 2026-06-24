using Elmah.ContentSyndication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRNProductApi.Domain.Entities
{
    public class Product
    {
        public int Id { get; private set; }

        public string ProductName { get; private set; } = string.Empty;

        public string CreatedBy { get; private set; } = string.Empty;

        public DateTime CreatedOn { get; private set; }

        public string? ModifiedBy { get; private set; }

        public DateTime? ModifiedOn { get; private set; }

        public ICollection<Item> Items { get; set; } = new List<Item>();

        private Product() { }

        public Product(string productName, string createdBy)
        {
            ProductName = productName;
            CreatedBy = createdBy;
            CreatedOn = DateTime.UtcNow;
        }

        public void Update(string productName, string modifiedBy)
        {
            ProductName = productName;
            ModifiedBy = modifiedBy;
            ModifiedOn = DateTime.UtcNow;
        }
        public void AddItem(int quantity)
        {
            Items.Add(new Item
            {
                Quantity = quantity
            });
        }
    }
}
