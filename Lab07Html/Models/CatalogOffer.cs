namespace Lab07Html.Models;

public sealed record CatalogOffer(int Id, string Name, string Description, string ImagePath)
{
    public static IReadOnlyList<CatalogOffer> All { get; } = Array.AsReadOnly(new[]
    {
        new CatalogOffer(1, "Купон 5 за 5.50", "Пять позиций за 5 рублей 50 копеек.",
            "~/Images/coupon-5-for-550.png"),
        new CatalogOffer(2, "Комбо с Воппером", "Воппер в комбо на большую перемену.", "~/Images/whopper-combo.png"),
        new CatalogOffer(3, "Смаженка + сок", "Смаженка и сок, чтобы успеть до пары.", "~/Images/smazhenka-juice.png"),
        new CatalogOffer(4, "Газява", "Чёрная газировка со льдом.", "~/Images/gazjava.png"),
        new CatalogOffer(5, "Кирики", "Хрустящие ржаные сухарики.", "~/Images/kiriki.png"),
        new CatalogOffer(6, "Хрумки", "Рифлёные картофельные чипсы.", "~/Images/hrumki.png")
    });
}
