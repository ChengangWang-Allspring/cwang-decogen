using portfolio_management.portfolio_holdings_api;
using portfolio_management.portfolio_holdings_fixed_income_api_dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using portfolio_management.analytics;
using portfolio_management.classifiers;
using portfolio_management.portfolio_holdings_fixed_income_api_dto;
using portfolio_management.position;

namespace portfolio_management.portfolio_holdings_api.controller;

[Authorize]
[ApiController]
public class PortfolioHoldingsServiceController : ControllerBase {
    private IPortfolioHoldingsService _service;

    public PortfolioHoldingsServiceController(IPortfolioHoldingsService service) {
        _service = service;
    }

    [HttpGet("/fixed-income/portfolios/{accountId}/holdings")]
    public async Task<IActionResult> GetFixedIncomeHoldingsAsync([FromRoute] String accountId,
        [FromQuery] DateOnly? asOfDate, [FromQuery] String? classification) {
        return Ok(await _service.GetFixedIncomeHoldingsAsync(accountId, asOfDate, classification));
    }

    [HttpGet("/fixed-income/portfoliogroups/{accountGroup}/portfolios/holdings")]
    public async Task<IActionResult> GetFixedIncomeHoldingsByAccountGroupAsync(
        [FromRoute] String accountGroup, [FromQuery] DateOnly? asOfDate,
        [FromQuery] String? classification) {
        return Ok(await _service.GetFixedIncomeHoldingsByAccountGroupAsync(accountGroup, asOfDate, classification));
    }

    [HttpPost("/fixed-income/portfolios/holdings")]
    public async Task<IActionResult> GetFixedIncomeHoldingsByAccountIdsAsync(
        [FromBody] PortfolioHoldingsRequest request) {
        return Ok(await _service.GetFixedIncomeHoldingsByAccountIdsAsync(request));
    }
}
