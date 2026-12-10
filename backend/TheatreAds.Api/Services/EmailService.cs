using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using TheatreAds.Api.Data;
using TheatreAds.Api.Entities;

namespace TheatreAds.Api.Services;

public class EmailService
{
    private readonly AppDbContext _db;
    private readonly IDataProtector _protector;
    private readonly ILogger<EmailService> _logger;
    private readonly IWebHostEnvironment _env;

    public EmailService(
        AppDbContext db,
        IDataProtectionProvider dataProtectionProvider,
        ILogger<EmailService> logger,
        IWebHostEnvironment env)
    {
        _db = db;
        _protector = dataProtectionProvider.CreateProtector("TheatreAds.EmailSettings.SmtpPassword.v1");
        _logger = logger;
        _env = env;
    }

    public string EncryptPassword(string plainText) =>
        string.IsNullOrEmpty(plainText) ? string.Empty : _protector.Protect(plainText);

    public string DecryptPassword(string encrypted)
    {
        if (string.IsNullOrEmpty(encrypted)) return string.Empty;
        try
        {
            return _protector.Unprotect(encrypted);
        }
        catch
        {
            return string.Empty;
        }
    }

    public async Task<(bool adminSent, bool customerSent)> SendNewEnquiryNotificationsAsync(Enquiry enquiry)
    {
        var settings = await _db.EmailSettings.FirstOrDefaultAsync();
        if (settings == null || string.IsNullOrWhiteSpace(settings.SmtpHost) || settings.SmtpHost == "smtp.example.com")
        {
            _logger.LogInformation("SMTP is not configured with a live host; skipping outgoing emails for enquiry {EnquiryCode}.", enquiry.EnquiryCode);
            return (false, false);
        }

        var theatreListHtml = string.Join("", enquiry.EnquiryTheatres.Select(et =>
            $"<li><strong>{WebUtility.HtmlEncode(et.Theatre.Name)}</strong> ({WebUtility.HtmlEncode(et.Theatre.CinemaChain ?? "Independent")}) - {WebUtility.HtmlEncode(et.Theatre.City.Name)}, {WebUtility.HtmlEncode(et.Theatre.State.Name)}</li>"));

        bool adminSent = false;
        if (!string.IsNullOrWhiteSpace(settings.AdminNotificationEmail))
        {
            var adminHtml = $@"
                <div style='font-family:Segoe UI,Arial,sans-serif;max-width:640px;margin:auto;border:1px solid #e2e8f0;border-radius:8px;overflow:hidden'>
                    <div style='background:#0f172a;color:#f8fafc;padding:20px 24px'>
                        <h2 style='margin:0;color:#f59e0b'>New Theatre Advertising Enquiry</h2>
                        <p style='margin:6px 0 0;font-size:14px'>Enquiry ID: <strong>{WebUtility.HtmlEncode(enquiry.EnquiryCode)}</strong></p>
                    </div>
                    <div style='padding:24px;color:#1e293b;line-height:1.6'>
                        <p><strong>Customer / Company:</strong> {WebUtility.HtmlEncode(enquiry.Customer.CustomerName)}</p>
                        <p><strong>Mobile:</strong> {WebUtility.HtmlEncode(enquiry.Customer.MobileNumber)} | <strong>Email:</strong> {WebUtility.HtmlEncode(enquiry.Customer.Email)}</p>
                        <p><strong>Location:</strong> {WebUtility.HtmlEncode(enquiry.City.Name)}, {WebUtility.HtmlEncode(enquiry.State.Name)}</p>
                        <p><strong>Ad Spot Duration:</strong> {(enquiry.AdDurationSeconds.HasValue ? $"{enquiry.AdDurationSeconds} Sec" : "Standard")}</p>
                        <p><strong>Campaign Period:</strong> {enquiry.CampaignFromDate:dd MMM yyyy} to {enquiry.CampaignToDate:dd MMM yyyy} ({enquiry.DurationDays} days)</p>
                        <p><strong>Selected Theatres:</strong></p>
                        <ul>{theatreListHtml}</ul>
                        <p><strong>Requirements:</strong> {WebUtility.HtmlEncode(enquiry.Message ?? "None specified")}</p>
                    </div>
                </div>";

            adminSent = await SendEmailInternalAsync(
                settings,
                settings.AdminNotificationEmail,
                $"New Rate Enquiry [{enquiry.EnquiryCode}] - {enquiry.Customer.CustomerName}",
                adminHtml);
        }

        bool customerSent = false;
        if (settings.SendCustomerAcknowledgement && !string.IsNullOrWhiteSpace(enquiry.Customer.Email))
        {
            var customerHtml = $@"
                <div style='font-family:Segoe UI,Arial,sans-serif;max-width:640px;margin:auto;border:1px solid #e2e8f0;border-radius:8px;overflow:hidden'>
                    <div style='background:#0f172a;color:#f8fafc;padding:20px 24px'>
                        <h2 style='margin:0;color:#f59e0b'>Thank You for Your Advertising Enquiry</h2>
                        <p style='margin:6px 0 0;font-size:14px'>Reference ID: <strong>{WebUtility.HtmlEncode(enquiry.EnquiryCode)}</strong></p>
                    </div>
                    <div style='padding:24px;color:#1e293b;line-height:1.6'>
                        <p>Dear {WebUtility.HtmlEncode(enquiry.Customer.CustomerName)},</p>
                        <p>We have received your theatre advertising rate enquiry for <strong>{WebUtility.HtmlEncode(enquiry.City.Name)}, {WebUtility.HtmlEncode(enquiry.State.Name)}</strong>.</p>
                        <p><strong>Format:</strong> {WebUtility.HtmlEncode(enquiry.AdvertisingFormat.Name)}<br/>
                        <strong>Campaign Dates:</strong> {enquiry.CampaignFromDate:dd MMM yyyy} to {enquiry.CampaignToDate:dd MMM yyyy} ({enquiry.DurationDays} days)</p>
                        <p><strong>Selected Theatres:</strong></p>
                        <ul>{theatreListHtml}</ul>
                        <p>Our media planning team is reviewing screen availability and will share a customized rate quotation with you shortly.</p>
                        <p><strong>Track Your Enquiry Status Online:</strong><br/>
                        User ID: <strong>{WebUtility.HtmlEncode(enquiry.Customer.MobileNumber)}</strong><br/>
                        Default Password: <strong>{WebUtility.HtmlEncode(enquiry.Customer.MobileNumber)}</strong></p>
                        <p style='margin-top:20px'>Warm regards,<br/><strong>{WebUtility.HtmlEncode(settings.SenderName)}</strong></p>
                    </div>
                </div>";

            customerSent = await SendEmailInternalAsync(
                settings,
                enquiry.Customer.Email,
                $"Enquiry Confirmation [{enquiry.EnquiryCode}] - {settings.SenderName}",
                customerHtml);
        }

        return (adminSent, customerSent);
    }

