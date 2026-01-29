namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface ISecurityIdentifier {
    String? figi { get; set; }

    String? cusip { get; set; }

    String? isin { get; set; }

    String? sedol { get; set; }

    String? ticker { get; set; }

    String? idBBUnique { get; set; }
}
