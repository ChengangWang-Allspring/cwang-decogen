namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public class SectorDto : ISectorDto {
    public String? provider { get; set; }

    public String? schema { get; set; }

    public String? sectorL1 { get; set; }

    public String? sectorL2 { get; set; }

    public String? sectorL3 { get; set; }

    public String? sectorL4 { get; set; }
}
