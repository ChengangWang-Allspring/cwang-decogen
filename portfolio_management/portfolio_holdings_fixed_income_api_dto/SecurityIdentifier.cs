namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class SecurityIdentifier : ISecurityIdentifier {
    public String? figi { get; set; }

    public String? cusip { get; set; }

    public String? isin { get; set; }

    public String? sedol { get; set; }

    public String? ticker { get; set; }

    public String? idBBUnique { get; set; }
}
