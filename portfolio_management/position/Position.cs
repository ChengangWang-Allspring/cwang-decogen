namespace portfolio_management.position;

public class Position : IPosition {
    public String indexRating { get; set; }

    public String currency { get; set; }

    public String figi { get; set; }

    public decimal? notional { get; set; }

    public String notionalCurrency { get; set; }

    public String? cusip { get; set; }

    public String? isin { get; set; }

    public String? issueCountry { get; set; }

    public String? ticker { get; set; }

    public String? sedol { get; set; }

    public String? idBBUnique { get; set; }

    public String? transactionType { get; set; }

    public decimal? quantityCurrent { get; set; }

    public decimal? marketValueCurrent { get; set; }

    public decimal? marketValueCurrentPct { get; set; }

    public decimal? exposureAmount { get; set; }

    public decimal? exposurePct { get; set; }
}
