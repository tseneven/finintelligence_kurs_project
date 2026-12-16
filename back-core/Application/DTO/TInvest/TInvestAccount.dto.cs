namespace API.Application.DTO.TInvest;

public class TInvestAccount()
{
    public required string Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public bool IsReadonly { get; set; }
    public bool IsClosed { get; set; }
}
