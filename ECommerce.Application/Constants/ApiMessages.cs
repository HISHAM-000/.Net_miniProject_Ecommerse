using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Constants
{
    public class ApiMessages
    {
        // Product messages
        public const string ProductCreated = "Product created successfully";
        public const string ProductUpdated = "Product updated successfully";
        public const string ProductDeleted = "Product deleted successfully";
        public const string ProductFetched = "Product fetched successfully";
        public const string ProductsFetched = "Products fetched successfully";

        // Category messages
        public const string CategoryCreated = "Category created successfully";
        public const string CategoryUpdated = "Category updated successfully";
        public const string CategoryDeleted = "Category deleted successfully";
        public const string CategoryFetched = "Category fetched successfully";
        public const string CategoriesFetched = "Categories fetched successfully";

        //Cart messasges
        public const string AddedToCart = "Product added to cart";
        public const string CartItemUpdated = "Cart item updated successfully";
        public const string CartItemDeleted = "Cart item removed succesfully";
        public const string CartRetrieved = "Cart retrieved successfully";

        // Wishlist messages
        public const string WishlistFetched = "Wishlist fetched successfully";
        public const string WishlistItemAdded = "Item added to wishlist";
        public const string WishlistItemRemoved = "Item removed from wishlist";
        public const string WishlistToCart = "Product added to cart";
        public const string WishlistEmpty = "No items in wishlist";


        // Order messages
        public const string OrderCreated = "Order created successfully";
        public const string OrdersFetched = "Orders fetched successfully";
        public const string OrderStatusUpdated = "Order status updated";

        // Auth messages
        public const string UserRegistered = "User registered successfully";
        public const string LoginSuccess = "Login successful";

        //User messages
        public const string UserRetrieved = "User retrieved successfully";
        public const string UserBlocked = "User blocked successfully";
        public const string UserUnblocked = "User unblocked successfully";

        //Refreshtoken
        public const string RefreshtokenGenerate = "Token refreshed successfully";

        // Generic
        public const string FetchSuccess = "Fetched successfully";
        public const string CreateSuccess = "Created successfully";
        public const string UpdateSuccess = "Updated successfully";
        public const string DeleteSuccess = "Deleted successfully";
    }
}
