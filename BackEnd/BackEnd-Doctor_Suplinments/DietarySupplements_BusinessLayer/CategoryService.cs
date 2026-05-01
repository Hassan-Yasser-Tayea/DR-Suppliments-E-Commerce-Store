using System.Collections.Generic;
using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_BLL
{
    public class CategoryManagerService
    {
        private readonly CategoryData _categoryData;

        public CategoryManagerService(string ConnectionString)
        {
            _categoryData = new CategoryData(ConnectionString);
        }

        public List<CategoryDTO> GetAllCategories()
        {
            try
            {
                 return _categoryData.GetAllCategories();

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }
}
