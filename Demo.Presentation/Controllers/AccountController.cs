using Demo.DataAccess.Models.IdentityModels;
using Demo.Presentation.Utilities;
using Demo.Presentation.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
//using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace Demo.Presentation.Controllers
{
    public class AccountController(UserManager<ApplicationUser> _userManager , SignInManager<ApplicationUser> _signInManager) : Controller
    {


        #region Register
        [HttpGet]
        public IActionResult Register() => View();


        //P@ssw0rd
        [HttpPost]
        public IActionResult Register(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid) return View(registerViewModel);
          
            ApplicationUser user = new ApplicationUser()
            {
                FirstName= registerViewModel.FirstName,
                LastName= registerViewModel.LastName,
                UserName= registerViewModel.Username,
                Email = registerViewModel.Email
            };
            var result = _userManager.CreateAsync(user , registerViewModel.Password).Result;

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Login));
            }
            else
            {
                foreach(var error in  result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(registerViewModel);
            }
        }
        #endregion

        #region Login
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return View(loginViewModel);
            var user = _userManager.FindByEmailAsync(loginViewModel.Email).Result;  
            if(user is null)
            {
                ModelState.AddModelError(string.Empty, "User Not Found");
            }
            var result = _signInManager.PasswordSignInAsync(user, loginViewModel.Password,loginViewModel.RememberMe,false).Result;
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index),"Home");
            }
            if(result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Sorry,Your Account Is Locked!");
            }
            if (result.IsNotAllowed)
            {
                ModelState.AddModelError(string.Empty, "Sorry,Your Account Is Not Confimed!");

            }
            return View(loginViewModel);

        }
        #endregion

        #region SignOut
        public ActionResult SignOut()
        {
            _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region Forget Password and reset Password 

        //to get view (Recover Email) to sure you are arleady Existing User
        [HttpGet]
        public IActionResult ForgetPassword() => View();

        //to make a URL (that go to view to enter new password) and send it to the user's email
        [HttpPost]
        public IActionResult SendResetPasswordLink(ForgetPasswordViewModel forgetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = _userManager.FindByEmailAsync(forgetPasswordViewModel.Email).Result;
                if (user is not null)
                {
                    //email -> forgetPasswordViewModel.Email
                    //token -> Generate New Token
                    var Token = _userManager.GeneratePasswordResetTokenAsync(user).Result;
                    //baseURL(protocol,Host)/Controller/Action? email & token
                    var resetPasswordLink = Url.Action("ResetPassword", "Account", new { email = forgetPasswordViewModel.Email, token = Token }, Request.Scheme);
                    
                    var email = new Email()
                    {
                        To = forgetPasswordViewModel.Email,
                        Subject = "Reset Your Password",
                        Body = resetPasswordLink
                    };
                    EmailSettings.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInbox));
                }
            }
            ModelState.AddModelError(String.Empty, "Invalid Operation!!");
            return View(nameof(ForgetPassword), forgetPasswordViewModel);
        }

        //get view tell him (go to your inbox to check the mail)
        [HttpGet]
        public IActionResult CheckYourInbox() => View();

        //get view that contain a form (new Password , Confirm new Password)
        [HttpGet]
        public IActionResult ResetPassword(string email , string token)
        {
            TempData["Email"] = email;
            TempData["Token"] = token;
            return View();
        }

        //to reset the user's password in database and forward to a login page to sign in again
        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = _userManager.FindByEmailAsync(TempData["Email"] as string??string.Empty).Result;
                if (user != null)
                {
                 var result =_userManager.ResetPasswordAsync(user , TempData["Token"] as string ??string.Empty, resetPasswordViewModel.Password).Result;
                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Login));
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }       
            }
            return View(resetPasswordViewModel);  
        }

        //Pa$$w0rd
        #endregion
    }
}
