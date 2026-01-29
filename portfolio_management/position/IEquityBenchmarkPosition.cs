namespace portfolio_management.position;

public interface IEquityBenchmarkPosition {
    String benchmarkId { get; set; }

    String benchmarkName { get; set; }

    String currency { get; set; }

    DateOnly? asOfDate { get; set; }

    List<Position>? positions { get; set; }
}
