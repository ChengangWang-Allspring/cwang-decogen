namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface IFixedIncomePositionDto {
    String? accountId { get; set; }

    String? accountName { get; set; }

    DateOnly asOfDate { get; set; }

    List<PositionItemDto>? positions { get; set; }
}
