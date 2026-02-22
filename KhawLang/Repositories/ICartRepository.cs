using KhawLang.Models;

namespace KhawLang.Repositories
{
    public interface ICartRepository
    {
        Task<int> AddItem(int MealId, int qty);
        Task<int> RemoveItem(int MealId);
        Task<ShoppingCart> GetUserCart();
        Task<int> GetCartItemCount(string userId = "");
        Task<ShoppingCart> GetCart(string userId);
        Task<bool> DoCheckout();
    }
}
