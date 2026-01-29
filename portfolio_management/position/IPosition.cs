namespace portfolio_management.position;

public interface IPosition {
    String indexRating { get; set; }

    String currency { get; set; }

    String figi { get; set; }

    decimal? notional { get; set; }

    String notionalCurrency { get; set; }

    String? cusip { get; set; }

    String? isin { get; set; }

    String? issueCountry { get; set; }

    String? ticker { get; set; }

    String? sedol { get; set; }

    String? idBBUnique { get; set; }

    String? transactionType { get; set; }

    decimal? quantityCurrent { get; set; }

    decimal? marketValueCurrent { get; set; }

    decimal? marketValueCurrentPct { get; set; }

    decimal? exposureAmount { get; set; }

    decimal? exposurePct { get; set; }
}
