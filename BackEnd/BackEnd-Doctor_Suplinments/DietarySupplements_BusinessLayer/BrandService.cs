using System;
using System.Collections.Generic;
using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_BLL
{
    public class BrandService
    {
        private readonly BrandData _brandData;
        public BrandService(string ConnectionString) {
            _brandData = new BrandData(ConnectionString);
        }
        public List<BrandItemDTO> GetAllBrands() {
            try
            {
                return _brandData.GetAllBrands();
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
        public BrandItemDTO GetBrandByID(int brandID)
        {
            try
            {
                return _brandData.GetBrandByID(brandID);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);

            }
        }
    }
}
