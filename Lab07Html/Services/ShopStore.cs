using Lab07Html.Models;

namespace Lab07Html.Services;

public sealed class ShopStore
{
    private readonly object _gate = new();
    private readonly Dictionary<string, UserCart> _carts = new();
    private readonly Dictionary<int, ShopOrder> _orders = new();
    private readonly HashSet<int> _hiddenOffers = new();

    public IReadOnlyList<CatalogOffer> GetCatalog()
    {
        lock (_gate)
        {
            return CatalogOffer.All.Where(offer => !_hiddenOffers.Contains(offer.Id)).ToArray();
        }
    }

    public IReadOnlyList<CatalogEntry> GetInventory()
    {
        lock (_gate)
        {
            return CatalogOffer.All.Select(offer => new CatalogEntry(offer, !_hiddenOffers.Contains(offer.Id))).ToArray();
        }
    }

    public bool SetOfferVisibility(int offerId, bool visible)
    {
        lock (_gate)
        {
            if (!CatalogOffer.All.Any(offer => offer.Id == offerId))
            {
                return false;
            }

            if (visible)
            {
                _hiddenOffers.Remove(offerId);
            }
            else
            {
                _hiddenOffers.Add(offerId);
            }

            return true;
        }
    }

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
            if (_hiddenOffers.Contains(offerId) || !CatalogOffer.All.Any(offer => offer.Id == offerId))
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

    public IReadOnlyList<ShopOrder> GetOrders()
    {
        lock (_gate)
        {
            return _orders.Values.OrderByDescending(order => order.Id).ToArray();
        }
    }

    public void AdvanceOrder(int orderId, OrderStatus expectedStatus)
    {
        lock (_gate)
        {
            if (!_orders.TryGetValue(orderId, out var order) || order.Status != expectedStatus)
            {
                return;
            }

            var nextStatus = order.Status == OrderStatus.WaitingForPayday
                ? OrderStatus.Preparing
                : OrderStatus.Issued;
            _orders[orderId] = order with { Status = nextStatus };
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
