using ProductManagementSystem.Models;
using ProductManagementSystem.Repositories.Interfaces;
using ProductManagementSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductManagementSystem.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task CreateProductAsync(Product product)
        {
            if (product.Stock < 0)
                throw new ArgumentException("Stock không thể âm.");
            await _productRepository.AddAsync(product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            var existing = await _productRepository.GetByIdAsync(product.Id);
            if (existing == null)
                throw new KeyNotFoundException("Sản phẩm không tồn tại.");

            // ✅ Chỉ gán giá trị rồi gọi Update
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Type = product.Type;
            existing.Description = product.Description;

            await _productRepository.UpdateAsync(existing);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _productRepository.DeleteAsync(id);
        }

        public async Task<PagedResult<Product>> GetPagedProductsAsync(string searchString, int pageNumber, int pageSize)
        {
            var allProducts = await _productRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                allProducts = allProducts
                    .Where(p => p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            int totalProducts = allProducts.Count();
            int totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);
            var items = allProducts
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Product>
            {
                Items = items,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                SearchString = searchString
            };
        }
    }
}
