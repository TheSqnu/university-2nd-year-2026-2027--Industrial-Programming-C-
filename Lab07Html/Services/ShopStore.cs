using Lab07Html.Models;

namespace Lab07Html.Services;

public sealed class ShopStore
{
    private readonly object _gate = new();
    private readonly Dictionary<string, UserCart> _carts = new();
    private readonly Dictionary<int, ShopOrder> _orders = new();

    public IReadOnlyList<CatalogOffer> GetCatalog() => CatalogOffer.All;

    public CartContents GetCart(string userId)
    {
        lock (_gate)
        {
            return _carts.TryGetValue(userId, out var cart)
                ? new CartContents(GetLines(cart), cart.Version)
                : new CartContents(Array.Empty<CartLine>(), Guid.Empty);
        }
    }

    public bool TryAdd(string userId, int offerId, CartOptions options)
    {
        lock (_gate)
        {
            if (!CatalogOffer.All.Any(offer => offer.Id == offerId))
            {
                return false;
            }

            if (!_carts.TryGetValue(userId, out var cart))
            {
                cart = new UserCart();
                _carts.Add(userId, cart);
            }

            var key = (offerId, options);
            cart.Quantities[key] = cart.Quantities.GetValueOrDefault(key) + 1;
            cart.Version = Guid.NewGuid();
            return true;
        }
    }

    public void Remove(string userId, int offerId, CartOptions options)
    {
        lock (_gate)
        {
            if (!_carts.TryGetValue(userId, out var cart) || !cart.Quantities.Remove((offerId, options)))
            {
                return;
            }

            if (cart.Quantities.Count == 0)
            {
                _carts.Remove(userId);
            }
            else
            {
                cart.Version = Guid.NewGuid();
            }
        }
    }

    public ShopOrder? Checkout(string userId, string customer, Guid cartVersion)
    {
        lock (_gate)
        {
            if (!_carts.TryGetValue(userId, out var cart) || cart.Version != cartVersion)
            {
                return null;
            }

            var order = new ShopOrder(_orders.Count + 1, customer, GetLines(cart), OrderStatus.WaitingForPayday);
            _orders.Add(order.Id, order);
            _carts.Remove(userId);
            return order;
        }
    }

    private static IReadOnlyList<CartLine> GetLines(UserCart cart)
    {
        return CatalogOffer.All.Join(cart.Quantities,
            offer => offer.Id,
            entry => entry.Key.OfferId,
            (offer, entry) => new CartLine(offer, entry.Key.Options, entry.Value)).ToArray();
    }

    private sealed class UserCart
    {
        public Guid Version { get; set; }
        public Dictionary<(int OfferId, CartOptions Options), int> Quantities { get; } = new();
    }
}
