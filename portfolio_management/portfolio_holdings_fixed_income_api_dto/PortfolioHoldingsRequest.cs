namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class PortfolioHoldingsRequest : IPortfolioHoldingsRequest {
    public List<String>? accountIds { get; set; }

    public DateOnly? asOfDate { get; set; }

    public List<String>? classification { get; set; }
}
