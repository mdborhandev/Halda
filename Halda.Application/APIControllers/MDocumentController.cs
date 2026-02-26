using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO;
using Halda.Core.DTO.MobileDTO;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.APIControllers
{
    //[ChitraAuthorization]
    public class MDocumentController : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService fileService;

        public MDocumentController(IUnitOfWork unitOfWork,IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            this.fileService = fileService;
        }

        [HttpPost("UploadDocument")]   
        public async Task<ActionResult<ApiResponse>> UploadDocument([FromBody] EmpDocumentDTO documentDTO, CancellationToken token)
        {
            var userId =await _unitOfWork.employeeRepository.GetEmployeeId(User.GetUserId(), User.GetCompanyId(), token);
            var Comid = User.GetCompanyId();

            if (documentDTO is null || string.IsNullOrEmpty(documentDTO.DocPath))
            {
                return BadRequest(new APIResponseDTO
                {
                    Success = false,
                    Message = "Invalid request body or file data"
                });
            }

            try
            {

                //string fileExtension = documentDTO.DocPath.Split(';').First().Split('/').Last().ToLower();
                //if (!IsValidFileType(fileExtension))
                //{
                //    return BadRequest(new APIResponseDTO
                //    {
                //        Success = false,
                //        Message = "Invalid file type. Only PDF and image files are allowed."
                //    });
                //} 
                var employeeDocument = new EmployeeDocument
                {
                    Type = documentDTO.Type,
                    Declaration = documentDTO.Declaration,
                    EmployeeId = userId,
                    CompanyId = Comid
                };


                string uploadedPath = fileService.FileUploadProcessing(documentDTO.DocPath,"", "Media/EmployeeDocFile");
                employeeDocument.DocPath = uploadedPath;
                await _unitOfWork.documentRepository.AddAsync(employeeDocument);
                await _unitOfWork.SaveAsync(token);

                return Ok(new APIResponseDTO
                {
                    Success = true,
                    Message = "Document uploaded successfully",
                    Data = new EmployeeDocument
                    {
                        Id = employeeDocument.Id,
                        Type = employeeDocument.Type,
                        DocPath = employeeDocument.DocPath,
                        Declaration = employeeDocument.Declaration,
                        EmployeeId = employeeDocument.EmployeeId
                    }
                });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new APIResponseDTO
                {
                    Success = false,
                    Message = "An error occurred while uploading the document",
                    Errors = new[] { ex.Message }
                });
            }
        }
        
        [HttpGet("GetEmpDocuments")]
