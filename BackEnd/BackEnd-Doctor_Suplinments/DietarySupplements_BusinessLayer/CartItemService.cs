using System;
using System.Data;
using System.Collections.Generic;
using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;
using DietarySupplements_DataAccessLayer.DTOs;

namespace DRSupplements_BLL
{
    public class CartItemService
    {
        private readonly CartDAL _cartDAL;
        public CartItemService(string ConnectionString) {
            _cartDAL = new CartDAL(ConnectionString);
        }
        public List<CartDTO> GetCartByUserID(int userId)
        {
            try
            {
                return _cartDAL.GetCartByUserID(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
        public DataTable GetCartItem(int productId, int cartId)
        {
            try
            {
                return _cartDAL.GetCartItem(productId, cartId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
        public DataTable GetAllCartItems(int cartId)
        {
            try
            {
                return _cartDAL.GetAllCartItems(cartId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
        public int AddCartItem(int cartId, int productId, int quantity)
        {
            try
            {
                return _cartDAL.AddCartItem(cartId, productId, quantity);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
        public bool RemoveCartItem(int cartItemId)
        {
            try
            {
                return _cartDAL.RemoveCartItem(cartItemId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
        public bool UpdateCartItem(int cartId, int productId, int quantity)
        {
            try
            {
                return _cartDAL.UpdateCartItem(cartId, productId, quantity);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }
}
