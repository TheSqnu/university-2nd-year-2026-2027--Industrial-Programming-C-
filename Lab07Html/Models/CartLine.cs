namespace Lab07Html.Models;

public enum PickupTime
{
    BeforeClass = 1,
    AfterClass,
    ClassCanWait
}

public readonly record struct CartOptions(
    bool PackInBag, bool GiveNapkin, PickupTime? Pickup, string? CustomerName, string? OrderNote);

public sealed record CartLine(CatalogOffer Offer, CartOptions Options, int Quantity);

public sealed record CartContents(IReadOnlyList<CartLine> Lines, Guid Version);
