using Microsoft.Reporting.NETCore;
using System.IO;
using System.Text;

namespace Halda.Utilities.Report
{
    public interface IReportService
    {
        Task<ReportResult> GenerateReportAsync(string rdlcPath, RenderType reportType, string datasetName, object dataset);
        Task<ReportResult> GenerateJPGAsync(string rdlcPath, RenderType reportType, string datasetName, object dataset);

    }

    public class ReportService : IReportService
    {

        //public ReportResult GenerateReportAsync(string rdlcpath, RenderType reportType, string datasetname, object dataset)
        //{
        //    string mimeType = GetContentType(reportType);           
        //    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        //    Encoding.GetEncoding("utf-8");
        //    LocalReport report = new LocalReport();
        //    report.ReportPath = rdlcpath;
        //    report.ReleaseSandboxAppDomain();
        //    report.EnableExternalImages = true;
        //    ReportDataSource rd = new ReportDataSource();
        //    rd.Name = datasetname;
        //    rd.Value = dataset;
        //    report.DataSources.Add(rd);

        //    ReportPageSettings aPageSettings = report.GetDefaultPageSettings();
        //    int width = aPageSettings.PaperSize.Width;
        //    int height = aPageSettings.PaperSize.Height;
        //    int margintop = aPageSettings.Margins.Top;
        //    int marginbottom = aPageSettings.Margins.Bottom;
        //    int marginleft = aPageSettings.Margins.Left;
        //    int marginright = aPageSettings.Margins.Right;

        //    string deviceInfo =

        //        "<DeviceInfo>" +
        //        "  <OutputFormat>" + GetRenderType(reportType) + "</OutputFormat>" +
        //        "  <PageWidth>" + width + "</PageWidth>" +
        //        "  <PageHeight>" + height + "</PageHeight>" +
        //        "  <MarginTop>" + margintop + "</MarginTop>" +
        //        "  <MarginLeft>" + marginleft + "</MarginLeft>" +
        //        "  <MarginRight>" + marginright + "</MarginRight>" +
        //        "  <MarginBottom>" + marginbottom + "</MarginBottom>" +
        //        "</DeviceInfo>";
        //    Dictionary<string, string> parameters = new Dictionary<string, string>();

        //    var result = report.Render(GetRenderType(reportType), deviceInfo);

        //    return new ReportResult { Report = result, ContentType = mimeType };
        //}

        public async Task<ReportResult> GenerateReportAsync(string rdlcPath, RenderType reportType, string datasetName, object dataset)
        {
            return await Task.Run(() =>
            {
                string mimeType = GetContentType(reportType);
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                Encoding.GetEncoding("utf-8");

                LocalReport report = new LocalReport
                {
                    ReportPath = rdlcPath
                };
                report.ReleaseSandboxAppDomain();
                report.EnableExternalImages = true;

                // ✅ Inject Data into RDLC Directly
                ReportDataSource rd = new ReportDataSource
                {
                    Name = datasetName,
                    Value = dataset
                };
                report.DataSources.Add(rd);

                string deviceInfo = "<DeviceInfo><OutputFormat>" + GetRenderType(reportType) + "</OutputFormat></DeviceInfo>";

                byte[] result = report.Render(GetRenderType(reportType), deviceInfo);

                return new ReportResult { Report = result, ContentType = mimeType };
            });
        }

        public async Task<ReportResult> GenerateJPGAsync(string rdlcPath, RenderType reportType, string datasetName, object dataset)
        {
            return await Task.Run(() =>
            {
                string mimeType = GetContentType(reportType);
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                Encoding.GetEncoding("utf-8");

                LocalReport report = new LocalReport
                {
                    ReportPath = rdlcPath
                };
                report.ReleaseSandboxAppDomain();
                report.EnableExternalImages = true;

                // ✅ Inject Data into RDLC
                ReportDataSource rd = new ReportDataSource
                {
                    Name = datasetName,
                    Value = dataset
                };
                report.DataSources.Add(rd);

                // ✅ Explicitly define JPEG format for RDLC
                string deviceInfo = reportType == RenderType.JPEG
                    ? "<DeviceInfo>" +
                      "<OutputFormat>JPEG</OutputFormat>" + // ✅ Must be "JPEG" (not just "IMAGE")
                      "<StartPage>1</StartPage>" +
                      "<EndPage>1</EndPage>" +
                      "<DpiX>300</DpiX>" +
                      "<DpiY>300</DpiY>" +
                      "<PixelWidth>1024</PixelWidth>" +
                      "<PixelHeight>768</PixelHeight>" +
                      "<BackgroundColor>White</BackgroundColor>" +
                      "</DeviceInfo>"
                    : "<DeviceInfo><OutputFormat>" + GetRenderType(reportType) + "</OutputFormat></DeviceInfo>";

                byte[] result = report.Render(GetRenderType(reportType), deviceInfo);

                return new ReportResult { Report = result, ContentType = mimeType };
            });
        }



        private string GetRenderType(RenderType reportType)
        {
            return reportType switch
            {
                RenderType.PDF => "PDF",
                RenderType.EXCEL => "EXCEL",
                RenderType.WORD => "WORD",
                RenderType.JPEG => "IMAGE",
                RenderType.PNG => "IMAGE",
                _ => "PDF",
            };
        }

        private string GetContentType(RenderType reportType)
        {
            return reportType switch
            {
                RenderType.PDF => "application/pdf",
                RenderType.EXCEL => "application/vnd.ms-excel",
                RenderType.WORD => "application/msword",
                RenderType.JPEG => "image/jpeg", 
                RenderType.PNG => "image/png",
                _ => "application/pdf",
            };
        }


    }
    public enum RenderType
    {
        PDF,
        EXCEL,
        WORD,
        JPEG,
        PNG
    }

    public class ReportResult
    {
        public byte[] Report { get; set; } = new byte[0];
        public string ContentType { get; set; } = "application/pdf";

    }


}

