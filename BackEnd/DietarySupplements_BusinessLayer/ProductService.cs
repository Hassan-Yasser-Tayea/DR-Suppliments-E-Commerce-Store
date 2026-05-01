using System;
using System.Collections.Generic;
using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_BLL
{
    public class ProductService
    {
        private readonly ProductData _productData;

        public ProductService(string ConnectionString)
        {
            _productData = new ProductData(ConnectionString);
        }

        public List<ProductDTO> GetAllProducts()
        {
            try
            {
                return _productData.GetAllProducts();
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public List<ProductDTO> GetProductsByCategory(int categoryId)
        {
            try
            {
                return _productData.GetProductsByCategory(categoryId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public ProductDTO GetProductByID(int productId)
        {
            try
            {
                return _productData.GetProductByID(productId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public bool UpdateProduct(int productId, string productName, decimal price, int stockQuantity, string description, string ImageURL)
        {
            try
            {
                return _productData.UpdateProduct(productId, productName, price, stockQuantity, description, ImageURL);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public bool DeleteProduct(int productId)
        {
            try
            {
                return _productData.DeleteProduct(productId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }
}
