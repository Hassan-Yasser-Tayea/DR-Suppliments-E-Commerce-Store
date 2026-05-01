using System;
using System.Collections.Generic;
using System.Data;
using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_BLL
{
    public class OrderManagerService
    {
        private readonly OrderData _orderData;

        public OrderManagerService(string ConnectionString)
        {
            _orderData = new OrderData(ConnectionString);
        }

        public List<OrderDTO> GetAllOrders()
        {
            try
            {
              return _orderData.GetAllOrders();
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public DataTable GetOrdersByUserID(int userID)
        {
            try
            {
              return _orderData.GetOrdersByUserID(userID);

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public OrderDTO GetOrderByID(int orderID)
        {
            try
            {
               return _orderData.GetOrderByID(orderID);

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public int AddOrder(int userID, int? couponID, int productID, int quantity)
        {
            try
            {
                return _orderData.AddOrder(userID, couponID, productID, quantity);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public bool DeleteOrder(int orderID)
        { 
            try
            {
                return _orderData.DeleteOrder(orderID);

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public bool UpdateOrderQuantity(int orderID, int productID, int quantity)
        {
            try
            {
                return _orderData.UpdateOrderQuantity(orderID, productID, quantity);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }
}
