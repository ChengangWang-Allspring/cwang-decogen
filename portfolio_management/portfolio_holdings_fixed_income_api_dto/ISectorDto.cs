namespace portfolio_management.portfolio_holdings_fixed_income_api_dto;

public interface ISectorDto {
    String? provider { get; set; }

    String? schema { get; set; }

    String? sectorL1 { get; set; }

    String? sectorL2 { get; set; }

    String? sectorL3 { get; set; }

    String? sectorL4 { get; set; }
}
