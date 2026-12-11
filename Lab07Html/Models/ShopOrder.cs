namespace Lab07Html.Models;

public enum OrderStatus
{
    WaitingForPayday,
    Preparing,
    Issued
}

public sealed record ShopOrder(int Id, string Customer, IReadOnlyList<CartLine> Lines, OrderStatus Status);

public sealed record CatalogEntry(CatalogOffer Offer, bool IsVisible);
