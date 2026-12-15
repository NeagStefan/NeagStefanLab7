namespace NeagStefanLab7.Models;

public class ShopList
{
    public int ID { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    // bugetul listei (Laboratorul 7, Sarcina 2)
    public decimal Budget { get; set; }
}
