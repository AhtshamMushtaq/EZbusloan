using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using EzBusLoan.Models;
using SendGrid.Helpers.Mail;
using System.Net;
using System.Configuration;
using System.Net.Mail;
using System.Text;
using System.Web.Hosting;
using System.IO;

namespace EzBusLoan
{
    public class EmailService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your email service here to send an email.
            //return Task.FromResult(0);
            return configSendGridasync(message);
        }
        private async Task configSendGridasync(IdentityMessage message)
        {
            try
            {
                var body = string.Empty;
                if (message.Subject == "Reset Password")
                {
                    body = await EmailTemplate("ForgotPassword");
                    #region formatter
                    string text = string.Format("Please click on this link to {0}: {1}", message.Subject, message.Body);
                    string html = "To reset your Ez Bus Loan password <a href=\"" + message.Body + "\">click here </a><br/>";

                    html += HttpUtility.HtmlEncode(@"Or click on the copy the following link on the browser: " + message.Body);
                    #endregion

                    body = body.Replace("@ViewBag.Body", html);
                    body = body.Replace("@ViewBag.link", message.Body);
                }
                else
                {
                    body = await EmailTemplate("ConfirmAccount");
                    //string Buyername = BuyerFirstName + " " + payerLastName;
                    //string messageBuyer = "You have just placed an order for $" + amount + ". We have approved your account you can access the contact information of Booters and Hoppers Now. Login <a href='http://Ez Bus Loan.com/Account/Login'> here</a>.";

                    #region formatter
                    string text = string.Format("Please click on this link to {0}: {1}", message.Subject, message.Body);
                    string html = "To complete your Ez Bus Loan registration <a href=\"" + message.Body + "\">click here to verify</a><br/>";

                    html += HttpUtility.HtmlEncode(@"Or click on the copy the following link on the browser: " + message.Body);
                    #endregion

                    //body = body.Replace("@ViewBag.Body", CultureInfo.CurrentCulture.TextInfo.ToTitleCase(html));
                    //body = body.Replace("@ViewBag.link", CultureInfo.CurrentCulture.TextInfo.ToTitleCase(message.Body));

                    body = body.Replace("@ViewBag.Body", html);
                    body = body.Replace("@ViewBag.link", message.Body);
                }


                MailMessage msg = new MailMessage();
                msg.From = new MailAddress("support@boothop.com");
                // msg.From = new MailAddress("ayeshaamushtaque@gmail.com");
                msg.To.Add(new MailAddress(message.Destination));
                msg.Subject = message.Subject;
                //msg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(text, null, MediaTypeNames.Text.Plain));
                //msg.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(html, null, MediaTypeNames.Text.Html));
                msg.Body = body;
                msg.BodyEncoding = Encoding.ASCII;
                msg.IsBodyHtml = true;

                //SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", Convert.ToInt32(25));
                SmtpClient smtpClient = new SmtpClient("smtpout.secureserver.net", Convert.ToInt32(80));
                System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("support@boothop.com", "boothop12345");
                //System.Net.NetworkCredential credentials = new System.Net.NetworkCredential("ayeshaamushtaque@gmail.com", "bebb0bebb0");
                smtpClient.Timeout = 300000;
                smtpClient.Credentials = credentials;
                smtpClient.EnableSsl = false;
                smtpClient.Send(msg);
            }
            catch (Exception ex)
            {

            }
        }
        public static async Task<string> EmailTemplate(string template)
        {
            var templateFilePath = HostingEnvironment.MapPath("~/EmailTemplates/") + template + ".cshtml";
            StreamReader objstreamreaderfile = new StreamReader(templateFilePath);
            var body = await objstreamreaderfile.ReadToEndAsync();
            objstreamreaderfile.Close();
            return body;
        }
    }

    public class SmsService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your SMS service here to send a text message.
            return Task.FromResult(0);
        }
    }

    // Configure the application user manager used in this application. UserManager is defined in ASP.NET Identity and is used by the application.
    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> store)
            : base(store)
        {
        }

        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context) 
        {
            var manager = new ApplicationUserManager(new UserStore<ApplicationUser>(context.Get<ApplicationDbContext>()));
            // Configure validation logic for usernames
            manager.UserValidator = new UserValidator<ApplicationUser>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };

            // Configure validation logic for passwords
            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = false,
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = true,
            };

            // Configure user lockout defaults
            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;

            // Register two factor authentication providers. This application uses Phone and Emails as a step of receiving a code for verifying the user
            // You can write your own provider and plug it in here.
            manager.RegisterTwoFactorProvider("Phone Code", new PhoneNumberTokenProvider<ApplicationUser>
            {
                MessageFormat = "Your security code is {0}"
            });
            manager.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<ApplicationUser>
            {
                Subject = "Security Code",
                BodyFormat = "Your security code is {0}"
            });
            manager.EmailService = new EmailService();
            manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider = 
                    new DataProtectorTokenProvider<ApplicationUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }
            return manager;
        }
    }

    // Configure the application sign-in manager which is used in this application.
    public class ApplicationSignInManager : SignInManager<ApplicationUser, string>
    {
        public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
        }

        public override Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user)
        {
            return user.GenerateUserIdentityAsync((ApplicationUserManager)UserManager);
        }

        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
        {
            return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
        }
    }
}
