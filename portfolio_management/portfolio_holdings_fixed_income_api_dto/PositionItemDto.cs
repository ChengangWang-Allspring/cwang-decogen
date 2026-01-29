namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class PositionItemDto : IPositionItemDto {
    public SecurityDto? security { get; set; }

    public AnalyticsDto? analytics { get; set; }

    public List<SectorDto>? sectors { get; set; }

    public PositionDto? position { get; set; }
}
