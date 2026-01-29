namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface IAnalyticsDto {
    DateOnly? asOfDate { get; set; }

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

    decimal? oadContribution { get; set; }

    decimal? oasContribution { get; set; }

    decimal? spreadDurationContribution { get; set; }

    decimal? krd6mContribution { get; set; }

    decimal? krd1yrContribution { get; set; }

    decimal? krd2yrContribution { get; set; }

    decimal? krd3yrContribution { get; set; }

    decimal? krd5yrContribution { get; set; }

    decimal? krd7yrContribution { get; set; }

    decimal? krd10yrContribution { get; set; }

    decimal? krd20yrContribution { get; set; }

    decimal? krd30yrContribution { get; set; }
}
