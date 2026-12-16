using System.Security.Claims;
using System.Text.Json;
using API.Application.DTO.TInvest;
using API.Application.Services.TBankIntegration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TInvestController(TInvestService investService) : ControllerBase
{
    [Authorize]
    [HttpPost("get-account")]
    public async Task<IActionResult> GetAccounts([FromBody] GetTInvestAccountRequest request)
    {
        // todo нам нужно сделать ограничение по кол-ву запросов
        try
        {
            return Ok(await investService.GetAllAccountsAsync(request.Token));
        }
        catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
        {
            var status = (int)ex.StatusCode.Value;
            return Problem(statusCode: status >= 500 ? 502 : status,
                detail: $"Т-Инвестиции вернули HTTP {status} при запросе списка счетов.");
        }
        catch (HttpRequestException)
        {
            return Problem(statusCode: 502, detail: "Не удалось подключиться к Т-Инвестициям.");
        }
        catch (JsonException)
        {
            return Problem(statusCode: 502, detail: "Т-Инвестиции вернули некорректный список счетов.");
        }
        catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return Problem(statusCode: 504, detail: "Истекло время ожидания ответа Т-Инвестиций.");
        }
    }

    [Authorize]
    [HttpPost("save-account")]
    public async Task<IActionResult> SaveAccounts(
        [FromBody] SaveTInvestAccountsRequest request)
    {
        try
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return Unauthorized();

            await investService.SaveAccountAsync(request.Token, request.BrokerAccountsId, userId);
            return Ok(userId);
        }
        catch (TInvestAccountValidationException ex)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, detail: ex.Message);
        }
        catch (JsonException)
        {
            return Problem(statusCode: 502, detail: "Т-Инвестиции вернули некорректные данные при подключении счёта.");
        }
        catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
        {
            var status = (int)ex.StatusCode.Value;
            return Problem(statusCode: status >= 500 ? 502 : status,
                detail: $"Т-Инвестиции вернули HTTP {status} при запросе списка счетов.");
        }
        catch (HttpRequestException)
        {
            return Problem(statusCode: 502, detail: "Не удалось подключиться к Т-Инвестициям.");
        }
        catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return Problem(statusCode: 504, detail: "Истекло время ожидания ответа Т-Инвестиций.");
        }
    }

    [Authorize]
    [HttpPost("accounts/{brokerAccountId}/positions/sync")]
    public async Task<IActionResult> SyncPositions(string brokerAccountId, [FromBody] GetTInvestAccountRequest request)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        try
        {
            var synced = await investService.SyncPositionsAsync(request.Token, brokerAccountId, userId);
            if (!synced)
                return NotFound();

            return NoContent();
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            return Problem(statusCode: 502, detail: "Не удалось получить позиции из Т-Инвестиций.");
        }
        catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return Problem(statusCode: 504, detail: "Истекло время ожидания ответа Т-Инвестиций.");
        }
    }

    [HttpGet("accounts/{brokerAccountId}/positions")]
    [Authorize]
    public async Task<IActionResult> GetPositions(string brokerAccountId)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var snapshot = await investService.GetLatestSnapshotAsync(brokerAccountId, userId);
        if (snapshot is null)
            return NotFound();

        return Ok(snapshot);
    }
}
