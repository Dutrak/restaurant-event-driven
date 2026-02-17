using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace Restaurant.API.Modules.Analytics.Domain.Entities;

[Table("daily_sales_summary", Schema = "analytics")]
public class DailySalesSummary {
    [Key, Column("date")]
    public DateTime Date { get; private set; }

    [Precision(18, 2), Column("total_revenue")]
    public decimal TotalRevenue { get; private set; }

    [Column("order_count")]
    public int OrderCount { get; private set; }

    private DailySalesSummary() { }

    public void RecordSale(decimal amount) {
        TotalRevenue += amount;
        OrderCount++;
    }
}
