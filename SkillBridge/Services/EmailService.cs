using System.Net;
using System.Net.Mail;

namespace SkillBridge.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        // ✅ Send any email
        public async Task SendEmailAsync(
            string toEmail,
            string toName,
            string subject,
            string htmlBody)
        {
            try
            {
                var smtpHost =
                    _config["Email:SmtpHost"] ?? "smtp.gmail.com";

                var smtpPort =
                    int.Parse(_config["Email:SmtpPort"] ?? "587");

                var fromEmail =
                    _config["Email:FromEmail"] ?? "";

                var fromPass =
                    _config["Email:FromPassword"] ?? "";

                var fromName =
                    _config["Email:FromName"] ?? "SkillBridge";

                if (string.IsNullOrEmpty(fromEmail))
                    return;

                using var client =
                    new SmtpClient(smtpHost, smtpPort)
                    {
                        Credentials =
                            new NetworkCredential(
                                fromEmail,
                                fromPass),

                        EnableSsl = true
                    };

                var mail = new MailMessage
                {
                    From = new MailAddress(
                        fromEmail,
                        fromName),

                    Subject = subject,

                    Body = htmlBody,

                    IsBodyHtml = true
                };

                mail.To.Add(
                    new MailAddress(toEmail, toName));

                await client.SendMailAsync(mail);
            }
            catch
            {
                // ignore for now
            }
        }

        // ✅ Notify Tutor
        public async Task SendHelpRequestNotificationAsync(
            string tutorEmail,
            string tutorName,
            string learnerName,
            string skillName,
            string message)
        {
            var subject =
                $"[SkillBridge] New Help Request: {skillName}";

            var body = $@"
<div style='font-family:sans-serif;max-width:600px;margin:auto'>

    <div style='background:#7C3AED;padding:24px;border-radius:12px 12px 0 0'>
        <h2 style='color:#fff;margin:0'>
            SkillBridge
        </h2>
    </div>

    <div style='background:#fff;padding:28px;border:1px solid #e5e7eb;border-radius:0 0 12px 12px'>

        <p>
            Hi <strong>{tutorName}</strong>,
        </p>

        <p>
            <strong>{learnerName}</strong>
            has sent you a help request for
            <strong>{skillName}</strong>.
        </p>

        <div style='background:#F5F3FF;border-left:4px solid #7C3AED;padding:16px;border-radius:8px;margin:16px 0'>

            <p style='margin:0;color:#5B21B6'>
                <em>{message}</em>
            </p>

        </div>

        <a href='http://localhost:5000/requests'
           style='display:inline-block;background:#7C3AED;color:#fff;padding:12px 24px;border-radius:8px;text-decoration:none;margin-top:8px'>

            View Request

        </a>

        <p style='color:#9CA3AF;font-size:12px;margin-top:24px'>
            SkillBridge — Connect · Learn · Grow
        </p>

    </div>

</div>";

            await SendEmailAsync(
                tutorEmail,
                tutorName,
                subject,
                body);
        }

        // ✅ Notify Learner
        public async Task SendRequestAcceptedEmailAsync(
            string learnerEmail,
            string learnerName,
            string tutorName,
            string skillName)
        {
            var subject =
                "[SkillBridge] Your request was accepted!";

            var body = $@"
<div style='font-family:sans-serif;max-width:600px;margin:auto'>

    <div style='background:#059669;padding:24px;border-radius:12px 12px 0 0'>

        <h2 style='color:#fff;margin:0'>
            SkillBridge
        </h2>

    </div>

    <div style='background:#fff;padding:28px;border:1px solid #e5e7eb;border-radius:0 0 12px 12px'>

        <p>
            Hi <strong>{learnerName}</strong>,
        </p>

        <p>
            Great news!
            <strong>{tutorName}</strong>
            has accepted your help request for
            <strong>{skillName}</strong>.
        </p>

        <a href='http://localhost:5000/chat'
           style='display:inline-block;background:#059669;color:#fff;padding:12px 24px;border-radius:8px;text-decoration:none;margin-top:8px'>

            Start Chat

        </a>

        <p style='color:#9CA3AF;font-size:12px;margin-top:24px'>
            SkillBridge — Connect · Learn · Grow
        </p>

    </div>

</div>";

            await SendEmailAsync(
                learnerEmail,
                learnerName,
                subject,
                body);
        }
    }
}