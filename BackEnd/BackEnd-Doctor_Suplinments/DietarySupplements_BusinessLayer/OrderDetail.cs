using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;
using System;
using System.Collections.Generic;

namespace DRSupplements_BLL
{
    public class OrderDetailsService
    {
        private readonly OrderDetailsData _orderDetailsData;

        public OrderDetailsService(string ConnectionString)
        {
            _orderDetailsData = new OrderDetailsData(ConnectionString);
        }

        public List<OrderDetailDTO> GetOrderDetailsByOrderID(int orderID)
        {
            try
            {
                return _orderDetailsData.GetOrderDetailsByOrderID(orderID);
            }
            catch (Exception ex)
            {
                return new List<OrderDetailDTO>();
            }
        }
    }
}
