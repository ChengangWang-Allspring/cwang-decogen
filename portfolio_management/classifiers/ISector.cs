namespace portfolio_management.classifiers;

public interface ISector {
    String figi { get; set; }

    String? cusip { get; set; }

    String? isin { get; set; }

    String? provider { get; set; }

    String? schema { get; set; }

    String? sectorL1 { get; set; }

    String? sectorL2 { get; set; }

    String? sectorL3 { get; set; }

    String? sectorL4 { get; set; }
}
