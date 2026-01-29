namespace portfolio_management.position;

public class EquityBenchmarkPosition : IEquityBenchmarkPosition {
    public String benchmarkId { get; set; }

    public String benchmarkName { get; set; }

    public String currency { get; set; }

    public DateOnly? asOfDate { get; set; }

    public List<Position>? positions { get; set; }
}
