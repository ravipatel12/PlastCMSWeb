using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.IO;
using System.Text.RegularExpressions;
using MVPClassLib.General;
using System.Text;
//using Google.Apis.Auth.OAuth2;
using System.Threading;
//using Google.Apis.Util.Store;
//using MimeKit;

//using MailKit.Security;
using System.Security.Authentication;

/// <summary>
/// Summary description for Mailer
/// </summary>
public class Mailer
{
    public static void SendMail(string toMail, string strSubject, string strHtml)
    {
        //SendMail(toMail, strSubject, strHtml, ConfigurationManager.AppSettings["MailCC"]);
    }
    public static void SendMail(string toMail, string strSubject, string strHtml, string strCC, string FromMail,
                               string MailUser, string Password, string MailServer, string Port)
    {
        SendMail(toMail, strSubject, strHtml, strCC, FromMail, MailUser, Password, MailServer, Port, null);
    }
    public static void SendMail(string toMail, string strSubject, string strHtml, string strCC, string FromMail,
                               string MailUser, string Password, string MailServer, string Port, string[] AttachFiles)
    {
        string HallMail = "";
        MailMessage mm = new MailMessage();
        SmtpClient sc = new SmtpClient(MailServer);
        sc.UseDefaultCredentials = false;
        sc.Credentials = new NetworkCredential(MailUser, Password);
        sc.Port = Convert.ToInt32(Port);
        //        sc.Host = MailServer;
        mm.From = new MailAddress(FromMail);
        if (HallMail != "")
        {
            mm.To.Add(new MailAddress(HallMail));
        }
        if (toMail != "")
        {
            foreach (string addr in toMail.Split(','))
            {
                bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                if (isValidToEmail)
                {
                    mm.To.Add(new MailAddress(addr));
                }
            }
        }
        if (AttachFiles != null && AttachFiles.Length > 0)
        {
            foreach (string FName in AttachFiles)
            {
                mm.Attachments.Add(new Attachment(FName));
            }
        }
        if (string.IsNullOrEmpty(strCC) == false)
        {
            foreach (string addr in strCC.Split(','))
            {
                mm.CC.Add(new MailAddress(addr));
            }
        }
        //mm.Bcc.Add(new MailAddress("plastivisioninfo@smart-exhibitions.com"));
        mm.Subject = strSubject;
        Literal ltr = new Literal();
        ltr.Text = strHtml;
        mm.Body = ltr.Text;
        mm.IsBodyHtml = true;
        sc.Send(mm);
    }
    public Mailer()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public static string SendPageAsMail(string strQueryString)
    {
        var context = HttpContext.Current;
        StringWriter sw = new StringWriter();
        context.Server.Execute(context.Request.ApplicationPath + "/" + strQueryString, sw);
        return sw.ToString();
    }
    public static void SendMail1(string toMail, string strSubject, string strHtml, string strCC, string FromMail,
                              string MailUser, string Password, string MailServer, string Port, string AttachFile, bool EnableSSL = false, string StrJsonFileName = "")
    {
        if (StrJsonFileName.ToString().Length == 0)
        {


            string HallMail = "";
            MailMessage mm = new MailMessage();
            SmtpClient sc = new SmtpClient(MailServer);
            sc.UseDefaultCredentials = false;
            sc.EnableSsl = EnableSSL;
            sc.Credentials = new NetworkCredential(MailUser, Password);

            sc.Port = Convert.ToInt32(Port);
            //        sc.Host = MailServer;
            mm.From = new MailAddress(FromMail);
            if (HallMail != "")
            {
                mm.To.Add(new MailAddress(HallMail));
            }
            if (toMail != "")
            {
                foreach (string addr in toMail.Split(','))
                {
                    bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                    if (isValidToEmail)
                    {
                        mm.To.Add(new MailAddress(addr));
                    }
                }
            }


            if (string.IsNullOrEmpty(strCC) == false)
            {
                foreach (string addr in strCC.Split(','))
                {
                    mm.CC.Add(new MailAddress(addr));
                }
            }
            //mm.Bcc.Add(new MailAddress("plastivisioninfo@smart-exhibitions.com"));
            mm.Subject = strSubject;
            Literal ltr = new Literal();
            ltr.Text = strHtml;
            mm.Body = ltr.Text;
            mm.IsBodyHtml = true;
            if (string.IsNullOrEmpty(AttachFile) == false)
                mm.Attachments.Add(new Attachment(AttachFile));
            mm.BodyEncoding = UTF8Encoding.UTF8;
            //mm.Attachments.Add(new Attachment(AttachFile));
            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
            try
            {
                sc.Send(mm);
                foreach (Attachment att in mm.Attachments)
                {
                    att.Dispose();
                }
                mm.Attachments.Dispose();
            }
            catch (Exception ex)
            {

                foreach (Attachment att in mm.Attachments)
                {
                    att.Dispose();
                }
                mm.Attachments.Dispose();
                throw (ex);
            }
        }
        else
        {
            var email = FromMail;
            //var send = sender;
            // Authenticate and get access token
            var credential = GetGmailCredential(StrJsonFileName);


            var token = credential.Token.AccessToken;
            DateTime tokenIssue = credential.Token.Issued;
            long? ExpireSec = credential.Token.ExpiresInSeconds;

            DateTime ExpireDatetime = tokenIssue.AddSeconds(Convert.ToDouble(ExpireSec));


            // Build email
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("", email));
            //message.To.Add(new MailboxAddress("Sajjan Goswami", "sajjan@plastemart.com"));

            if (toMail != "")
            {
                foreach (string addr in toMail.Split(','))
                {
                    bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                    if (isValidToEmail)
                    {
                        message.To.Add(new MailboxAddress("", addr));
                    }
                }
            }

            if (string.IsNullOrEmpty(strCC) == false)
            {
                foreach (string addr in strCC.Split(','))
                {
                    bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                    if (isValidToEmail)
                    {
                        message.Cc.Add(new MailboxAddress("", addr));
                    }
                }
            }

            //if (string.IsNullOrEmpty() == false)
            //{
            //    foreach (string addr in strBCCAddress.Split(','))
            //    {
            //        bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
            //        if (isValidToEmail)
            //        {
            //            message.Bcc.Add(new MailboxAddress("", addr));
            //        }
            //    }
            //}

            var html = new TextPart("html") { Text = strHtml };

            List<MimePart> attachments = new List<MimePart>();
            if (AttachFile != null)
            {
                foreach (var item in AttachFile)
                {
                    string filePath = item.ToString();

                    if (File.Exists(filePath))
                    {
                        var mimePart = new MimePart("application", "octet-stream")
                        {
                            Content = new MimeContent(File.OpenRead(filePath)),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                            ContentTransferEncoding = ContentEncoding.Base64,
                            FileName = Path.GetFileName(filePath)
                        };

                        attachments.Add(mimePart);
                    }
                }
            }
            /*
            var attachment = new MimePart("application", "pdf")
            {
                Content = new MimeContent(File.OpenRead(MailAttachment)),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = Path.GetFileName(attachment)
            };

           */

            var multipart = new Multipart("mixed");

            multipart.Add(html);
            //multipart.Add(attachment);

            foreach (var part in attachments)
            {
                multipart.Add(part);
            }

            message.Body = multipart;
            message.Subject = strSubject;


            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                client.SslProtocols = SslProtocols.Ssl3 | SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12;

                client.Connect(MailServer, Util.String2Int(Port), SecureSocketOptions.StartTls);
                if (ExpireDatetime <= DateTime.Now)
                {
                    credential.RefreshTokenAsync(CancellationToken.None).Wait();
                    token = credential.Token.AccessToken;
                }


                var oauth2 = new SaslMechanismOAuth2(email, token);
                client.Authenticate(oauth2);

                client.Send(message);
                //client.Disconnect(true);
                // Clear attachments
                message.Dispose();         // Dispose the message
                client.Disconnect(true);

            }
        }

    }

    public static void SendMail2(string toMail, string strSubject, string strHtml, string strCC, string FromMail,
                            string MailUser, string Password, string MailServer, string Port, string AttachFile, bool EnableSSL = false, string StrJsonFileName = "")
    {
        if (StrJsonFileName.ToString().Length == 0)
        {
            string HallMail = "";
            MailMessage mm = new MailMessage();
            SmtpClient sc = new SmtpClient(MailServer);
            sc.UseDefaultCredentials = false;
            sc.EnableSsl = EnableSSL;
            sc.Credentials = new NetworkCredential(MailUser, Password);

            sc.Port = Convert.ToInt32(Port);
            //        sc.Host = MailServer;
            mm.From = new MailAddress(FromMail);
            if (HallMail != "")
            {
                mm.To.Add(new MailAddress(HallMail));
            }
            if (toMail != "")
            {
                foreach (string addr in toMail.Split(','))
                {
                    bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                    if (isValidToEmail)
                    {
                        mm.To.Add(new MailAddress(addr));
                    }
                }
            }


            if (string.IsNullOrEmpty(strCC) == false)
            {
                foreach (string addr in strCC.Split(','))
                {
                    mm.CC.Add(new MailAddress(addr));
                }
            }
            //mm.Bcc.Add(new MailAddress("plastivisioninfo@smart-exhibitions.com"));
            mm.Subject = strSubject;
            Literal ltr = new Literal();
            ltr.Text = strHtml;
            mm.Body = ltr.Text;
            mm.IsBodyHtml = true;
            if (string.IsNullOrEmpty(AttachFile) == false && AttachFile.Length > 0)
            {
                foreach (string FName in AttachFile.Split(';'))
                {
                    mm.Attachments.Add(new Attachment(FName));
                }
            }
            //mm.Attachments.Add(new Attachment(AttachFile));

            mm.BodyEncoding = UTF8Encoding.UTF8;
            //mm.Attachments.Add(new Attachment(AttachFile));
            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
            try
            {
                sc.Send(mm);
                foreach (Attachment att in mm.Attachments)
                {
                    att.Dispose();
                }
                mm.Attachments.Dispose();
            }
            catch (Exception ex)
            {

                foreach (Attachment att in mm.Attachments)
                {
                    att.Dispose();
                }
                mm.Attachments.Dispose();
                throw (ex);
            }
        }
        else
        {
            var email = FromMail;
            //var send = sender;
            // Authenticate and get access token
            var credential = GetGmailCredential(StrJsonFileName);


            var token = credential.Token.AccessToken;
            DateTime tokenIssue = credential.Token.Issued;
            long? ExpireSec = credential.Token.ExpiresInSeconds;

            DateTime ExpireDatetime = tokenIssue.AddSeconds(Convert.ToDouble(ExpireSec));


            // Build email
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("", email));
            //message.To.Add(new MailboxAddress("Sajjan Goswami", "sajjan@plastemart.com"));

            if (toMail != "")
            {
                foreach (string addr in toMail.Split(','))
                {
                    bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                    if (isValidToEmail)
                    {
                        message.To.Add(new MailboxAddress("", addr));
                    }
                }
            }

            if (string.IsNullOrEmpty(strCC) == false)
            {
                foreach (string addr in strCC.Split(','))
                {
                    bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                    if (isValidToEmail)
                    {
                        message.Cc.Add(new MailboxAddress("", addr));
                    }
                }
            }

            //if (string.IsNullOrEmpty() == false)
            //{
            //    foreach (string addr in strBCCAddress.Split(','))
            //    {
            //        bool isValidToEmail = Regex.IsMatch(addr, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
            //        if (isValidToEmail)
            //        {
            //            message.Bcc.Add(new MailboxAddress("", addr));
            //        }
            //    }
            //}

            var html = new TextPart("html") { Text = strHtml };

            List<MimePart> attachments = new List<MimePart>();
            if (AttachFile != null)
            {
                foreach (var item in AttachFile)
                {
                    string filePath = item.ToString();

                    if (File.Exists(filePath))
                    {
                        var mimePart = new MimePart("application", "octet-stream")
                        {
                            Content = new MimeContent(File.OpenRead(filePath)),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                            ContentTransferEncoding = ContentEncoding.Base64,
                            FileName = Path.GetFileName(filePath)
                        };

                        attachments.Add(mimePart);
                    }
                }
            }
            /*
            var attachment = new MimePart("application", "pdf")
            {
                Content = new MimeContent(File.OpenRead(MailAttachment)),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = Path.GetFileName(attachment)
            };

           */

            var multipart = new Multipart("mixed");

            multipart.Add(html);
            //multipart.Add(attachment);

            foreach (var part in attachments)
            {
                multipart.Add(part);
            }

            message.Body = multipart;
            message.Subject = strSubject;


            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                client.SslProtocols = SslProtocols.Ssl3 | SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12;

                client.Connect(MailServer, Util.String2Int(Port), SecureSocketOptions.StartTls);
                if (ExpireDatetime <= DateTime.Now)
                {
                    credential.RefreshTokenAsync(CancellationToken.None).Wait();
                    token = credential.Token.AccessToken;
                }


                var oauth2 = new SaslMechanismOAuth2(email, token);
                client.Authenticate(oauth2);

                client.Send(message);
                //client.Disconnect(true);
                // Clear attachments
                message.Dispose();         // Dispose the message
                client.Disconnect(true);
                
            }
        }
    }

    static UserCredential GetGmailCredential(string strJsonFileName)
    {
        string credPath = strJsonFileName + "Token";
        strJsonFileName = strJsonFileName + ".json";
        using (var stream = new FileStream(strJsonFileName, FileMode.Open, FileAccess.Read))
        {


            return GoogleWebAuthorizationBroker.AuthorizeAsync(
                GoogleClientSecrets.FromStream(stream).Secrets,
                new[] { "https://mail.google.com/" },
                "user",
                CancellationToken.None,
                new FileDataStore(credPath, true)).Result;
        }
    }


}
