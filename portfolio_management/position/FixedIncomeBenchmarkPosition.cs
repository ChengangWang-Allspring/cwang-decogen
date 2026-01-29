namespace portfolio_management.position;

public class FixedIncomeBenchmarkPosition : IFixedIncomeBenchmarkPosition {
    public String benchmarkId { get; set; }

    public String benchmarkName { get; set; }

    public DateOnly asOfDate { get; set; }

    public String returnType { get; set; }

    public List<Position>? positions { get; set; }

    public String indexId { get; set; }
}
