namespace portfolio_management.classifiers;

public class Sector : ISector {
    public String figi { get; set; }

    public String? cusip { get; set; }

    public String? isin { get; set; }

    public String? provider { get; set; }

    public String? schema { get; set; }

    public String? sectorL1 { get; set; }

    public String? sectorL2 { get; set; }

    public String? sectorL3 { get; set; }

    public String? sectorL4 { get; set; }
}
