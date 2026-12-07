namespace Inventory.DAL.Seeding;

public sealed class DemoDataOptions
{
    public const string SectionName = "DemoData";

    public bool Enabled { get; set; } = true;
    public string CompanyName { get; set; } = "Demo Cigarette Traders";
}
