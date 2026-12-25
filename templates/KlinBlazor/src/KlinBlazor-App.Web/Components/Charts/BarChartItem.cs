namespace KlinBlazor_App.Web.Components.Charts;

/// <summary>
/// One bar: its label on the axis, its value, and the value as the reader should see it.
/// </summary>
public sealed record BarChartItem(string Label, decimal Value, string Text);