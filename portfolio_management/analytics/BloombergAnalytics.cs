namespace portfolio_management.analytics;

public class BloombergAnalytics : IBloombergAnalytics {
    public DateOnly? asOfDate { get; set; }

    public String? derivedIdentifier { get; set; }

    public String? description { get; set; }

    public String? cusip { get; set; }

    public String? isin { get; set; }

    public String? sedol { get; set; }

    public String? figi { get; set; }

    public String? bbUnique { get; set; }

    public String? securityType { get; set; }

    public String? currency { get; set; }

    public decimal? coupon { get; set; }

    public String? scheme { get; set; }

    public String? priceSource { get; set; }

    public decimal? currYield { get; set; }

    public decimal? yieldToMaturity { get; set; }

    public decimal? yieldToWorst { get; set; }

    public decimal? avgLife { get; set; }

    public decimal? oad { get; set; }

    public decimal? oac { get; set; }

    public decimal? cvx { get; set; }

    public decimal? oasd { get; set; }

    public decimal? oas { get; set; }

    public decimal? spd { get; set; }

    public decimal? dts { get; set; }

    public decimal? krd6m { get; set; }

    public decimal? krd1y { get; set; }

    public decimal? krd2y { get; set; }

    public decimal? krd3y { get; set; }

    public decimal? krd5y { get; set; }

    public decimal? krd7y { get; set; }

    public decimal? krd10y { get; set; }

    public decimal? krd20y { get; set; }

    public decimal? krd30y { get; set; }

    public decimal? modifiedDurationToMat { get; set; }

    public decimal? modifiedDuration { get; set; }

    public decimal? prepayDuration { get; set; }

    public decimal? volDuration { get; set; }

    public decimal? yearsToMat { get; set; }

    public bool? isTopRanked { get; set; }

    public int? priceSourceRank { get; set; }
}
