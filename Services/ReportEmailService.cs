using ClosedXML.Excel;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using POS.Api.Common;
using POS.Api.Models;
using POS.Api.Repositories;

namespace POS.Api.Services;

public interface IReportEmailService
{
    // Builds the same multi-sheet workbook the frontend export produces, but
    // server-side (ClosedXML), and emails it (MailKit) to the configured
    // recipient list. Returns the recipient count actually sent to.
    Task<int> SendReportEmailAsync(DateTime start, DateTime end, string subjectLabel);
}

public class ReportEmailService : IReportEmailService
{
    private readonly IReportRepository _reports;
    private readonly ISettingsRepository _settings;
    private readonly SmtpOptions _smtp;
    private readonly ILogger<ReportEmailService> _logger;

    public ReportEmailService(
        IReportRepository reports,
        ISettingsRepository settings,
        IOptions<SmtpOptions> smtp,
        ILogger<ReportEmailService> logger)
    {
        _reports = reports;
        _settings = settings;
        _smtp = smtp.Value;
        _logger = logger;
    }

    public async Task<int> SendReportEmailAsync(DateTime start, DateTime end, string subjectLabel)
    {
        var settings = (await _settings.GetAllAsync()).ToDictionary(s => s.Key, s => s.Value);
        var recipients = (settings.GetValueOrDefault("ReportRecipientEmails") ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(e => e.Contains('@'))
            .ToList();

        if (recipients.Count == 0)
        {
            _logger.LogInformation("No report recipients configured (Settings: ReportRecipientEmails) — skipping send.");
            return 0;
        }

        var shopName = settings.GetValueOrDefault("ShopName") ?? "POS";
        using var workbook = await BuildWorkbookAsync(start, end);
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_smtp.FromName, _smtp.FromEmail));
        foreach (var email in recipients)
            message.To.Add(MailboxAddress.Parse(email));

        message.Subject = $"{shopName} — {subjectLabel} Report ({start:MMM d} - {end.AddDays(-1):MMM d, yyyy})";

        var body = new BodyBuilder
        {
            TextBody = $"Attached: the {subjectLabel.ToLowerInvariant()} report for {start:MMM d, yyyy} to {end.AddDays(-1):MMM d, yyyy}."
        };
        body.Attachments.Add($"{shopName}-{subjectLabel}-{start:yyyyMMdd}.xlsx", stream.ToArray(),
            new ContentType("application", "vnd.openxmlformats-officedocument.spreadsheetml.sheet"));
        message.Body = body.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(_smtp.Host, _smtp.Port, _smtp.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);
        await client.AuthenticateAsync(_smtp.Username, _smtp.Password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);