    public async Task<bool> SendQuotationEmailAsync(Enquiry enquiry, Quotation quotation)
    {
        var settings = await _db.EmailSettings.FirstOrDefaultAsync();
        if (settings == null || string.IsNullOrWhiteSpace(settings.SmtpHost) || settings.SmtpHost == "smtp.example.com")
            return false;

        var html = $@"
            <div style='font-family:Segoe UI,Arial,sans-serif;max-width:640px;margin:auto;border:1px solid #e2e8f0;border-radius:8px;overflow:hidden'>
                <div style='background:#0f172a;color:#f8fafc;padding:20px 24px'>
                    <h2 style='margin:0;color:#f59e0b'>Cinema Advertising Quotation</h2>
                    <p style='margin:6px 0 0;font-size:14px'>Quotation #: <strong>{WebUtility.HtmlEncode(quotation.QuotationNumber)}</strong> | Enquiry: <strong>{WebUtility.HtmlEncode(enquiry.EnquiryCode)}</strong></p>
                </div>
                <div style='padding:24px;color:#1e293b;line-height:1.6'>
                    <p>Dear {WebUtility.HtmlEncode(enquiry.Customer.CustomerName)},</p>
                    <p>Please find below the quotation details for your cinema advertising campaign:</p>
                    <p><strong>Location:</strong> {WebUtility.HtmlEncode(enquiry.City.Name)}, {WebUtility.HtmlEncode(enquiry.State.Name)}<br/>
                    <strong>Format:</strong> {WebUtility.HtmlEncode(enquiry.AdvertisingFormat.Name)}<br/>
                    <strong>Campaign Period:</strong> {enquiry.CampaignFromDate:dd MMM yyyy} to {enquiry.CampaignToDate:dd MMM yyyy} ({enquiry.DurationDays} days)<br/>
                    <strong>Quoted Amount:</strong> {WebUtility.HtmlEncode(quotation.Currency)} {quotation.Amount:N2}</p>
                    {(string.IsNullOrWhiteSpace(quotation.Notes) ? "" : $"<p><strong>Notes:</strong> {WebUtility.HtmlEncode(quotation.Notes)}</p>")}
                    <p>Please reply to this email or contact our team to confirm your booking.</p>
                    <p>Regards,<br/><strong>{WebUtility.HtmlEncode(settings.SenderName)}</strong></p>
                </div>
            </div>";

        string? attachmentFullPath = null;
        if (!string.IsNullOrWhiteSpace(quotation.PdfFilePath))
        {
            var rel = quotation.PdfFilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var candidate = Path.Combine(_env.WebRootPath, rel);
            if (File.Exists(candidate))
                attachmentFullPath = candidate;
        }

        return await SendEmailInternalAsync(
            settings,
            enquiry.Customer.Email,
            $"Quotation {quotation.QuotationNumber} for Enquiry {enquiry.EnquiryCode}",
            html,
            attachmentFullPath);
    }

