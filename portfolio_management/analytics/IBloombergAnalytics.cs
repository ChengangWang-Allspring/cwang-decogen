namespace portfolio_management.analytics;

public interface IBloombergAnalytics {
    DateOnly? asOfDate { get; set; }

    String? derivedIdentifier { get; set; }

    String? description { get; set; }

    String? cusip { get; set; }

    String? isin { get; set; }

    String? sedol { get; set; }

    String? figi { get; set; }

    String? bbUnique { get; set; }

    String? securityType { get; set; }

    String? currency { get; set; }

    decimal? coupon { get; set; }

    String? scheme { get; set; }

    String? priceSource { get; set; }

    decimal? currYield { get; set; }

    decimal? yieldToMaturity { get; set; }

    decimal? yieldToWorst { get; set; }

    decimal? avgLife { get; set; }

    decimal? oad { get; set; }

    decimal? oac { get; set; }

    decimal? cvx { get; set; }

    decimal? oasd { get; set; }

    decimal? oas { get; set; }

    decimal? spd { get; set; }

    decimal? dts { get; set; }

    decimal? krd6m { get; set; }

    decimal? krd1y { get; set; }

    decimal? krd2y { get; set; }

    decimal? krd3y { get; set; }

    decimal? krd5y { get; set; }

    decimal? krd7y { get; set; }

    decimal? krd10y { get; set; }

    decimal? krd20y { get; set; }

    decimal? krd30y { get; set; }

    decimal? modifiedDurationToMat { get; set; }

    decimal? modifiedDuration { get; set; }

    decimal? prepayDuration { get; set; }

    decimal? volDuration { get; set; }

    decimal? yearsToMat { get; set; }

    bool? isTopRanked { get; set; }

    int? priceSourceRank { get; set; }
}
