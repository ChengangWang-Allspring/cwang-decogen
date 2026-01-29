namespace portfolio_management.analytics;

public interface IAnalytics {
    String figi { get; set; }

    String? cusip { get; set; }

    String? isin { get; set; }

    DateOnly? asOfDate { get; set; }

    decimal? accruedInterest { get; set; }

    decimal? spreadDuration { get; set; }

    decimal? modifiedDuration { get; set; }

    decimal? oas { get; set; }
}