        _logger.LogInformation("{Label} report emailed to {Count} recipient(s).", subjectLabel, recipients.Count);
        return recipients.Count;
    }

    private async Task<XLWorkbook> BuildWorkbookAsync(DateTime start, DateTime end)
    {
        var categorySales = (await _reports.GetDailyCategorySalesAsync(start, end)).ToList();
        var dailySummary = (await _reports.GetDailySummaryAsync(start, end)).ToList();
        var itemsSold = (await _reports.GetItemsSoldAsync(start, end)).ToList();
        var breakdown = (await _reports.GetItemsSoldBreakdownAsync(start, end)).ToList();
        var ledger = (await _reports.GetDailyInventoryLedgerAsync(start, end)).ToList();
        var purchases = (await _reports.GetPurchasesSummaryAsync(start, end)).ToList();

        var workbook = new XLWorkbook();
        BuildSaleSheet(workbook, categorySales, dailySummary);
        BuildItemsAndDealsSheet(workbook, itemsSold);
        BuildBreakdownSheet(workbook, breakdown);
        BuildLedgerSheet(workbook, ledger);
        BuildPurchasesVsSalesSheet(workbook, purchases, itemsSold);
        return workbook;
    }

    private static void BuildSaleSheet(XLWorkbook wb, List<DailyCategorySalesRow> categorySales, List<DailySummaryRow> dailySummary)
    {
        var ws = wb.Worksheets.Add("Sale Sheet");
        var categories = categorySales.Select(r => r.Category).Distinct().OrderBy(c => c).ToList();
        var dates = categorySales.Select(r => r.SaleDate.Date)
            .Union(dailySummary.Select(r => r.SaleDate.Date))
            .Distinct().OrderBy(d => d).ToList();

        var byDateCategory = categorySales.ToDictionary(r => (r.SaleDate.Date, r.Category), r => r.Amount);
        var summaryByDate = dailySummary.ToDictionary(r => r.SaleDate.Date);

        var col = 1;
        ws.Cell(1, col++).Value = "Date";
        foreach (var c in categories) ws.Cell(1, col++).Value = c;
        ws.Cell(1, col++).Value = "Discount";
        ws.Cell(1, col++).Value = "Tax";
        ws.Cell(1, col).Value = "Total";

        var totals = new decimal[categories.Count + 3];
        var row = 2;
        foreach (var date in dates)
        {
            col = 1;
            ws.Cell(row, col++).Value = date;
            for (var i = 0; i < categories.Count; i++)
            {
                var amount = byDateCategory.GetValueOrDefault((date, categories[i]));
                ws.Cell(row, col++).Value = amount;
                totals[i] += amount;
            }
            var s = summaryByDate.GetValueOrDefault(date);
            var discount = s?.TotalDiscount ?? 0;
            var tax = s?.TotalTax ?? 0;
            var total = s?.GrandTotal ?? 0;
            ws.Cell(row, col++).Value = discount;
            ws.Cell(row, col++).Value = tax;
            ws.Cell(row, col).Value = total;
            totals[categories.Count] += discount;
            totals[categories.Count + 1] += tax;
            totals[categories.Count + 2] += total;
            row++;
        }

        col = 1;
        ws.Cell(row, col++).Value = "TOTAL";
        foreach (var t in totals) ws.Cell(row, col++).Value = t;
        ws.Row(1).Style.Font.Bold = true;
        ws.Row(row).Style.Font.Bold = true;
        ws.Columns().AdjustToContents();
    }

    private static void BuildItemsAndDealsSheet(XLWorkbook wb, List<ItemsSoldRow> itemsSold)
    {
        var ws = wb.Worksheets.Add("Items & Deals Sold");
        var row = 1;
        ws.Cell(row++, 1).Value = "Items (standalone)";
        ws.Cell(row, 1).Value = "Name"; ws.Cell(row, 2).Value = "Qty Sold"; ws.Cell(row, 3).Value = "Revenue";
        row++;
        foreach (var r in itemsSold.Where(r => r.LineType == "Item"))
        {
            ws.Cell(row, 1).Value = r.Name;
            ws.Cell(row, 2).Value = r.TotalQuantity;
            ws.Cell(row, 3).Value = r.TotalRevenue;
            row++;
        }
        row++;
        ws.Cell(row++, 1).Value = "Deals (as sold)";
        ws.Cell(row, 1).Value = "Name"; ws.Cell(row, 2).Value = "Qty Sold"; ws.Cell(row, 3).Value = "Revenue";
        row++;
        foreach (var r in itemsSold.Where(r => r.LineType == "Deal"))
        {
            ws.Cell(row, 1).Value = r.Name;
            ws.Cell(row, 2).Value = r.TotalQuantity;
            ws.Cell(row, 3).Value = r.TotalRevenue;
            row++;
        }
        ws.Columns().AdjustToContents();
    }

    private static void BuildBreakdownSheet(XLWorkbook wb, List<ItemsSoldBreakdownRow> breakdown)
    {
        var ws = wb.Worksheets.Add("Item Breakdown (incl Deals)");
        string[] header = { "Item", "Unit", "Standalone Qty", "Standalone Revenue", "Qty via Deals", "Combined Qty" };
        for (var i = 0; i < header.Length; i++) ws.Cell(1, i + 1).Value = header[i];

        var row = 2;
        foreach (var r in breakdown)
        {
            ws.Cell(row, 1).Value = r.ItemName;
            ws.Cell(row, 2).Value = r.Unit;
            ws.Cell(row, 3).Value = r.StandaloneQty;
            ws.Cell(row, 4).Value = r.StandaloneRevenue;
            ws.Cell(row, 5).Value = r.DealComponentQty;
            ws.Cell(row, 6).Value = r.CombinedQty;
            row++;
        }
        ws.Row(1).Style.Font.Bold = true;
        ws.Columns().AdjustToContents();
    }

    private static void BuildLedgerSheet(XLWorkbook wb, List<DailyInventoryLedgerRow> ledger)
    {
        var ws = wb.Worksheets.Add("Daily Inventory Ledger");
        string[] header = { "Date", "Item", "Unit", "Bought", "Used", "Remaining" };
        for (var i = 0; i < header.Length; i++) ws.Cell(1, i + 1).Value = header[i];

        var row = 2;
        foreach (var r in ledger)
        {
            ws.Cell(row, 1).Value = r.LedgerDate;
            ws.Cell(row, 2).Value = r.ItemName;
            ws.Cell(row, 3).Value = r.Unit;
            ws.Cell(row, 4).Value = r.Bought;
            ws.Cell(row, 5).Value = r.Used;
            if (r.Remaining.HasValue) ws.Cell(row, 6).Value = r.Remaining.Value;
            row++;
        }
        ws.Row(1).Style.Font.Bold = true;
        ws.Columns().AdjustToContents();
    }

    private static void BuildPurchasesVsSalesSheet(XLWorkbook wb, List<PurchasesSummaryRow> purchases, List<ItemsSoldRow> itemsSold)
    {
        var ws = wb.Worksheets.Add("Purchases vs Sales");
        var row = 1;
        ws.Cell(row++, 1).Value = "Stuff Bought";
        ws.Cell(row, 1).Value = "Item"; ws.Cell(row, 2).Value = "Qty"; ws.Cell(row, 3).Value = "Cost";
        row++;
        decimal totalCost = 0;
        foreach (var r in purchases)
        {
            ws.Cell(row, 1).Value = r.ItemName;
            ws.Cell(row, 2).Value = r.TotalQuantity;
            ws.Cell(row, 3).Value = r.TotalCost;
            totalCost += r.TotalCost;
            row++;
        }
        row++;
        ws.Cell(row++, 1).Value = "Stuff Sold";
        ws.Cell(row, 1).Value = "Name"; ws.Cell(row, 2).Value = "Qty"; ws.Cell(row, 3).Value = "Revenue";
        row++;
        decimal totalRevenue = 0;
        foreach (var r in itemsSold)
        {
            ws.Cell(row, 1).Value = r.Name;
            ws.Cell(row, 2).Value = r.TotalQuantity;
            ws.Cell(row, 3).Value = r.TotalRevenue;
            totalRevenue += r.TotalRevenue;
            row++;
        }
        row++;
        ws.Cell(row, 1).Value = "TOTAL"; ws.Cell(row, 2).Value = "Cost"; ws.Cell(row, 3).Value = totalCost;
        row++;
        ws.Cell(row, 2).Value = "Revenue"; ws.Cell(row, 3).Value = totalRevenue;
        row++;
        ws.Cell(row, 2).Value = "Profit"; ws.Cell(row, 3).Value = totalRevenue - totalCost;
        ws.Columns().AdjustToContents();
    }
}
