using System.Text;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;
using TheatreAds.Api.Entities;

namespace TheatreAds.Api.Services;

public class ExcelService
{
    private readonly AppDbContext _db;

    public ExcelService(AppDbContext db)
    {
        _db = db;
    }

    public byte[] ExportTheatresToExcel(IEnumerable<TheatreDto> theatres)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Theatres");

        var headers = new[]
        {
            "Theatre Code", "Theatre Name", "Cinema Chain", "State", "City",
            "Address", "PIN Code", "Screens", "Available Formats",
            "Contact Person", "Contact Number", "Email", "Status"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0f172a");
            cell.Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var t in theatres)
        {
            ws.Cell(row, 1).Value = t.TheatreCode;
            ws.Cell(row, 2).Value = t.Name;
            ws.Cell(row, 3).Value = t.CinemaChain ?? "";
            ws.Cell(row, 4).Value = t.StateName;
            ws.Cell(row, 5).Value = t.CityName;
            ws.Cell(row, 6).Value = t.Address;
            ws.Cell(row, 7).Value = t.PinCode;
            ws.Cell(row, 8).Value = t.NumberOfScreens;
            ws.Cell(row, 9).Value = string.Join(", ", t.Formats.Select(f => f.Name));
            ws.Cell(row, 10).Value = t.ContactPerson ?? "";
            ws.Cell(row, 11).Value = t.ContactNumber ?? "";
            ws.Cell(row, 12).Value = t.Email ?? "";
            ws.Cell(row, 13).Value = t.IsActive ? "Active" : "Inactive";
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] GenerateTheatreTemplateExcel()
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("TheatreTemplate");

        var headers = new[]
        {
            "TheatreName*", "CinemaChain", "State*", "City*", "Address*", "PinCode*",
            "NumberOfScreens*", "Formats (comma-separated)", "ContactPerson", "ContactNumber", "Email", "Status (Active/Inactive)"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1e293b");
            cell.Style.Font.FontColor = XLColor.White;
        }

        ws.Cell(2, 1).Value = "PVR Phoenix Marketcity";
        ws.Cell(2, 2).Value = "PVR INOX";
        ws.Cell(2, 3).Value = "Maharashtra";
        ws.Cell(2, 4).Value = "Mumbai";
        ws.Cell(2, 5).Value = "LBS Marg, Kurla West";
        ws.Cell(2, 6).Value = "400070";
        ws.Cell(2, 7).Value = 14;
        ws.Cell(2, 8).Value = "On-Screen Cinema Advertising, Slide Advertising, Video Advertising, Lobby Advertising";
        ws.Cell(2, 9).Value = "Rajesh Verma";
        ws.Cell(2, 10).Value = "9820112233";
        ws.Cell(2, 11).Value = "kurla@pvr-sample.in";
        ws.Cell(2, 12).Value = "Active";

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public async Task<BulkUploadResultDto> ImportTheatresAsync(Stream stream, string fileName)
    {
        var result = new BulkUploadResultDto();
        var rows = new List<string[]>();

        if (fileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
        {
            using var reader = new StreamReader(stream, Encoding.UTF8);
            bool isFirst = true;
            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (isFirst) { isFirst = false; continue; }
                rows.Add(ParseCsvLine(line));
            }
        }
        else
        {
            using var wb = new XLWorkbook(stream);
            var ws = wb.Worksheets.First();
            var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
            for (int r = 2; r <= lastRow; r++)
            {
                var nameVal = ws.Cell(r, 1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(nameVal)) continue;

                var cols = new string[12];
                for (int c = 1; c <= 12; c++)
                    cols[c - 1] = ws.Cell(r, c).GetString().Trim();
                rows.Add(cols);
            }
        }

        result.TotalRows = rows.Count;
        if (rows.Count == 0)
        {
            result.Errors.Add("No data rows found in the uploaded file.");
            return result;
        }

        var allFormats = await _db.AdvertisingFormats.ToListAsync();
        var existingCount = await _db.Theatres.CountAsync();
        int nextSeq = existingCount + 1;

        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            int rowNum = i + 2;
            string getCol(int idx) => idx < r.Length ? r[idx].Trim() : string.Empty;

            var name = getCol(0);
            var chain = getCol(1);
            var stateName = getCol(2);
            var cityName = getCol(3);
            var address = getCol(4);
            var pinCode = getCol(5);
            var screensRaw = getCol(6);
            var formatsRaw = getCol(7);
            var contactPerson = getCol(8);
            var contactNumber = getCol(9);
            var email = getCol(10);
            var statusRaw = getCol(11);

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(stateName) ||
                string.IsNullOrWhiteSpace(cityName) || string.IsNullOrWhiteSpace(address))
            {
                result.SkippedCount++;
                result.Errors.Add($"Row {rowNum}: TheatreName, State, City, and Address are required.");
                continue;
            }

            if (!int.TryParse(screensRaw, out var screens) || screens < 1)
                screens = 1;

            // Find or create State
            var state = await _db.States.FirstOrDefaultAsync(s => s.Name.ToLower() == stateName.ToLower());
            if (state == null)
            {
                state = new State { Name = stateName, IsActive = true };
                _db.States.Add(state);
                await _db.SaveChangesAsync();
            }

            // Find or create City
            var city = await _db.Cities.FirstOrDefaultAsync(c => c.StateId == state.Id && c.Name.ToLower() == cityName.ToLower());
            if (city == null)
            {
                city = new City { StateId = state.Id, Name = cityName, IsActive = true };
                _db.Cities.Add(city);
                await _db.SaveChangesAsync();
            }

