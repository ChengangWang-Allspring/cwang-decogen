namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class FixedIncomePositionDto : IFixedIncomePositionDto {
    public String? accountId { get; set; }

    public String? accountName { get; set; }

    public DateOnly asOfDate { get; set; }

    public List<PositionItemDto>? positions { get; set; }
}
