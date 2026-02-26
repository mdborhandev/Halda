using Halda.Application.AuthorizationAttribute;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class AiController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IWebHostEnvironment _webHost;
        private readonly IReportService _reportService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailService _emailService;
        public AiController(IWebHostEnvironment webHostEnvironment, IUnitOfWork unitOfWork, IFileService fileService, IWebHostEnvironment webHost, IReportService reportService, IEmailService emailService, IHttpContextAccessor httpContextAccessor, Halda.DataAccess.Persistence.AuditLogDbContext auditContext) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;

            _fileService = fileService;
            _webHost = webHost;
            _reportService = reportService;
            _webHostEnvironment = webHostEnvironment;
            _emailService = emailService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Goal()
        {
            return View();
        }
        public IActionResult Routine()
        {
            return View();
        }

        public IActionResult Task()
        {
            return View();
        }

        public IActionResult Generate()
        {
            return View();
        }
    }
}
