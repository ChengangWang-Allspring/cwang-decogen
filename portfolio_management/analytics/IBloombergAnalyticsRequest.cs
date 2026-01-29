namespace portfolio_management.analytics;

public interface IBloombergAnalyticsRequest {
    String identifierType { get; set; }

    List<String> identifiers { get; set; }

    DateOnly? asOfDate { get; set; }

    bool? topRankedOnly { get; set; }
}
