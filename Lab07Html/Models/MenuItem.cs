namespace Lab07Html.Models;

public class MenuItem
{
    public bool IsPage { get; init; }
    public string Area { get; init; } = "";
    public string Action { get; init; } = "";
    public string Controller { get; init; } = "";
    public string Page { get; init; } = "";
    public string Active { get; set; } = "";
    public string Text { get; init; } = "";
}
