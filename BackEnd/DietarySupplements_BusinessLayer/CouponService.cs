using System;
using System.Collections.Generic;
using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_BLL
{
    public class CouponManagerService
    {
        private readonly CouponData _couponData;

        public CouponManagerService(string ConnectionString)
        {
            _couponData = new CouponData(ConnectionString);
        }

        public CouponDTO GetCouponByID(int couponID)
        {
            try
            {
             return _couponData.GetCouponByID(couponID);

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public int AddCoupon(CouponDTO coupon)
        {
            try
            {
              return _couponData.AddCoupon(coupon);

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public bool DeactivateCoupon(int couponID)
        {
            try
            {
               return _couponData.DeactivateCoupon(couponID);

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }
}
