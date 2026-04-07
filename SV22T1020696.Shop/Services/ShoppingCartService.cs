using Microsoft.AspNetCore.Http;
using SV22T1020696.Models.Cart;
using System.Net.Http;
using System.Text.Json;

namespace SV22T1020696.Shop.Services
{
    public static class ShoppingCartService
    {
        private const string SESSION_KEY = "SHOPPING_CART";

        public static List<CartItem> GetShoppingCart(HttpContext context)
        {
            var cart = context.Session.GetObjectFromJson<List<CartItem>>(SESSION_KEY);
            if (cart == null)
            {
                cart = new List<CartItem>();
                context.Session.SetObjectAsJson(SESSION_KEY, cart);
            }
            return cart;
        }

        public static void AddItemToCart(HttpContext context, CartItem item)
        {
            var cart = GetShoppingCart(context);
            var exist = cart.FirstOrDefault(c => c.ProductID == item.ProductID);
            if (exist != null)
            {
                exist.Quantity += item.Quantity;
                exist.SalePrice = item.SalePrice;
            }
            else
            {
                cart.Add(item);
            }
            context.Session.SetObjectAsJson(SESSION_KEY, cart);
        }

        public static void UpdateCartItem(HttpContext context, int productID, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart(context);
            var item = cart.FirstOrDefault(c => c.ProductID == productID);
            if (item != null)
            {
                item.Quantity = quantity;
                item.SalePrice = salePrice;
                context.Session.SetObjectAsJson(SESSION_KEY, cart);
            }
        }

        public static void RemoveCartItem(HttpContext context, int productID)
        {
            var cart = GetShoppingCart(context);
            cart.RemoveAll(c => c.ProductID == productID);
            context.Session.SetObjectAsJson(SESSION_KEY, cart);
        }

        public static void ClearCart(HttpContext context)
        {
            context.Session.Remove(SESSION_KEY);
        }
    }

    public static class SessionExtensions
    {
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? GetObjectFromJson<T>(this ISession session)
        {
            var value = session.GetString(typeof(T).Name);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }

        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}