namespace portfolio_management.position;

public interface IPortfolioPosition {
    String accountId { get; set; }

    String accountName { get; set; }

    DateOnly? asOfDate { get; set; }

    List<Position>? positions { get; set; }

    String? accountCurrency { get; set; }
}
