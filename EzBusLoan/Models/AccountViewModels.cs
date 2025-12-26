using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EzBusLoan.Models
{
    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ExternalLoginListViewModel
    {
        public string ReturnUrl { get; set; }
    }

    public class SendCodeViewModel
    {
        public string SelectedProvider { get; set; }
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }

    public class VerifyCodeViewModel
    {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }
        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Email")]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "FirstName")]
        public string FirstName { get; set; }

        [Display(Name = "Make")]
        public string Make { get; set; }

        [Display(Name = "Model")]
        public string vModel { get; set; }

        [Display(Name = "Mileage")]
        public string Mileage { get; set; }

        [Display(Name = "PassengerCount")]
        public string PassengerCount { get; set; }

        [Display(Name = "SalesPrice")]
        public string SalesPrice { get; set; }

        [Display(Name = "LocationOfBus")]
        public string LocationOfBus { get; set; }

        [Display(Name = "CityAndState")]
        public string CityAndState { get; set; }

        [Display(Name = "VNNumber")]
        public string VNNumber { get; set; }

        [Display(Name = "Type")]
        public string Type { get; set; }

        [Display(Name = "LastName")]
        public string LastName { get; set; }

       
        [Display(Name = "Phone")]
        public string Phone { get; set; }
        [Display(Name = "role")]
        public string UserRole { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }


        public int LAId { get; set; }
        public string LegalCompName { get; set; }
        public string TradeStyle { get; set; }
        public string YearEstablished { get; set; }
        public string FedralTextIdNumber { get; set; }
        public string LAAddress { get; set; }
        public string LACity { get; set; }
        public string LAState { get; set; }
        public string LAZipCode { get; set; }
        public string LACountry { get; set; }
        public string PersonToContact { get; set; }
        public string BussniesTelephone { get; set; }
        public string BusinesFax { get; set; }
        public string EntityType { get; set; }
        public string CurrentFleetSize { get; set; }
        public string AffilitedCompanies { get; set; }
        public string CompanyHistory { get; set; }
        public string ReasonForAcquisition { get; set; }

        public int IId { get; set; }
        public string InsuranceCompanyName { get; set; }
        public string Agent { get; set; }
        public string ITelephone { get; set; }

        public int GID { get; set; }
        public string PrincipalOwner { get; set; }
        public string Ownership { get; set; }
        public string Title { get; set; }
        public string SocialSecurityNumber { get; set; }
        public string gAddress { get; set; }
        public string gCity { get; set; }
        public string gState { get; set; }
        public string gZipcode { get; set; }

        public int CRID { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string CRContact { get; set; }
        public string CRTelephone { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}
