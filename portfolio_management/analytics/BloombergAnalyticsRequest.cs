namespace portfolio_management.analytics;

public class BloombergAnalyticsRequest : IBloombergAnalyticsRequest {
    public String identifierType { get; set; }

    public List<String> identifiers { get; set; }

    public DateOnly? asOfDate { get; set; }

    public bool? topRankedOnly { get; set; }
}
