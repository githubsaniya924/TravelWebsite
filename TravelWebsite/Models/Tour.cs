public class Tour
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }

    // Add the new columns
    public double PerPersonInclusivePrice { get; set; }
    public double Discount { get; set; }
    public double FlightCost { get; set; }
    public double StayCost { get; set; }
}