using CRNProductApi.Application.DTOs;
using CRNProductApi.Application.Repository;
using CRNProductApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRNProductApi.Application.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(
            IProductRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductResponse> CreateAsync(
            CreateProductRequest request)
        {
            var product = new Product(
                request.ProductName,
                "System");

            foreach (var item in request.Items)
            {
                product.Items.Add(new Item
                {
                    Quantity = item.Quantity
                });
            }

            await _repository.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();

            return new ProductResponse
            {
                Id = product.Id,
                ProductName = product.ProductName,
                CreatedOn = product.CreatedOn
            };
        }

        public async Task<IEnumerable<ProductResponse>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();

            return products.Select(x => new ProductResponse
            {
                Id = x.Id,
                ProductName = x.ProductName,
                CreatedOn = x.CreatedOn,

                 Items = x.Items.Select(item => new ItemResponse
                 {
                     Id = item.Id,
                     Quantity = item.Quantity
                 }).ToList()
            });
        }

        public async Task<ProductResponse?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return null;

            return new ProductResponse
            {
                Id = product.Id,
                ProductName = product.ProductName,
                CreatedOn = product.CreatedOn,

                Items = product.Items.Select(item => new ItemResponse
                {
                    Id = item.Id,
                    Quantity = item.Quantity
                }).ToList()

            };
        }

        public async Task UpdateAsync(
            int id,
            UpdateProductRequest request)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new KeyNotFoundException();

            product.Update(request.ProductName, "System");

            foreach (var itemRequest in request.Items)
            {
                var existingItem =
                    product.Items.FirstOrDefault(x => x.Id == itemRequest.Id);

                if (existingItem != null)
                {
                    existingItem.Quantity = itemRequest.Quantity;
                }
            }
            _repository.Update(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new KeyNotFoundException();

            _repository.Delete(product);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
