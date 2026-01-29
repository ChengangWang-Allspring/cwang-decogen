namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class PositionDto : IPositionDto {
    public String? indexRating { get; set; }

    public decimal? notional { get; set; }

    public String? notionalcurrency { get; set; }

    public decimal? marketValue { get; set; }

    public decimal? marketValuePct { get; set; }

    public decimal? quantity { get; set; }

    public decimal? exposure { get; set; }

    public decimal? exposurePct { get; set; }
}