    public async Task<(bool success, string message)> SendTestEmailAsync(string recipientEmail)
    {
        var settings = await _db.EmailSettings.FirstOrDefaultAsync();
        if (settings == null || string.IsNullOrWhiteSpace(settings.SmtpHost) || settings.SmtpHost == "smtp.example.com")
            return (false, "Please configure a valid SMTP host and save settings before sending a test email.");

        var ok = await SendEmailInternalAsync(
            settings,
            recipientEmail,
            $"SMTP Test - {settings.SenderName}",
            "<p>This is a test email from your Theatre Advertising Admin Panel confirming SMTP settings are working.</p>");

        return ok
            ? (true, $"Test email successfully sent to {recipientEmail}.")
            : (false, "Failed to send test email. Please verify SMTP host, port, SSL, username, and password.");
    }

    private async Task<bool> SendEmailInternalAsync(
        EmailSetting settings,
        string toEmail,
        string subject,
        string htmlBody,
        string? attachmentPath = null)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlBody };
            if (!string.IsNullOrWhiteSpace(attachmentPath) && File.Exists(attachmentPath))
            {
                await builder.Attachments.AddAsync(attachmentPath);
            }
            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            client.Timeout = 10000;
            var socketOptions = settings.EnableSsl
                ? (settings.SmtpPort == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls)
                : SecureSocketOptions.Auto;

            await client.ConnectAsync(settings.SmtpHost, settings.SmtpPort, socketOptions);

            if (!string.IsNullOrWhiteSpace(settings.Username))
            {
                var pwd = DecryptPassword(settings.EncryptedPassword);
                await client.AuthenticateAsync(settings.Username, pwd);
            }

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMTP send failed to {Recipient} via {Host}:{Port}", toEmail, settings.SmtpHost, settings.SmtpPort);
            return false;
        }
    }
}
