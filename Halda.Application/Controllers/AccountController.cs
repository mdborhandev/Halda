using Halda.Application.Handler;
using Halda.Application.Models;
using Halda.Core.DTO;
using Halda.Core.DTO.Auth;
using Halda.Core.Models;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Services.Interface.ICompany;
using Halda.Utilities.Email;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace Halda.Application.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IHttpClientFactory _httpClientFactory;
        protected readonly HttpClient _chitraclient;
        private readonly ILogger<AccountController> _logger;
        private readonly ICompanyService _companyService;
        private readonly IEmailService emailService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly string _baseUrl;
        private readonly IConfiguration _configuration;
        private readonly IDataProtector protector;
        public AccountController(IDataProtectionProvider provider,
            IHttpClientFactory httpClientFactory,
            IUnitOfWork unitOfWork, ILogger<AccountController> logger,
            ICompanyService companyService, IConfiguration configuration, IEmailService emailService, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _companyService = companyService;
            this.emailService = emailService;
            _unitOfWork = unitOfWork;
            protector = provider.CreateProtector("UserMenuPermissionProtector");
            //_client = _httpClientFactory.CreateClient("Halda");
            _chitraclient = _httpClientFactory.CreateClient("Chitra");
            _chitraclient.DefaultRequestHeaders.Add("Chitra-API-Key", "ChitraManechitramanebagbonerchitranakintoatagtrarchitra");
            _baseUrl = configuration["BaseUrl"];
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> ValidateUserName(string username, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Json(new { success = false, message = "Username is required." });
            }

            try
            {
                username = username.Trim();
                string apiUrl = $"{_baseUrl}Auth/UserNameCheck?username={Uri.EscapeDataString(username)}";
                var response = await _chitraclient.GetAsync(apiUrl, token);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();

                    // Parse the response to determine existence
                    if (bool.TryParse(result, out var isValid) && isValid)
                    {
                        _logger.LogInformation("Username validation successful for: {Username}", username);
                        TempData["UserName"] = username;
                        return Json(new { success = true });
                    }
                    else
                    {
                        _logger.LogWarning("Username validation failed for: {Username}", username);
                        return Json(new { success = false, message = "Username does not exist." });
                    }
                }
                else
                {
                    _logger.LogError("API call failed with status code {StatusCode} for username: {Username}", response.StatusCode, username);
                    return Json(new { success = false, message = "Username validation failed. Please try again later." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        public IActionResult Login(string? postId)
        {

            if (postId != null)
            {
                TempData["postid"] = postId;
                if (postId != null)
                {

                    var cookieOptions = new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddHours(1) // Adjust the expiration as needed
                    };

                }

                ViewBag.PostId = postId;
            }

            return View();
        }
        //Latest
        //[HttpPost]
        //public async Task<IActionResult> Login([FromBody] LoginRequest model, CancellationToken token)
        //{
        //    try
        //    {
        //        _logger.LogInformation("Received LoginRequest: {@model}", model);

        //        if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
        //        {
        //            _logger.LogWarning("LoginRequest parameters are null.");
        //            return Json(new { success = false, message = "Username and password are required." });
        //        }

        //        var result = await _chitraclient.PostAsJsonAsync($"{_baseUrl}Auth/Login", model);

        //        // Handle the response based on status code
        //        switch (result.StatusCode)
        //        {
        //            case HttpStatusCode.OK:
        //                TokenResult resultToken = await result.Content.ReadFromJsonAsync<TokenResult>();
        //                ClaimsIdentity identity = await DecodeTokenAndCreateCookie(resultToken.access_token, HttpContext);

        //                // Set cookies
        //                Response.Cookies.Append("access_token", resultToken.access_token, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax });
        //                Response.Cookies.Append("refresh_token", resultToken.Refresh_token, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax });
        //                var roleClaims = identity.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
        //                string roles = string.Join(",", roleClaims);
        //                Response.Cookies.Append("user_roles", roles, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict });
        //                Response.Cookies.Append("viewMode", "user");

        //                var userId = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //                var ComId = identity.FindFirst(c => c.Type == "CompanyId")?.Value;
        //                var UserName = identity.FindFirst(c => c.Type == "FullName")?.Value;

        //                // Check if user is an employee of ANY company
        //                var employeeInfo = await _unitOfWork.employeeRepository.GetEmployeeId(userId, ComId, token);

        //                if (employeeInfo != null)
        //                {
        //                    Response.Cookies.Append("EmployeeId", employeeInfo.ToString());
        //                }

        //                await SetCurrencyCookiesAsync(ComId, token);
        //                Response.Cookies.Append("UserId", userId);
        //                Response.Cookies.Append("ComId", ComId);
        //                Response.Cookies.Append("FullName", UserName);

        //                // NEW LOGIC: Handle job application scenarios
        //                if (!String.IsNullOrWhiteSpace(model.PostId))
        //                {
        //                    var postId = model.PostId;

        //                    // Get the company ID of the job post
        //                    var jobPostCompanyId = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(
        //                        selector: j => j.CompanyId,
        //                        token,
        //                        predicate: j => j.Id == postId
        //                    );

        //                    // Check if user is an employee of the job post's company
        //                    var isEmployeeOfJobPostCompany = employeeInfo != null && ComId == jobPostCompanyId;

        //                    // If user is an employee of the job post company, treat as normal employee login
        //                    if (isEmployeeOfJobPostCompany)
        //                    {
        //                        _chitraclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resultToken.access_token);
        //                        var UserMenus = await _chitraclient.GetStringAsync($"{_baseUrl}MenuItem/GetUsersMenus?ProductId=3a786493-fcc2-4089-981d-847f7b939d6b");
        //                        var protectedmenu = protector.Protect(UserMenus);
        //                        HttpContext.Session.SetString("ProtectedMenus", protectedmenu);

        //                        if (!string.IsNullOrEmpty(ComId))
        //                        {
        //                            return Json(new { success = true, redirectUrl = Url.Action(nameof(CompanySync)) });
        //                        }
        //                        return Json(new { success = true, redirectUrl = "/Home/Index" });
        //                    }

        //                    // User is NOT an employee of the job post company (applicant scenario)
        //                    if (!_unitOfWork.jobPostRepository.HasUserAlreadyApplied(userId, postId))
        //                    {
        //                        if (!await _unitOfWork.applicantRepository.Exists(predicate: a => a.ApplicantId == userId))
        //                        {
        //                            var applicant = new Applicant
        //                            {
        //                                ApplicantId = userId,
        //                                FirstName = UserName?.Split(' ')?.FirstOrDefault()
        //                            };
        //                            await _unitOfWork.applicantRepository.AddAsync(applicant);
        //                            await _unitOfWork.SaveAsync(token);
        //                        }
        //                        return Json(new { success = true, redirectUrl = $"/Job/JobApplication?Id={postId}" });
        //                    }
        //                    else
        //                    {
        //                        TempData["ApplicationMessage"] = "You have already applied for this job.";
        //                        return Json(new { success = true, redirectUrl = $"/JobApplication/JobDashboard?Id={postId}" });
        //                    }
        //                }

        //                // Handle Applicant role without PostId
        //                if (roles == "Applicant")
        //                {
        //                    // If user has Applicant role and no PostId, redirect to job dashboard
        //                    return Json(new { success = true, redirectUrl = "/JobApplication/JobDashboard" });
        //                }

        //                // NEW LOGIC: If user is NOT an employee of ANY company, redirect to job dashboard
        //                if (employeeInfo == null)
        //                {
        //                    return Json(new { success = true, redirectUrl = "/JobApplication/JobDashboard" });
        //                }

        //                // Normal employee login flow
        //                _chitraclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resultToken.access_token);
        //                var userMenus = await _chitraclient.GetStringAsync($"{_baseUrl}MenuItem/GetUsersMenus?ProductId=3a786493-fcc2-4089-981d-847f7b939d6b");
        //                var protectedMenu = protector.Protect(userMenus);
        //                HttpContext.Session.SetString("ProtectedMenus", protectedMenu);

        //                if (!string.IsNullOrEmpty(ComId))
        //                {
        //                    return Json(new { success = true, redirectUrl = Url.Action(nameof(CompanySync)) });
        //                }

        //                return Json(new { success = true, redirectUrl = "/Home/Index" });

        //            case HttpStatusCode.NotFound:
        //                return Json(new { success = false, message = "Incorrect password!! Please try again." });

        //            case (HttpStatusCode)321:
        //                var emailRedirectUrl = TempData["PostId"] != null
        //                    ? $"/Account/ConfirmOTP?postId={TempData["PostId"]}"
        //                    : "/Account/ConfirmOTP";
        //                return Json(new { success = false, message = "Email not confirmed.", redirectUrl = emailRedirectUrl });

        //            case (HttpStatusCode)323:
        //                var phoneRedirectUrl = TempData["PostId"] != null
        //                    ? $"/Account/ConfirmOTP?postId={TempData["PostId"]}"
        //                    : "/Account/ConfirmOTP";
        //                return Json(new { success = false, message = "Phone not confirmed.", redirectUrl = phoneRedirectUrl });

        //            case (HttpStatusCode)411:
        //                return Json(new { success = false, message = "No company associated.", redirectUrl = "/Administration/Company" });

        //            case (HttpStatusCode)412:
        //                return Json(new { success = false, message = "Blocked by user, contact your admin." });

        //            case (HttpStatusCode)322:
        //                return Json(new { success = false, message = "Two-factor authentication enabled.", redirectUrl = "/Account/ConfirmOTP" });

        //            default:
        //                return Json(new { success = false, message = "An unexpected error occurred.", redirectUrl = "/Account/Login" });
        //        }
        //    }
        //    catch (OperationCanceledException ex)
        //    {
        //        _logger.LogError("Operation canceled exception during login: {Message}", ex.Message);
        //        return Json(new { success = false, message = "Operation canceled, please try again." });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Exception occurred during login: {Exception}", ex);
        //        return Json(new { success = false, message = "An error occurred during login." });
        //    }
        //}

        //Latest
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest model, CancellationToken token)
        {
            try
            {
                _logger.LogInformation("Received LoginRequest: {@model}", model);
                if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
                {
                    _logger.LogWarning("LoginRequest parameters are null.");
                    return Json(new { success = false, message = "Username and password are required." });
                }
                var result = await _chitraclient.PostAsJsonAsync($"{_baseUrl}Auth/Login", model);
                // Handle the response based on status code
                switch (result.StatusCode)
                {
                    case HttpStatusCode.OK:
                        TokenResult resultToken = await result.Content.ReadFromJsonAsync<TokenResult>();
                        ClaimsIdentity identity = await DecodeTokenAndCreateCookie(resultToken.access_token, HttpContext);
                        // Set cookies
                        Response.Cookies.Append("access_token", resultToken.access_token, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax });
                        Response.Cookies.Append("refresh_token", resultToken.Refresh_token, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax });
                        var roleClaims = identity.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
                        string roles = string.Join(",", roleClaims);
                        Response.Cookies.Append("user_roles", roles, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict });
                        Response.Cookies.Append("viewMode", "user");
                        var userId = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        var ComId = identity.FindFirst(c => c.Type == "CompanyId")?.Value;
                        var UserName = identity.FindFirst(c => c.Type == "FullName")?.Value;
                        // Check if user is an employee of ANY company
                        var employeeInfo = await _unitOfWork.employeeRepository.GetEmployeeId(userId, ComId, token);
                        if (employeeInfo != null)
                        {
                            Response.Cookies.Append("EmployeeId", employeeInfo.ToString());
                        }
                        await SetCurrencyCookiesAsync(ComId, token);
                        Response.Cookies.Append("UserId", userId);
                        Response.Cookies.Append("ComId", ComId);
                        Response.Cookies.Append("FullName", UserName);
                        // NEW LOGIC: Handle job application scenarios
                        if (!String.IsNullOrWhiteSpace(model.PostId))
                        {
                            var postId = model.PostId;
                            // Get the company ID of the job post
                            var jobPostCompanyId = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(
                                selector: j => j.CompanyId,
                                token,
                                predicate: j => j.Id == postId
                            );
                            // Check if user is an employee of the job post's company
                            var isEmployeeOfJobPostCompany = employeeInfo != null && ComId == jobPostCompanyId;
                            // If user is an employee of the job post company, treat as normal employee login
                            if (isEmployeeOfJobPostCompany)
                            {
                                _chitraclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resultToken.access_token);
                                var UserMenus = await _chitraclient.GetStringAsync($"{_baseUrl}MenuItem/GetUsersMenus?ProductId=3a786493-fcc2-4089-981d-847f7b939d6b");
                                var protectedmenu = protector.Protect(UserMenus);
                                HttpContext.Session.SetString("ProtectedMenus", protectedmenu);
                                if (!string.IsNullOrEmpty(ComId))
                                {
                                    return Json(new { success = true, redirectUrl = Url.Action(nameof(CompanySync)) });
                                }
                                return Json(new { success = true, redirectUrl = "/Home/Index" });
                            }
                            // User is NOT an employee of the job post company (applicant scenario)
                            if (!_unitOfWork.jobPostRepository.HasUserAlreadyApplied(userId, postId))
                            {
                                if (!await _unitOfWork.applicantRepository.Exists(predicate: a => a.ApplicantId == userId))
                                {
                                    var applicant = new Applicant
                                    {
                                        ApplicantId = userId,
                                        FirstName = UserName?.Split(' ')?.FirstOrDefault()
                                    };
                                    await _unitOfWork.applicantRepository.AddAsync(applicant);
                                    await _unitOfWork.SaveAsync(token);
                                }
                                return Json(new { success = true, redirectUrl = $"/Job/JobApplication?Id={postId}" });
                            }
                            else
                            {
                                TempData["ApplicationMessage"] = "You have already applied for this job.";
                                return Json(new { success = true, redirectUrl = $"/JobApplication/JobDashboard?Id={postId}" });
                            }
                        }
                        // Handle Applicant role without PostId
                        if (roles == "Applicant")
                        {
                            // If user has Applicant role and no PostId, redirect to job dashboard
                            return Json(new { success = true, redirectUrl = "/JobApplication/JobDashboard" });
                        }
                        // NEW LOGIC: If user is NOT an employee of ANY company, redirect to job dashboard
                        // if (employeeInfo == null)
                        // {
                        //     return Json(new { success = true, redirectUrl = "/JobApplication/JobDashboard" });
                        // }
                        // Normal employee login flow
                        _chitraclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", resultToken.access_token);
                        var userMenus = await _chitraclient.GetStringAsync($"{_baseUrl}MenuItem/GetUsersMenus?ProductId=3a786493-fcc2-4089-981d-847f7b939d6b");
                        var protectedMenu = protector.Protect(userMenus);
                        HttpContext.Session.SetString("ProtectedMenus", protectedMenu);
                        if (!string.IsNullOrEmpty(ComId))
                        {
                            return Json(new { success = true, redirectUrl = Url.Action(nameof(CompanySync)) });
                        }
                        return Json(new { success = true, redirectUrl = "/Home/Index" });
                    case HttpStatusCode.NotFound:
                        return Json(new { success = false, message = "Incorrect password!! Please try again." });
                    case (HttpStatusCode)321:
                        var emailRedirectUrl = TempData["PostId"] != null
                            ? $"/Account/ConfirmOTP?postId={TempData["PostId"]}"
                            : "/Account/ConfirmOTP";
                        return Json(new { success = false, message = "Email not confirmed.", redirectUrl = emailRedirectUrl });
                    case (HttpStatusCode)323:
                        var phoneRedirectUrl = TempData["PostId"] != null
                            ? $"/Account/ConfirmOTP?postId={TempData["PostId"]}"
                            : "/Account/ConfirmOTP";
                        return Json(new { success = false, message = "Phone not confirmed.", redirectUrl = phoneRedirectUrl });
                    case (HttpStatusCode)411:
                        return Json(new { success = false, message = "No company associated.", redirectUrl = "/Administration/Company" });
                    case (HttpStatusCode)412:
                        return Json(new { success = false, message = "Blocked by user, contact your admin." });
                    case (HttpStatusCode)322:
                        return Json(new { success = false, message = "Two-factor authentication enabled.", redirectUrl = "/Account/ConfirmOTP" });
                    default:
                        return Json(new { success = false, message = "An unexpected error occurred.", redirectUrl = "/Account/Login" });
                }
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError("Operation canceled exception during login: {Message}", ex.Message);
                return Json(new { success = false, message = "Operation canceled, please try again." });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred during login: {Exception}", ex);
                return Json(new { success = false, message = "An error occurred during login." });
            }
        }
        private async Task SetCurrencyCookiesAsync(String ComId, CancellationToken token)
        {
            var salarySetupList = await _unitOfWork.salarySetupRepository.GetAsync(
            filter: c => c.CompanyId == ComId && c.IsDelete == false,
            token: token);

            var salarySetup = salarySetupList.FirstOrDefault();

            if (salarySetup != null)
            {
                Response.Cookies.Append("CurrencySign", salarySetup.CurrencySign ?? "$");
                Response.Cookies.Append("CurrencyName", salarySetup.CurrencyName ?? "USD");
                Response.Cookies.Append("DecimalPlaces", salarySetup.DecimalPlaces.ToString());
            }
            else
            {
                Response.Cookies.Append("CurrencySign", "$");
                Response.Cookies.Append("CurrencyName", "USD");
                Response.Cookies.Append("DecimalPlaces", "2");
            }
        }



        // this api is for checking the user whether it is connected to a compnay or not. If it is not connected with a company then it should go thrugh this api and complete the setup
        public async Task<IActionResult> CompanySync(CancellationToken token, string Comid)
        {
            if (!User.Identity.IsAuthenticated)
            {
                _logger.LogWarning("User is not authenticated in CompanySync.");
                return RedirectToAction("Login", "Account");
            }

            var comid = User.GetCompanyId(); ;
            if (string.IsNullOrEmpty(comid))
            {
                _logger.LogWarning("Company ID not found in claims.");
                return RedirectToAction("Login", "Account");
            }

            var company = await _unitOfWork.companyRepository.Single(x => x.Id == comid);
            if (company == null)
            {
                var accessToken = Request.Cookies["access_token"];
                if (string.IsNullOrEmpty(accessToken))
                {
                    _logger.LogWarning("Access token not found in cookies.");
                    return RedirectToAction("Login", "Account");
                }

                using HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.GetAsync($"{_baseUrl}UserCompany/UserCompanyInfo");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var comResult = JsonConvert.DeserializeObject<UserCompanyDto>(content);

                    var com = comResult?.CompanyInfo;
                    if (com != null)
                    {
                        var newCompany = new Company
                        {
                            Id = comid,
                            CompanyName = com.Name,
                            comEmail = com.PhoneNumber,
                            comPhone = com.PhoneNumber,
                            SecoundaryAddress = com.AddresLinetwo,
                            PrimaryAddress = com.AddresLineOne
                        };

                        await _unitOfWork.companyRepository.AddAsync(newCompany);
                        await _unitOfWork.SaveAsync(token);
                    }
                }
            }

            var roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
            if (roles.Contains("CompanyAdmin") && (company?.CompanyName == "Default Company" || string.IsNullOrEmpty(company?.CompanyName)))
            {
                return RedirectToAction("Index", "Company");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult UserClaims()
        {
            ViewBag.accessToken = Request.Cookies["access_token"];

            return RedirectToAction("Index", "Home", new { area = "Admin" });
        }



        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model, CancellationToken token)
        {
            try
            {
                RegisterRequest registerRequest = new RegisterRequest
                {
                    fullName = model.UserName,
                    Password = model.Password,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    userCompanyID = model.userCompanyID,
                    isCompanyUser = !string.IsNullOrEmpty(model.userCompanyID)
                };

                var result = await _chitraclient.PostAsJsonAsync($"{_baseUrl}Auth/register", registerRequest);

                if (!result.IsSuccessStatusCode)
                {
                    var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                    string errorMessage = error?.error ?? "An unexpected error occurred.";

                    return Json(new
                    {
                        success = false,
                        message = errorMessage
                    });
                }

                // Successful registration logic
                var regResponse = await result.Content.ReadFromJsonAsync<RegResponse>();
                TempData["UserName"] = registerRequest.Email;

                var postid = model.PostId;
                // for pre-onboarding flow; handles appllicant while register
                if (!string.IsNullOrEmpty(postid))
                {

                    Applicant obj = new Applicant
                    {
                        ApplicantId = regResponse.createduserId,
                        PrimaryEmail = model.Email,
                        FirstName = model.UserName,
                        PrimaryMNo = model.PhoneNumber
                    };
                    await _unitOfWork.applicantRepository.AddAsync(obj);
                    await _unitOfWork.SaveAsync(token);
                }

                var apiUrl = $"{_baseUrl}Auth/SendOtp?userName={registerRequest.Email}";

                HttpResponseMessage response = await _chitraclient.PostAsync(apiUrl, null); // No request content
                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("ConfirmOtp", new { postid })
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred: " + e.Message
                });
            }
        }

        //postid should be stored to track the applicant in different pages
        public IActionResult Register(string? ComId, string? postId)
        {


            if (ComId != null)
            {
                ViewBag.ComId = ComId;
            }
            if (postId != null)
            {
                ViewBag.PostId = postId;
                ViewData["returnurl"] = postId;
            }
            return View();
        }

        public IActionResult RegisterUser(string ComId)
        {

            if (ComId != null)
            {
                ViewBag.ComId = ComId;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterUser(RegisterModel model)
        {
            if (model.userCompanyID == null)
            {
                var error = new ErrorViewModel { error = "Please select company" };
                ModelState.AddModelError(string.Empty, error.error);
                return RedirectToAction(nameof(Register));
            }
            RegisterRequest registerRequest = new RegisterRequest
            {
                UserName = model.UserName,
                Password = model.Password,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                userCompanyID = model.userCompanyID
            };


            var result = await _chitraclient.PostAsJsonAsync("Auth/register", registerRequest);

            if (result.IsSuccessStatusCode)
            {
                //var resultToken = await result.Content.ReadAsStringAsync();
                LoginRequest loginmodel = new LoginRequest { UserName = model.UserName, Password = model.Password };
                var autologin = await _chitraclient.PostAsJsonAsync("Auth/Login", loginmodel);

                var data = result.Content.ReadAsStringAsync().Result;

                if (autologin.StatusCode != HttpStatusCode.BadRequest)
                {
                    var regResponse = JsonConvert.DeserializeObject<RegResponse>(data);
                    TempData["UserName"] = registerRequest.UserName;
                    AUserDTO newUser = new AUserDTO
                    {
                        Id = new string(regResponse.createduserId),
                        UserName = model.UserName,
                        Email = model.Email,
                        Role = Core.Enums.Role.User,
                        Phone = model.PhoneNumber,
                        ComId = new string(registerRequest.userCompanyID)
                    };

                    return RedirectToAction(nameof(ConfirmOTP));
                }
                return RedirectToAction(nameof(ConfirmOTP));
            }
            else
            {
                var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                ModelState.AddModelError(string.Empty, error.error);
                return View(model);
            }
        }

        public IActionResult ConfirmOTP(string? ComId, string? postId)
        {
            if (postId != null)
            {
                // Keeps the "PostId" in TempData for the next request

                TempData["PostId"] = postId; // Store postId in TempData
                ViewBag.PostId = postId;
            }

            OtpRequest data = new OtpRequest
            {
                UserName = TempData["UserName"] as string
            };

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmOTP(OtpRequest model)
        {
            try
            {

                var result = await _chitraclient.PostAsJsonAsync($"{_baseUrl}Auth/EmailConfirmation", model);

                if (result.IsSuccessStatusCode)
                {
                    var postId = model.PostId;

                    // Determine the redirect URL based on PostId
                    if (!string.IsNullOrEmpty(postId))
                    {
                        var redirectUrl = Url.Action("Login", new { postId });

                        // Handle AJAX request
                        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        {
                            return Json(new { success = true, redirectUrl });
                        }

                        return Redirect(redirectUrl);
                    }
                    else
                    {
                        var redirectUrl = Url.Action("Login");

                        // Handle AJAX request
                        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        {
                            return Json(new { success = true, redirectUrl });
                        }

                        return Redirect(redirectUrl);
                    }
                }
                else
                {
                    // Handle OTP validation failure
                    var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                    string errorMessage = error?.error ?? "OTP validation failed. Please try again.";

                    // Handle AJAX request
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = false, message = errorMessage });
                    }

                    ModelState.AddModelError(string.Empty, errorMessage);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                // Handle AJAX request
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = ex.Message });
                }
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        //Maybe not in use
        [HttpGet]
        public IActionResult CreateCompany(string userId, string ComId)
        {
            if (ComId != null)
            {
                CreateCompanyDTO viewModel = new CreateCompanyDTO
                {
                    Id = ComId,
                    UserId = new string(userId)
                };

                return View(viewModel);
            }
            else
            {
                // Handle invalid ComId value
                // For example, redirect to an error page or return a specific view
                return RedirectToAction();
            }

        }


        [HttpPost]
        public async Task<IActionResult> RefreshCompanyData(string comid, CancellationToken token)
        {
            try
            {
                var userid = User.GetUserId();
                var refreshToken = Request.Cookies["refresh_token"];
                if (string.IsNullOrEmpty(refreshToken))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Ensure that both `refreshToken` and `comid` are correctly encoded for the URL
                var encodedRefreshToken = Uri.EscapeDataString(refreshToken);
                var encodedComId = Uri.EscapeDataString(comid);

                // Construct the URL with properly encoded query parameters
                var requestUrl = $"{_baseUrl}Auth/RefreshToken?refreshTokenRequest={encodedRefreshToken}&comId={encodedComId}";


                var refreshTokenResponse = await _chitraclient.PostAsync(requestUrl, null);

                if (refreshTokenResponse.IsSuccessStatusCode)
                {
                    TokenResult tokenResult = await refreshTokenResponse.Content.ReadFromJsonAsync<TokenResult>();

                    ClaimsIdentity identity = await DecodeTokenAndCreateCookie(tokenResult.accessToken, HttpContext);

                    HttpContext.Session.Remove("ProtectedMenus");
                    Response.Cookies.Delete("EmployeeId");
                    Response.Cookies.Delete("EmpName");
                    // Update cookies with the new access token and refresh token
                    Response.Cookies.Append("access_token", tokenResult.accessToken, new CookieOptions { HttpOnly = true });
                    Response.Cookies.Append("ComId", comid.ToString() ?? string.Empty);
                    await SetCurrencyCookiesAsync(comid, token);

                    var employeeInfo = await _unitOfWork.employeeRepository.GetEmployeeId(userid, comid, token);

                    if (employeeInfo != null)
                    {
                        Response.Cookies.Append("EmployeeId", employeeInfo.ToString());
                    }
                    _chitraclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenResult.accessToken);

                    var UserMenus = await _chitraclient.GetStringAsync($"{_baseUrl}MenuItem/GetUsersMenus?ProductId=3a786493-fcc2-4089-981d-847f7b939d6b");

                    var protectedmenu = protector.Protect(UserMenus);

                    HttpContext.Session.SetString("ProtectedMenus", protectedmenu);

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Failed to refresh token.");
                    return View("Error");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while refreshing company data.");
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany(CreateCompanyDTO model)
        {
            var response = await _chitraclient.GetAsync("Company/" + model.Id.ToString());
            //default company id= 'c873726f-5114-41ab-bab6-b2ac41c61b3c';
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var ComResult2 = JsonConvert.DeserializeObject<CompanyUpdateVM>(content);
                var ComResult = JsonConvert.DeserializeObject<CreateCompanyDTO>(content);

                if (ComResult2.Name == "Default Company")
                {
                    CompanyUpdateVM data = new CompanyUpdateVM()
                    {
                        Id = model.Id.ToString(),
                        //CreatedAt = ComResult2.CreatedAt,
                        //UpdatedAt = DateTime.Now,
                        IsDeleted = ComResult2.IsDeleted,
                        Name = model.Name,
                        IsActive = ComResult2.IsActive,
                        ReferbyPartnerId = ComResult2.ReferbyPartnerId,
                        ReferbyPartner = ComResult2.ReferbyPartner,
                        ParentId = ComResult2.ParentId,

                    };

                    var result = await _chitraclient.PutAsJsonAsync("Company/" + ComResult2.Id, data);
                }

                var userResponse = await _chitraclient.GetAsync($"UserCompany/Userinfo?id={model.UserId}");
                var userContent = await userResponse.Content.ReadAsStringAsync();
                var userResult = JsonConvert.DeserializeObject<UserDTO>(userContent);

                CompanyDTO company = new CompanyDTO
                {
                    Id = new string(ComResult2.Id),
                    //Email = userResult.Email,
                    CompanyName = model.Name,
                    User = userResult
                };

                return RedirectToAction("MyTask", "Tasks", new { area = "Admin" });
            }

            return View();
        }


        public async Task<IActionResult> Logout()
        {
            TempData.Clear();
            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("refresh_token");
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("ComId");
            Response.Cookies.Delete("FullName");
            Response.Cookies.Delete("PostId");
            Response.Cookies.Delete("EmployeeId");
            Response.Cookies.Delete("EmpName");
            Response.Cookies.Delete("user_roles");
            Response.Cookies.Delete("viewMode");
            Response.Cookies.Delete("CurrencySign");
            Response.Cookies.Delete("CurrencyName");
            Response.Cookies.Delete("DecimalPlaces");
            HttpContext.Session.Remove("ProtectedMenus");
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync("Chitra");
            return RedirectToAction("Login", "Account", new { area = "" });
        }
        private async Task<ClaimsIdentity> DecodeTokenAndCreateCookie(string encodedToken, HttpContext httpContext)
        {
            // Parse the JWT token
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            JwtSecurityToken token = tokenHandler.ReadJwtToken(encodedToken);

            // Extract claims from the token
            var claims = token.Claims.ToList();

            // Split roles if they are stored as a single string
            var roleClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role");
            if (roleClaim != null)
            {
                claims.Remove(roleClaim);
                var roles = roleClaim.Value.Split(',', StringSplitOptions.RemoveEmptyEntries);
                claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role.Trim())));
            }

            // Create a claims identity
            var identity = new ClaimsIdentity(claims, "User");

            // Create an authentication ticket with the claims principal
            var principal = new ClaimsPrincipal(identity);
            var authenticationProperties = new AuthenticationProperties
            {
                ExpiresUtc = DateTime.UtcNow.AddSeconds(int.Parse(token.Claims.FirstOrDefault(x => x.Type == "exp")?.Value ?? "3600")),
                IsPersistent = true // Keep the user logged in after the session ends (optional)
            };

            // Sign in the user
            await httpContext.SignInAsync("Chitra", principal, authenticationProperties);

            return identity;
        }

        /// <summary>
        /// these apis are for forget password. There are several apis completes the flow: Forget( sends email with Otp), OtpConfirm(Confirms Otp), ResetPassword(For new Password).
        /// </summary>
        /// <param name="postId"></param>
        /// <returns></returns>
        public IActionResult Forget(string? postId)
        {
            if (!string.IsNullOrWhiteSpace(postId))
            {
                ViewBag.PostId = postId;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Forget(OtpVm email)
        {

            var apiUrl = $"{_baseUrl}Auth/SendOtp?userName={email.UserEmail}";

            HttpResponseMessage response = await _chitraclient.PostAsync(apiUrl, null);

            if (response.IsSuccessStatusCode)
            {
                TempData["UserEmail"] = email.UserEmail;
                if (email != null && !string.IsNullOrEmpty(email.PostId))
                {
                    return RedirectToAction("OtpConfirm", "Account", new { postId = email.PostId });
                }

                return RedirectToAction("OtpConfirm");
            }

            return View();
        }

        //*** OtpConfirm is for forget password. ( Basically it will validate email of the user.) 
        public IActionResult OtpConfirm(string? postId)
        {
            OtpRequest data = new OtpRequest();
            if (!string.IsNullOrWhiteSpace(postId))
            {
                ViewBag.PostId = postId;
            }
            data.UserName = TempData["UserEmail"] as string;
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> OtpConfirm(OtpRequest model)
        {

            var result = await _chitraclient.PostAsJsonAsync($"{_baseUrl}Auth/VerifyOtp", model);

            if (result.IsSuccessStatusCode)
            {
                var resultToken = await result.Content.ReadAsStringAsync();
                TempData["UserEmail"] = model.UserName;
                if (!string.IsNullOrWhiteSpace(model.PostId))
                {
                    return RedirectToAction("ResetPassword", "Account", new { postId = model.PostId });
                }

                return RedirectToAction(nameof(ResetPassword));
            }
            else
            {
                var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                ModelState.AddModelError(string.Empty, error.error);
                TempData["UserEmail"] = model.UserName;
                return RedirectToAction("OtpConfirm", "Account", new { postId = model.PostId });
            }
        }

        public async Task<IActionResult> ResetPassword(string? postId)
        {
            PasswordVM data = new PasswordVM();
            if (!string.IsNullOrWhiteSpace(postId))
            {
                ViewBag.PostId = postId;
            }

            data.userName = TempData["UserEmail"] as string;
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(PasswordVM model)
        {

            var passwords = new
            {
                UserName = model.userName,
                NewPassword = model.newPassword,
            };

            var result = await _chitraclient.PostAsJsonAsync($"{_baseUrl}Auth/ResetPassword", passwords);

            if (result.IsSuccessStatusCode)
            {
                var resultToken = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(model.PostId))
                {
                    TempData["UserEmail"] = model.userName;
                    return RedirectToAction("Login", "Account", new { postId = model.PostId });
                }

                return RedirectToAction(nameof(Login));
            }
            else
            {
                var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                ModelState.AddModelError(string.Empty, error.error);
                TempData["UserEmail"] = model.userName;
                return RedirectToAction("ResetPassword", "Account", new { postId = model.PostId });
            }
        }


        /// <summary>
        /// this api is for changing password of the user.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest model)
        {
            try
            {
                var accessToken = Request.Cookies["access_token"];
                // Check if access token exists
                if (string.IsNullOrEmpty(accessToken))
                {
                    ModelState.AddModelError(string.Empty, "Authentication token not found. Please log in again.");
                    return View(model);
                }

                var passwords = new
                {
                    OldPassword = model.OldPassword,
                    NewPassWord = model.NewPassword
                };

                // Create a request with specific headers to avoid modifying the shared client
                var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}Auth/ChangePassword")
                {
                    Content = JsonContent.Create(passwords)
                };
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                // Send the request using the configured client
                var result = await _chitraclient.SendAsync(request);

                if (result.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Password changed successfully for user");

                    // Clear the authentication cookie since password changed
                    Response.Cookies.Delete("access_token");

                    // Add success message
                    TempData["SuccessMessage"] = "Password changed successfully. Please log in with your new password.";

                    return RedirectToAction(nameof(Login));
                }
                else
                {
                    // Handle different status codes
                    if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        ModelState.AddModelError(string.Empty, "Current password is incorrect.");
                    }
                    else if (result.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        // Try to parse the error response
                        try
                        {
                            var errorContent = await result.Content.ReadAsStringAsync();
                            var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                            ModelState.AddModelError(string.Empty, error?.error ?? "Invalid password change request.");
                        }
                        catch
                        {
                            ModelState.AddModelError(string.Empty, "Invalid password change request.");
                        }
                    }
                    else
                    {
                        // Handle other error responses
                        try
                        {
                            var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                            ModelState.AddModelError(string.Empty, error?.error ?? "An error occurred while changing the password.");
                        }
                        catch
                        {
                            ModelState.AddModelError(string.Empty, "An error occurred while changing the password.");
                        }
                    }

                    _logger.LogWarning("Password change failed with status code: {StatusCode}", result.StatusCode);
                    return View(model);
                }
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Network error during password change");
                ModelState.AddModelError(string.Empty, "Network error occurred. Please check your connection and try again.");
                return View(model);
            }
            catch (TaskCanceledException tcEx)
            {
                _logger.LogError(tcEx, "Request timeout during password change");
                ModelState.AddModelError(string.Empty, "Request timed out. Please try again.");
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during password change");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
                return View(model);
            }
        }

        /// Api for updating user profile

        [HttpGet]
        public async Task<IActionResult> UpdateUserProfile()
        {

            var accessToken = Request.Cookies["access_token"];
            var userId = Request.Cookies["userId"];

            using var client = _httpClientFactory.CreateClient("Chitra");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var result = await client.GetFromJsonAsync<UserUDto>($"{_baseUrl}UserCompany/Userinfo/{userId}");
            if (result == null)
            {
                ModelState.AddModelError(string.Empty, "Unable to fetch user profile details.");
                return View();
            }

            // Map UserDto to UserCreateDto for editing
            UserCreateDto editModel = new UserCreateDto
            {
                Id = result.Id,
                Fullname = result.Fullname,
                PhoneNumber = result.PhoneNumber,
                UserName = result.UserName,
                ProfileImagePath = result.ProfileImage ?? string.Empty // Assuming you have a ProfileImagePath property in UserCreateDto
            };

            return View(editModel); // Pass UserCreateDto to the view
        }


        [HttpPost]
        public async Task<IActionResult> UpdateUserProfile(UserCreateDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Id = Request.Cookies["UserId"];
            if (string.IsNullOrEmpty(model.Id))
            {
                ModelState.AddModelError(string.Empty, "User ID is required.");
                return View(model);
            }

            // Create a multipart form data content to send the form and file
            var content = new MultipartFormDataContent();

            // Add non-file properties as form data
            content.Add(new StringContent(model.Id), "Id");
            content.Add(new StringContent(model.Fullname), "Fullname");
            content.Add(new StringContent(model.PhoneNumber), "PhoneNumber");


            // Add the profile image if it's not null
            if (model.ProfileImage != null)
            {
                var fileContent = new StreamContent(model.ProfileImage.OpenReadStream());
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(model.ProfileImage.ContentType);
                content.Add(fileContent, "ProfileImage", model.ProfileImage.FileName);
            }

            // Send the data to the API
            var accessToken = Request.Cookies["access_token"];

            using var client = _httpClientFactory.CreateClient("Chitra");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var result = await client.PutAsync($"{_baseUrl}UserCompany/UpdateUserInfo", content);
            if (result.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                if (result.Content.Headers.ContentType?.MediaType == "application/json")
                {
                    var error = await result.Content.ReadFromJsonAsync<ErrorViewModel>();
                    if (error != null)
                    {
                        ModelState.AddModelError(string.Empty, error.error);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An unknown error occurred.");
                    }
                }
                else
                {
                    var rawResponse = await result.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error: {rawResponse}");
                }
                return View(model);
            }
        }

        // Api for creating company user in the system from Chitra
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> CreateUser()
        {
            if (!User.IsInRole("SuperAdmin") && !User.IsInRole("CompanyAdmin") && !User.IsInRole("CompanyOwner"))
            {
                TempData["ErrorMessage"] = "You are not authorized to access this page.";
                return RedirectToAction("AccessDenied", "Account");
            }

            string accessToken = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(accessToken))
            {
                TempData["ErrorMessage"] = "Authentication token not found.";
                return RedirectToAction("Login", "Account");
            }

            string returnUrl = Url.Content("~/");

            // For testing - pass token directly (NOT recommended for production)
            return Redirect($"https://gtrbd.net/Chitrav2/Account/CreateUser?Returnurl={Uri.EscapeDataString(accessToken)}&returnUrl={Uri.EscapeDataString(returnUrl)}");
        }

        // window.location.href = '{_baseUrl}/Account/CreateUser?returnUrl={Uri.EscapeDataString(returnUrl)}';
        //------------------------------------------------------------this API not currently in use but can be used later ----------------------------------------------------------
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateUser(UserCreateDto model, string roleId)
        {
            if (!User.IsInRole("SuperAdmin") && !(User.IsInRole("CompanyAdmin") || User.IsInRole("CompanyOwner")))
            {
                TempData["ErrorMessage"] = "You are not authorized to perform this action.";
                return RedirectToAction("AccessDenied", "Account");
            }

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            model.Id = Guid.NewGuid().ToString();

            var accessToken = Request.Cookies["access_token"];
            using var client = _httpClientFactory.CreateClient("Chitra");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            var apiUrl = $"{_baseUrl}UserCompany/AddnewUser";

            try
            {
                var response = await client.PostAsJsonAsync(apiUrl, model);


                if (response.IsSuccessStatusCode)
                {
                    var result = await AssignUserInRole(model.Id, roleId, companyId);

                    TempData["SuccessMessage"] = "User successfully created";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("API Error Content: " + errorContent);

                    var error = await response.Content.ReadFromJsonAsync<ErrorViewModel>();
                    ModelState.AddModelError(string.Empty, error?.error ?? "An error occurred while creating the user.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
                return View(model);
            }
        }
        private async Task<Company> AssignUserInRole(string userId, string roleId, string companyId)
        {
            var accessToken = Request.Cookies["access_token"];
            using var client = _httpClientFactory.CreateClient("Chitra");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            // Build the query string with the parameters
            var apiUrl = $"{_baseUrl}Role/AssignUserInRole?userid={userId}&roleId={roleId}&comId={companyId}";
            // Make the API call
            var response = await client.PostAsync(apiUrl, null);

            if (response.IsSuccessStatusCode)
            {
                var company = await response.Content.ReadFromJsonAsync<Company>();
                return company;
            }

            // Log the error response to help debug
            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Error: {errorContent}");

            return null;
        }

        //--------------------------------------------------------------------------------------------------------------------------------------------------------


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> AccessManager()
        {

            // Check for access token
            var permission = HttpContext.Session.GetString("ProtectedMenus");
            if (string.IsNullOrEmpty(permission))
            {
                TempData["ErrorMessage"] = "You do not have permission to access this page.";
                return RedirectToAction("AccessDenied", "Account");
            }

            string accessToken = Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(accessToken))
            {
                TempData["ErrorMessage"] = "Authentication token not found.";
                return RedirectToAction("Login", "Account");
            }

            // Set return URL (current page or desired redirect after the cross-platform call)
            string returnUrl = Url.Content("~/");

            // Redirect to the other platform's Index page with token and return URL
            // Adjust the URL and controller/action names as needed for your other platform
            return Redirect($"https://gtrbd.net/Chitrav2/MenuPermission/Index?Returnurl={Uri.EscapeDataString(accessToken)}&returnUrl={Uri.EscapeDataString(returnUrl)}");
        }
        public IActionResult AccessDenied()
        { return View(); }

        public IActionResult InviteUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SendInvitaionCreateUser([FromBody] List<UserCreateDto> model)
        {
            if (!User.IsInRole("SuperAdmin") &&
                !(User.IsInRole("CompanyAdmin") || User.IsInRole("CompanyOwner")))
            {
                TempData["ErrorMessage"] = "You are not authorized to perform this action.";
                return RedirectToAction("AccessDenied", "Account");
            }

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var accessToken = Request.Cookies["access_token"];

            using var client = _httpClientFactory.CreateClient("Chitra");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var apiUrl = $"{_baseUrl}UserCompany/AddnewUser";
            string loginUrl = $"{Request.Scheme}://{Request.Host}/Account/Login";

            try
            {
                List<UserCreateDto> successList = new();
                List<UserCreateDto> failedList = new();

                foreach (var item in model)
                {
                    item.Password = GenerateSecurePassword(10);
                    item.UserName = item.Email;

                    var encodedEmail = WebUtility.UrlEncode(item.UserName);
                    var emailCheckResponse =
                        await _chitraclient.GetAsync($"Auth/EmailIsExits?email={encodedEmail}");

                    if (!emailCheckResponse.IsSuccessStatusCode)
                        return StatusCode(
                            (int)emailCheckResponse.StatusCode,
                            new { Message = "Failed to check email." });

                    item.EmailExists = bool.Parse(await emailCheckResponse.Content.ReadAsStringAsync());

                    var response = await client.PostAsJsonAsync(apiUrl, item);

                    if (response.IsSuccessStatusCode)
                    {
                        item.UserId = await response.Content.ReadAsStringAsync();
                        successList.Add(item);
                    }
                    else
                    {
                        failedList.Add(item);
                        var errorText = await response.Content.ReadAsStringAsync();
                        Console.WriteLine(errorText);
                        if (errorText== "Already in company")
                        {
                            var user = _unitOfWork.employeeRepository.GetById(item.Id);
                            if (user == null)
                                return NotFound("User not found");

                            var scheme = Request?.Scheme ?? "https";
                            var host = Request?.Host.Value ?? "localhost";
                            var forgetUrl = $"{scheme}://{host}/account/Forget";

                            var firstName = user?.FirstName ?? "User";
                            var lastName = user?.LastName ?? "";
                            var email = user?.PrimaryEmail ?? "no-email@example.com";
                            var url = forgetUrl;

                            var msg = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Account Access Invitation</title>
</head>
<body style='font-family: Arial, sans-serif; padding: 20px;'>
    <div style='max-width: 500px; margin: auto; background-color: #ffffff; padding: 20px;'>
        <h2>Hello, {firstName} {lastName}!</h2>
        <p><strong>Email:</strong> {email}</p>
        <p>To access your account, please reset your password using the following link:</p>
        <p><a href='{url}'>Click here to reset your password</a></p>
        <p>Please change your password after logging in for the first time.</p>
        <p>Thanks!</p>
    </div>
</body>
</html>
";

                            if (emailService == null)
                                return StatusCode(500, "Internal server error: email service not available.");

                            await emailService.SendEmailAsync(email, "Password Reset / Account Access", msg);

                            //return Ok(new { success = true, message = "User access reset successfully." });
                        }
                    }
                }

                await _unitOfWork.employeeRepository.UpdateEmployeeUserId(successList, companyId);

                foreach (var item in successList)
                {
                    string msg;

                    if (item.EmailExists)
                    {
                        msg = $"""
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset="UTF-8">
                    <title>Login Credentials</title>
                </head>
                <body style="font-family: Arial, sans-serif; padding: 20px;">
                    <div style="max-width: 500px; margin: auto; background-color: #ffffff; padding: 20px;">
                        <h2>Welcome, {item.UserName}!</h2>
                        <p>Your email is already registered in our system.</p>
                        <p><strong>UserName:</strong> {item.UserName}</p>
                        <p>Login here: <a href="{loginUrl}">Click to Login</a></p>
                        <p>Use your existing password.</p>
                        <p>If you forgot it, please reset your password.</p>
                        <p>Thanks</p>
                    </div>
                </body>
                </html>
                """;
                    }
                    else
                    {
                        msg = $"""
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset="UTF-8">
                    <title>Login Credentials</title>
                </head>
                <body style="font-family: Arial, sans-serif; padding: 20px;">
                    <div style="max-width: 500px; margin: auto; background-color: #ffffff; padding: 20px;">
                        <h2>Welcome, {item.UserName}!</h2>
                        <p>Your account has been created successfully.</p>
                        <p><strong>UserName:</strong> {item.UserName}</p>
                        <p><strong>Password:</strong> {item.Password}</p>
                        <p>Login here: <a href="{loginUrl}">Click to Login</a></p>
                        <p>Please change your password after first login.</p>
                        <p>Thanks</p>
                    </div>
                </body>
                </html>
                """;
                    }

                    await emailService.SendEmailAsync(item.UserName, "Login Invitation", msg);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        private string GenerateSecurePassword(int length = 12)
        {
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string special = "!@#$%^&*";
            const string all = upper + lower + digits + special;

            var random = new Random();
            var password = new StringBuilder();

            // Ensure each rule is satisfied
            password.Append(upper[random.Next(upper.Length)]);
            password.Append(lower[random.Next(lower.Length)]);
            password.Append(digits[random.Next(digits.Length)]);
            password.Append(special[random.Next(special.Length)]);

            // Fill the rest with random characters
            for (int i = 4; i < length; i++)
                password.Append(all[random.Next(all.Length)]);

            // Shuffle the result to avoid predictable pattern
            return new string(password.ToString().OrderBy(x => Guid.NewGuid()).ToArray());
        }

        [HttpPost]
        public async Task<IActionResult> ResetUserAccess([FromBody] ResetUserRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Id))
                return BadRequest("Invalid user ID");

            if (_unitOfWork == null || _unitOfWork.employeeRepository == null)
                return StatusCode(500, "Internal server error: repository not available.");

            var user = _unitOfWork.employeeRepository.GetById(request.Id);
            if (user == null)
                return NotFound("User not found");

            var scheme = Request?.Scheme ?? "https";
            var host = Request?.Host.Value ?? "localhost";
            var loginUrl = $"{scheme}://{host}/account/Forget";

            var firstName = user?.FirstName ?? "User";
            var lastName = user?.LastName ?? "";
            var email = user?.PrimaryEmail ?? "no-email@example.com";
            var url = loginUrl;

            var msg = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Account Access Invitation</title>
</head>
<body style='font-family: Arial, sans-serif; padding: 20px;'>
    <div style='max-width: 500px; margin: auto; background-color: #ffffff; padding: 20px;'>
        <h2>Hello, {firstName} {lastName}!</h2>
        <p><strong>Email:</strong> {email}</p>
        <p>To access your account, please reset your password using the following link:</p>
        <p><a href='{url}'>Click here to reset your password</a></p>
        <p>Please change your password after logging in for the first time.</p>
        <p>Thanks!</p>
    </div>
</body>
</html>
";

            if (emailService == null)
                return StatusCode(500, "Internal server error: email service not available.");

            await emailService.SendEmailAsync(email, "Password Reset / Account Access", msg);

            return Ok(new { success = true, message = "User access reset successfully." });
        }

        public class ResetUserRequest
        {
            public string Id { get; set; }
        }
    }
}