            // Generate unique TheatreCode
            string theatreCode;
            do
            {
                theatreCode = $"TH-{nextSeq:D4}";
                nextSeq++;
            } while (await _db.Theatres.AnyAsync(t => t.TheatreCode == theatreCode));

            bool isActive = !string.Equals(statusRaw, "Inactive", StringComparison.OrdinalIgnoreCase);

            var theatre = new Theatre
            {
                TheatreCode = theatreCode,
                Name = name,
                CinemaChain = string.IsNullOrWhiteSpace(chain) ? null : chain,
                StateId = state.Id,
                CityId = city.Id,
                Address = address,
                PinCode = string.IsNullOrWhiteSpace(pinCode) || pinCode.Trim('0').Length == 0 ? string.Empty : pinCode,
                NumberOfScreens = screens,
                ContactPerson = string.IsNullOrWhiteSpace(contactPerson) ? null : contactPerson,
                ContactNumber = string.IsNullOrWhiteSpace(contactNumber) ? null : contactNumber,
                Email = string.IsNullOrWhiteSpace(email) ? null : email,
                IsActive = isActive
            };

            _db.Theatres.Add(theatre);
            await _db.SaveChangesAsync();

            var formatNames = string.IsNullOrWhiteSpace(formatsRaw)
                ? new[] { "On-Screen Cinema Advertising" }
                : formatsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var fn in formatNames)
            {
                var fmt = allFormats.FirstOrDefault(f => f.Name.Equals(fn, StringComparison.OrdinalIgnoreCase));
                if (fmt != null)
                {
                    _db.TheatreAdvertisingFormats.Add(new TheatreAdvertisingFormat
                    {
                        TheatreId = theatre.Id,
                        AdvertisingFormatId = fmt.Id
                    });
                }
            }

            await _db.SaveChangesAsync();
            result.ImportedCount++;
        }

        return result;
    }

    public byte[] ExportEnquiriesToExcel(IEnumerable<EnquiryListItemDto> enquiries)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Enquiries");

        var headers = new[]
        {
            "Enquiry ID", "Date", "Customer Name", "Mobile Number", "Email ID",
            "State", "City", "Selected Theatres", "Ad Duration (Sec)",
            "Campaign From", "Campaign To", "Duration (Days)", "Status", "Assigned To", "Latest Quote (INR)"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0f172a");
            cell.Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var e in enquiries)
        {
            ws.Cell(row, 1).Value = e.EnquiryCode;
            ws.Cell(row, 2).Value = e.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            ws.Cell(row, 3).Value = e.CustomerName;
            ws.Cell(row, 4).Value = e.MobileNumber;
            ws.Cell(row, 5).Value = e.Email;
            ws.Cell(row, 6).Value = e.StateName;
            ws.Cell(row, 7).Value = e.CityName;
            ws.Cell(row, 8).Value = e.SelectedTheatresSummary;
            ws.Cell(row, 9).Value = e.AdDurationSeconds.HasValue ? $"{e.AdDurationSeconds} sec" : e.AdvertisingFormatName;
            ws.Cell(row, 10).Value = e.CampaignFromDate.ToString("yyyy-MM-dd");
            ws.Cell(row, 11).Value = e.CampaignToDate.ToString("yyyy-MM-dd");
            ws.Cell(row, 12).Value = e.DurationDays;
            ws.Cell(row, 13).Value = e.Status;
            ws.Cell(row, 14).Value = e.AssignedStaffName ?? "Unassigned";
            ws.Cell(row, 15).Value = e.LatestQuotationAmount.HasValue ? e.LatestQuotationAmount.Value : 0;
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportCustomersToExcel(IEnumerable<CustomerProfileDto> customers)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Customers");

        var headers = new[]
        {
            "Customer Name", "Mobile Number", "Email", "Billing / GST Company",
            "GST Number", "Invoice Address", "Total Enquiries", "Last Enquiry Date"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0f172a");
            cell.Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var c in customers)
        {
            ws.Cell(row, 1).Value = c.CustomerName;
            ws.Cell(row, 2).Value = c.MobileNumber;
            ws.Cell(row, 3).Value = c.Email;
            ws.Cell(row, 4).Value = c.GstCompanyName ?? c.CompanyName ?? "";
            ws.Cell(row, 5).Value = c.GstNumber ?? "";
            ws.Cell(row, 6).Value = c.InvoiceAddress ?? "";
            ws.Cell(row, 7).Value = c.TotalEnquiries;
            ws.Cell(row, 8).Value = c.LastEnquiryAt?.ToString("yyyy-MM-dd") ?? "";
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportReportToExcel(ReportResultDto report)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Report");

        ws.Cell(1, 1).Value = report.ReportTitle;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Cell(2, 1).Value = $"Generated: {report.GeneratedAt:yyyy-MM-dd HH:mm} UTC";

        int headerRow = 4;
        for (int i = 0; i < report.Headers.Count; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = report.Headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0f172a");
            cell.Style.Font.FontColor = XLColor.White;
        }

        for (int r = 0; r < report.Rows.Count; r++)
        {
            var rowData = report.Rows[r];
            for (int c = 0; c < rowData.Count; c++)
            {
                ws.Cell(headerRow + 1 + r, c + 1).Value = rowData[c];
            }
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private static string[] ParseCsvLine(string line)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (ch == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (ch == ',' && !inQuotes)
            {
                values.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }
        values.Add(current.ToString());
        return values.ToArray();
    }
}
