using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using QRCoder;

namespace Halda.Utilities.FileUpload
{
    public class FileService : IFileService
    {
        private readonly IHostEnvironment hostingEnvironment;

        public FileService(IHostEnvironment hostingEnvironment)
        {
            this.hostingEnvironment = hostingEnvironment;
        }

        private string GetFileExtension(string contentType)
        {
            return contentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/gif" => ".gif",
                "application/pdf" => ".pdf",
                "application/msword" => ".doc",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                "application/vnd.ms-excel" => ".xls",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" => ".xlsx",
                _ => ".bin", // Default to binary file if unknown
            };
        }

        public string FileUploadProcessing(IFormFile uploadfile, string folder)
        {
            // Check if the file is null or empty
            if (uploadfile == null || uploadfile.Length == 0)
            {
                throw new ArgumentException("The uploaded file is null or empty.");
            }

            // Check file size (e.g., limit to 10MB)
            long maxFileSize = 10 * 1024 * 1024; // 10MB
            if (uploadfile.Length > maxFileSize)
            {
                throw new ArgumentException("The uploaded file is too large. Maximum allowed size is 10MB.");
            }

            string fileName = uploadfile.FileName;
            string fileExtension = fileName.Substring(fileName.LastIndexOf('.') + 1).ToLower();

            //// Check file extension (e.g., allow only certain extensions)
            //string[] allowedExtensions = { "jpg", "jpeg", "png", "gif", "pdf", "doc", "docx" };
            //if (!allowedExtensions.Contains(fileExtension))
            //{
            //    throw new ArgumentException("The uploaded file has an invalid extension.");
            //}

            // Generate a unique filename
            string newFileName = ("GW_" + Guid.NewGuid().ToString() + "." + fileExtension).ToLower();

            // Combine the folder path within ContentRootPath
            string savePath = Path.Combine(hostingEnvironment.ContentRootPath, folder);

            // Ensure the directory exists
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }

            // Combine the full file path
            string uploadedFilePath = Path.Combine(savePath, newFileName);

            // Save the file to the specified location
            try
            {
                using (var stream = new FileStream(uploadedFilePath, FileMode.Create))
                {
                    uploadfile.CopyTo(stream);
                }

                // Verify file integrity after saving
                if (!IsFileValid(uploadedFilePath, fileExtension))
                {
                    // Delete the corrupted file
                    File.Delete(uploadedFilePath);
                    throw new InvalidOperationException("The uploaded file is corrupted or invalid.");
                }
            }
            catch (Exception)
            {
                // Handle exceptions during file saving
                throw;
            }

            // Construct a relative path for the file
            string relativePath = Path.Combine(folder, newFileName).Replace("\\", "/");