public async Task<ActionResult<ApiResponse>> GetEmpDocuments(int page = 1, int pageSize = 10, CancellationToken token = default)
{
    var userId = await _unitOfWork.employeeRepository.GetEmployeeId(User.GetUserId(), User.GetCompanyId(), token);
    var companyId = User.GetCompanyId();

    if (string.IsNullOrEmpty(userId))
    {
        return BadRequest(new APIResponseDTO
        {
            Success = false,
            Message = "Employee Id Not Found"
        });
    }

    try
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;
        if (pageSize > 100) pageSize = 100; 

        var uploadedDocuments = await _unitOfWork.documentRepository.Find(x => x.EmployeeId == userId);
        var sharedDocuments = await _unitOfWork.documentRepository.Find(x => x.SharedWith.Contains(userId));
        var allDocuments = uploadedDocuments.Concat(sharedDocuments).ToList();
        
        var totalCount = allDocuments.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        
        var paginatedDocuments = allDocuments
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        
        return Ok(new APIResponseDTO
        {
            Success = true,
            Message = "Documents loaded",
            Data = new 
            {
                Documents = paginatedDocuments.Select(doc => new
                {
                    doc.Id,
                    doc.Type,
                    doc.DocPath,
                    doc.Declaration,
                    doc.EmployeeId,
                    doc.SharedById,
                    doc.OriginalDocumentId,
                    SharedByName = doc.SharedById != null 
                        ? _unitOfWork.employeeRepository.GetById(doc.SharedById).FirstName + " " + _unitOfWork.employeeRepository.GetById(doc.SharedById).LastName
                        : null
                }),
                Pagination = new
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasPrevious = page > 1,
                    HasNext = page < totalPages
                }
            }
        });
    }
    catch (Exception ex)
    {
        return BadRequest(new APIResponseDTO
        {
            Success = false,
            Message = "An error occurred while retrieving documents",
            Errors = new[] { ex.Message }
        });
    }
}



        // [HttpGet("GetEmpDocuments")]
        // public async Task<ActionResult<ApiResponse>> GetEmpDocuments(CancellationToken token)
        // {
        //     var userId = await _unitOfWork.employeeRepository.GetEmployeeId(User.GetUserId(), User.GetCompanyId(), token);
        //     var Comid = User.GetCompanyId();

        //     if (string.IsNullOrEmpty(userId))
        //     {
        //         return BadRequest(new APIResponseDTO
        //         {
        //             Success = false,
        //             Message = "Invalid request body or file data"
        //         });
        //     }

        //     try
        //     {

                
        //      var data=   await _unitOfWork.documentRepository.Find(x=>x.EmployeeId==  userId);
                

        //         return Ok(new APIResponseDTO
        //         {
        //             Success = true,
        //             Message = "Document loaded",
        //             Data = data
        //         });
        //     }
        //     catch (Exception ex)
        //     {

        //         return StatusCode(500, new APIResponseDTO
        //         {
        //             Success = false,
        //             Message = "An error occurred while uploading the document",
        //             Errors = new[] { ex.Message }
        //         });
        //     }
        // }


        [HttpPost("ShareDocument")]
public async Task<ActionResult<ApiResponse>> ShareDocument([FromBody] EmpDocumentDTO shareDocumentDTO, CancellationToken token)
{
    var userId = await _unitOfWork.employeeRepository.GetEmployeeId(User.GetUserId(), User.GetCompanyId(), token);
    var companyId = User.GetCompanyId();

    if (shareDocumentDTO == null || string.IsNullOrEmpty(shareDocumentDTO.Id) || shareDocumentDTO.SharedWith == null || !shareDocumentDTO.SharedWith.Any())
    {
        return BadRequest(new APIResponseDTO
        {
            Success = false,
            Message = "Invalid request body"
        });
    }

    try
    {
        var existingDocument = await _unitOfWork.documentRepository.GetByIdAsync(shareDocumentDTO.Id, token);
        
        if (existingDocument == null)
        {
            return BadRequest(new APIResponseDTO
            {
                Success = false,
                Message = "Document not found"
            });
        }

        var sharedDocuments = new List<EmployeeDocument>();

        foreach (var recipientId in shareDocumentDTO.SharedWith)
        {
            var sharedDocument = new EmployeeDocument
            {
                Type = existingDocument.Type,
                Declaration = existingDocument.Declaration,
                EmployeeId = recipientId,
                CompanyId = companyId,
                DocPath = existingDocument.DocPath,
                SharedById = userId,
                OriginalDocumentId = existingDocument.Id
            };

            sharedDocuments.Add(sharedDocument);
        }

        await _unitOfWork.documentRepository.AddRangeAsync(sharedDocuments);
        await _unitOfWork.SaveAsync(token);

        return Ok(new APIResponseDTO
        {
            Success = true,
            Message = "Document shared successfully",
            Data = sharedDocuments.Select(doc => new
            {
                doc.Id,
                doc.Type,
                doc.DocPath,
                doc.Declaration,
                doc.EmployeeId,
                doc.SharedById,
                doc.OriginalDocumentId
            })
        });
    }
    catch (Exception ex)
    {
        return BadRequest( new APIResponseDTO
        {
            Success = false,
            Message = "An error occurred while sharing the document",
            Errors = new[] { ex.Message }
        });
    }
}

    }
}
