namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface ISecurityDto : ISecurityIdentifier {
    String? description { get; set; }

    decimal? price { get; set; }

    decimal? country { get; set; }

    decimal? coupon { get; set; }

    decimal? frequency { get; set; }

    DateOnly? maturityDate { get; set; }

    DateOnly? issueDate { get; set; }

    String? issuer { get; set; }

    String? currency { get; set; }

    String? bbgCompanyId { get; set; }

    String? type { get; set; }
}
