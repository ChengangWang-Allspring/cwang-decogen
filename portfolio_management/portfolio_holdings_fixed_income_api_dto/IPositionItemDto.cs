namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface IPositionItemDto {
    SecurityDto? security { get; set; }

    AnalyticsDto? analytics { get; set; }

    List<SectorDto>? sectors { get; set; }

    PositionDto? position { get; set; }
}
