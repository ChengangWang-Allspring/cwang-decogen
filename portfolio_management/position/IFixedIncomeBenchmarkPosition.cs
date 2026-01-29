namespace portfolio_management.position;

public interface IFixedIncomeBenchmarkPosition {
    String benchmarkId { get; set; }

    String benchmarkName { get; set; }

    DateOnly asOfDate { get; set; }

    String returnType { get; set; }

    List<Position>? positions { get; set; }

    String indexId { get; set; }
}
