namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class AnalyticsDto : IAnalyticsDto {
    public DateOnly? asOfDate { get; set; }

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

    public decimal? oadContribution { get; set; }

    public decimal? oasContribution { get; set; }

    public decimal? spreadDurationContribution { get; set; }

    public decimal? krd6mContribution { get; set; }

    public decimal? krd1yrContribution { get; set; }

    public decimal? krd2yrContribution { get; set; }

    public decimal? krd3yrContribution { get; set; }

    public decimal? krd5yrContribution { get; set; }

    public decimal? krd7yrContribution { get; set; }

    public decimal? krd10yrContribution { get; set; }

    public decimal? krd20yrContribution { get; set; }

    public decimal? krd30yrContribution { get; set; }
}
