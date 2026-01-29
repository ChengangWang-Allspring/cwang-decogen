namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class SecurityDto : SecurityIdentifier, ISecurityDto {
    public String? description { get; set; }

    public decimal? price { get; set; }

    public decimal? country { get; set; }

    public decimal? coupon { get; set; }

    public decimal? frequency { get; set; }

    public DateOnly? maturityDate { get; set; }

    public DateOnly? issueDate { get; set; }

    public String? issuer { get; set; }

    public String? currency { get; set; }

    public String? bbgCompanyId { get; set; }

    public String? type { get; set; }
}
