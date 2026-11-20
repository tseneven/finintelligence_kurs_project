using System.Text.Json.Serialization;
using API.Application.Services.TBankIntegation;
using Microsoft.AspNetCore.Mvc;

namespace API.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TBankController(TInvestService investService) : ControllerBase
{
    [HttpPost("GetAccount")]
    public async Task<IActionResult> GetAccounts([FromBody] GetTInvestAccountRequest request)
    {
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
        catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return Problem(statusCode: 504, detail: "Истекло время ожидания ответа Т-Инвестиций.");
        }
    }
}

public class GetTInvestAccountRequest()
{
    [JsonPropertyName("tinvest_access_token")] public string Token { get; set; }
}
