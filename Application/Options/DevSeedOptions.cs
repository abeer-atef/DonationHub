namespace Application.Options;

public class DevSeedOptions
{
    public const string SectionName = "DevSeed";

    public string ManagerEmail { get; set; } = string.Empty;
    public string ManagerPassword { get; set; } = string.Empty;
    public string DonorEmail { get; set; } = string.Empty;
    public string DonorPassword { get; set; } = string.Empty;
}