            // Return the relative path to be stored in the database
            return relativePath;
        }

        public string FileUploadProcessing(IFormFile uploadfile, string folder, string filename)
        {
            // Check if the file is null or empty
            if (uploadfile == null || uploadfile.Length == 0)
            {
                throw new ArgumentException("The uploaded file is null or empty.");
            }

            // Check file size (e.g., limit to 10MB)
            long maxFileSize = 10 * 1024 * 1024; // 10MB
            if (uploadfile.Length > maxFileSize)
            {
                throw new ArgumentException("The uploaded file is too large. Maximum allowed size is 10MB.");
            }

            // Get the file extension from the uploaded file
            string originalFileName = uploadfile.FileName;
            string fileExtension = Path.GetExtension(originalFileName).ToLower(); // includes the dot

            // (Optional) Validate allowed extensions if needed:
            // string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx" };
            // if (!allowedExtensions.Contains(fileExtension))
            // {
            //     throw new ArgumentException("The uploaded file has an invalid extension.");
            // }

            // Ensure the provided filename includes the file extension
            if (!filename.EndsWith(fileExtension, StringComparison.OrdinalIgnoreCase))
            {
                filename = filename + fileExtension;
            }

            // Build the folder path within the hosting environment's ContentRootPath
            string savePath = Path.Combine(hostingEnvironment.ContentRootPath, folder);

            // Ensure the directory exists
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }

            // Build the full file path
            string uploadedFilePath = Path.Combine(savePath, filename);

            // Save the file to the specified location
            try
            {
                using (var stream = new FileStream(uploadedFilePath, FileMode.Create))
                {
                    uploadfile.CopyTo(stream);
                    
                }

                // Verify file integrity after saving
                // (The IsFileValid method should take the file extension without the dot if needed)
                if (!IsFileValid(uploadedFilePath, fileExtension.TrimStart('.')))
                {
                    // Delete the corrupted file
                    File.Delete(uploadedFilePath);
                    throw new InvalidOperationException("The uploaded file is corrupted or invalid.");
                }
            }
            catch (Exception)
            {
                throw;
            }

            // Construct a relative path for the file (using forward slashes)
            string relativePath = Path.Combine(folder, filename).Replace("\\", "/");

            return relativePath;
        }


        private bool IsFileValid(string filePath, string fileExtension)
        {
            try
            {
                // Check file type based on extension
                switch (fileExtension.ToLower())
                {
                    case "jpg":
                    case "jpeg":
                    case "png":
                    case "gif":
                        // Validate image files
                        using (var image = System.Drawing.Image.FromFile(filePath))
                        {
                            return image.RawFormat != null; // Ensure the image is valid
                        }

                    case "pdf":
                        // Validate PDF files (check for PDF header)
                        byte[] pdfHeader = new byte[4];
                        using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                        {
                            fs.Read(pdfHeader, 0, 4);
                        }
                        return pdfHeader[0] == 0x25 && pdfHeader[1] == 0x50 && pdfHeader[2] == 0x44 && pdfHeader[3] == 0x46; // %PDF

                    case "doc":
                    case "docx":
                        // Validate Word documents (basic check for DOCX header)
                        byte[] docxHeader = new byte[4];
                        using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                        {
                            fs.Read(docxHeader, 0, 4);
                        }
                        return docxHeader[0] == 0x50 && docxHeader[1] == 0x4B && docxHeader[2] == 0x03 && docxHeader[3] == 0x04; // PK\x03\x04

                    default:
                        // For unsupported file types, assume they are valid
                        return true;
                }
            }
            catch(Exception e)
            {
                // If an exception occurs, the file is invalid
                return false;
            }
        }



        public string FileUploadProcessing(string base64File, string fileName, string folder)
        {
            // Define the base path for saving files within the ContentRootPath
            string basePath = Path.Combine(hostingEnvironment.ContentRootPath, folder);

            // Ensure the directory exists
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }

            // Check if the base64 string contains metadata
            string base64Data = base64File.Contains(",") ? base64File.Split(',')[1] : base64File;

            // Decode the Base64 string
            byte[] fileBytes = Convert.FromBase64String(base64Data);

            // Extract file extension (if possible)
            string fileExtension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(fileExtension))
            {
                // Try to determine extension from base64 content type
                fileExtension = GetFileExtensionFromBase64(base64File);
            }

            // Generate a new filename if the original is null or empty
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = "GSHRM_" + Guid.NewGuid().ToString() + fileExtension;
            }

            // Construct the full file path
            string filePath = Path.Combine(basePath, fileName);

            // Save the file
            File.WriteAllBytes(filePath, fileBytes);

            // Construct a relative URL based on the folder
            string relativeUrl = Path.Combine(folder, fileName).Replace("\\", "/");

            return relativeUrl; // Return the relative path for use in the database
        }

        public string SaveFileContentResult(FileContentResult fileContentResult, string savePath)
        {
            try
            {
                // Validate the input fileContentResult
                if (fileContentResult == null)
                {
                    throw new ArgumentNullException(nameof(fileContentResult), "The file content result is null.");
                }

                if (fileContentResult.FileContents == null || fileContentResult.FileContents.Length == 0)
                {
                    throw new ArgumentException("The file content result is empty.");
                }

                if (string.IsNullOrWhiteSpace(fileContentResult.ContentType))
                {
                    throw new ArgumentException("The file content type is invalid.");
                }

                // Extract file extension from content type
                string extension = GetFileExtension(fileContentResult.ContentType);
                if (string.IsNullOrEmpty(extension))
                {
                    throw new InvalidOperationException("Could not determine file extension from content type.");
                }

                // Generate a unique filename
                string fileName = $"Product_{Guid.NewGuid()}{extension}";

                // Ensure the directory exists
                if (!Directory.Exists(savePath))
                {
                    Directory.CreateDirectory(savePath);
                }

                // Full file path
                string filePath = Path.Combine(savePath, fileName);

                // Write the file contents to the specified path
                File.WriteAllBytes(filePath, fileContentResult.FileContents);

                // Get the relative path based on savePath
                string relativePath = Path.Combine(savePath, fileName).Replace("\\", "/");

                // Convert to a web-friendly path format
                string webFriendlyPath = relativePath.Replace("\\", "/");

                // Split the path into parts
                string[] pathParts = webFriendlyPath.Split('/');

                // Check if the path contains "wwwroot"
                if (pathParts.Contains("wwwroot"))
                {
                    // Skip the "wwwroot" part and take the last two portions
                    webFriendlyPath = string.Join("/", pathParts.SkipWhile(part => part != "wwwroot").Skip(1).Take(2));
                }
                else
                {
                    // If "wwwroot" is not present, return the last three portions
                    webFriendlyPath = string.Join("/", pathParts.Skip(Math.Max(0, pathParts.Length - 3)).Take(3));
                }

                return webFriendlyPath;
            }
            catch (Exception)
            {
                throw;
            }
        }





        // Helper method to determine file extension from base64 content type
        private string GetFileExtensionFromBase64(string base64File)
        {
            // Common base64 image content type prefixes
            if (base64File.Contains("data:image/jpeg;base64,")) return ".jpg";
            if (base64File.Contains("data:image/png;base64,")) return ".png";
            if (base64File.Contains("data:image/gif;base64,")) return ".gif";
            if (base64File.Contains("data:image/webp;base64,")) return ".webp";
            if (base64File.Contains("data:application/pdf;base64,")) return ".pdf";

            // Default extension if cannot be determined
            return ".bin";
        }



        public FileStream PrepareFileDownload(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentException("File path is required.", nameof(filePath));
            }

            // Combine the file path with ContentRootPath
            string fullFilePath = Path.Combine(hostingEnvironment.ContentRootPath, filePath);

            if (!System.IO.File.Exists(fullFilePath))
            {
                throw new FileNotFoundException("File not found.", fullFilePath);
            }

            // Open the file stream for reading
            var fileStream = new FileStream(fullFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return fileStream;
        }


        public void DeleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentException("File path is required.", nameof(filePath));
            }

            // Check if the file exists; if not, skip deletion
            if (System.IO.File.Exists(filePath))
            {
                // Delete the file
                System.IO.File.Delete(filePath);
            }
        }

        public string SaveQRCodeToFile(string jobUrl, string folder)
        {
            // Generate the QR code bytes
            byte[] qrCodeBytes = GenerateQRCode(jobUrl);

            // Generate a unique filename
            string fileName = "Product_" + Guid.NewGuid().ToString() + ".png";

            // Combine the folder path with the hosting environment's root path
            string savePath = Path.Combine(hostingEnvironment.ContentRootPath, folder);

            // Ensure the directory exists
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }

            // Combine the save path with the file name
            string uploadedFilePath = Path.Combine(savePath, fileName);

            // Save the file to the specified location
            try
            {
                using (var stream = new FileStream(uploadedFilePath, FileMode.Create))
                {
                    stream.Write(qrCodeBytes, 0, qrCodeBytes.Length);
                }

                // Construct a relative path for the file
                string relativePath = Path.Combine(folder, fileName).Replace("\\", "/");

                // Return the relative path to be stored in the database
                return relativePath;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public byte[] GenerateQRCode(string jobUrl)
        {
            // Ensure the QRCoder library is installed (NuGet package: QRCoder)
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                // Create QR code data
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(jobUrl, QRCodeGenerator.ECCLevel.Q);

                // Use the QRCode class to generate the image
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    // Generate the QR code as a byte array (PNG format)
                    byte[] qrCodeImage = qrCode.GetGraphic(20); // 20 is the pixel size per module
                    return qrCodeImage;
                }
            }
        }
    }

}
