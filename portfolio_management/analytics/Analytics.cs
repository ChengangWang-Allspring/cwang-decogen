namespace portfolio_management.analytics;

public class Analytics : IAnalytics {
    public String figi { get; set; }

    public String? cusip { get; set; }

    public String? isin { get; set; }

    public DateOnly? asOfDate { get; set; }

    public decimal? accruedInterest { get; set; }

    public decimal? spreadDuration { get; set; }

    public decimal? modifiedDuration { get; set; }

    public decimal? oas { get; set; }
}
