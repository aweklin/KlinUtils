namespace KlinBlazor_App.Web.Data;

public sealed record PagedList<T>(IReadOnlyList<T> Items, int TotalItems);