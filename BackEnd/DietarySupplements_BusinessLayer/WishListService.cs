using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;
namespace DRSupplements_BLL {
    public class WishListService {
        private  readonly WishListData _wishListData;

        public WishListService(string ConnectionString)
        {
            _wishListData = new WishListData(ConnectionString);
        }

        public int AddProductToWishList(int userID, int productID)
        {
            try
            {
                return _wishListData.AddItem(userID, productID);

            }
            catch(Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public bool RemoveProductFromWishList(int userID, int productID)
        {
            try
            {
                return _wishListData.RemoveItem(userID, productID);

            }catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }


        public List<WishListItemDTO> GetWishListItemByID(int wishListID)
        {
             try
             {
                return _wishListData.GetWishListItem(wishListID);
             }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }   
}
