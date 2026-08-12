using Product.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product.Domain.Entities
{
    public class ProductEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }

        private ProductEntity() {}

        public ProductEntity(string name, decimal price, int stock)
        {
            Validate(name, price, stock);

            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            Stock = stock;
        }


        public void Update(string name, decimal price, int stock)
        {
            Validate(name, price, stock);

            Name = name;
            Price = price;
            Stock = stock;
        }

        private static void Validate(
            string name,
            decimal price,
            int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException(
                    "Product name is required.");
            }

            if (price <= 0)
            {
                throw new DomainException(
                    "Product price must be greater than zero.");
            }

            if (stock < 0)
            {
                throw new DomainException(
                    "Product stock cannot be negative.");
            }
        }
    }
}
