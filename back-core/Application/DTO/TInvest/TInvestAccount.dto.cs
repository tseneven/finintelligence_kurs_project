namespace API.Application.DTO.TInvest;

public class TInvestAccount()
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public bool IsReadonly { get; set; }
    public bool IsClosed { get; set; }
}
