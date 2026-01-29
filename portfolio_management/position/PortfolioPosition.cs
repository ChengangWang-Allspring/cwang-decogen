namespace portfolio_management.position;

public class PortfolioPosition : IPortfolioPosition {
    public String accountId { get; set; }

    public String accountName { get; set; }

    public DateOnly? asOfDate { get; set; }

    public List<Position>? positions { get; set; }

    public String? accountCurrency { get; set; }
}
