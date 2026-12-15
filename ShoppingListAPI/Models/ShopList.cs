using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingListAPI.Models;

public class ShopList
{
    public int ID { get; set; }

    [Required, StringLength(250)]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    // bugetul listei, adaugat la Laboratorul 7 (Sarcina 2)
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Budget { get; set; }
}
