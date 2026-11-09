using System.Text.Json;
using NNShop.Models;

namespace NNShop.Services;

public class CartService
{
    private const string SessionKey = "shopping-cart";

    public Dictionary<int, int> GetItems(ISession session)
    {
        var storedCart = session.GetString(SessionKey);
        if (storedCart is null)
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, int>>(storedCart) ?? [];
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException("The saved shopping cart could not be read.", exception);
        }
    }

    public void SetQuantity(ISession session, int productId, int quantity)
    {
        var items = GetItems(session);
        if (quantity <= 0)
        {
            items.Remove(productId);
        }
        else
        {
            items[productId] = quantity;
        }

        Save(session, items);
    }

    public void Clear(ISession session) => session.Remove(SessionKey);

    private static void Save(ISession session, Dictionary<int, int> items) =>
        session.SetString(SessionKey, JsonSerializer.Serialize(items));
}
