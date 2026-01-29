namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface IPortfolioHoldingsRequest {
    List<String>? accountIds { get; set; }

    DateOnly? asOfDate { get; set; }

    List<String>? classification { get; set; }
}
