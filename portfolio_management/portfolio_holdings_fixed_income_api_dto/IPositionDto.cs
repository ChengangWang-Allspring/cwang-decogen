namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface IPositionDto {
    String? indexRating { get; set; }

    decimal? notional { get; set; }

    String? notionalcurrency { get; set; }

    decimal? marketValue { get; set; }

    decimal? marketValuePct { get; set; }

    decimal? quantity { get; set; }

    decimal? exposure { get; set; }

    decimal? exposurePct { get; set; }
}
