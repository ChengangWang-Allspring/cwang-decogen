using portfolio_management.portfolio_holdings_fixed_income_api_dto;
using portfolio_management.portfolio_holdings_fixed_income_api_dto;
using System;
using System.Collections.Generic;
using portfolio_management.analytics;
using portfolio_management.classifiers;
using portfolio_management.portfolio_holdings_fixed_income_api_dto;
using portfolio_management.position;

namespace portfolio_management.portfolio_holdings_api;

public interface IPortfolioHoldingsService {
    Task<FixedIncomePositionDto> GetFixedIncomeHoldingsAsync(String accountId, DateOnly? asOfDate,
        String? classification);

    Task<List<FixedIncomePositionDto>> GetFixedIncomeHoldingsByAccountGroupAsync(
        String accountGroup, DateOnly? asOfDate, String? classification);

    Task<List<FixedIncomePositionDto>> GetFixedIncomeHoldingsByAccountIdsAsync(
        PortfolioHoldingsRequest request);
}
