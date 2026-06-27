namespace AutoParts.Business.Features.Admin.Dtos.Dashboard;

public class AdminDashboardPaymentSummaryDto
{
    public int TotalTransactions { get; set; }
    public int PendingTransactions { get; set; }
    public int PaidTransactions { get; set; }
    public int FailedTransactions { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public string CurrencyCode { get; set; } = "AZN";
}
