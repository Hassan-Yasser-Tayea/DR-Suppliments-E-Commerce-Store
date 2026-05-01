using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRSupplements_DAL.DTOs {
    public class WishListItemDTO {
        public int WishListID { get; set; }
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
