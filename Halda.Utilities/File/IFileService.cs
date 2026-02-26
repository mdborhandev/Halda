using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Halda.Utilities.FileUpload
{
    public interface IFileService
    {
        string FileUploadProcessing(IFormFile uploadfile, string folder);
        string FileUploadProcessing(IFormFile uploadfile, string folder, string filename);
        string FileUploadProcessing(string base64File, string fileName, string folder);
        string SaveFileContentResult(FileContentResult fileContentResult, string savePath);
        FileStream PrepareFileDownload(string filePath);
        void DeleteFile(string filePath);
        string SaveQRCodeToFile(string jobUrl, string folder);
        byte[] GenerateQRCode(string jobUrl);
    }
}
