using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using Service_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class AppliedWfhListModel : PageModel
    {
        private readonly IApplyWfhService wfhService;
        public AppliedWfhListModel(IApplyWfhService wfhService)
        {
            this.wfhService = wfhService;
        }

        public List<ApplyWfh> WfhList { get; set; } = new List<ApplyWfh>();

        public void OnGet()
        {
            string employeeName = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";
            WfhList = wfhService.GetWfhByEmployeeName(employeeName);
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0) return RedirectToPage();

            OperationResult result = wfhService.DeleteWfhApplication(id);

            if (result.Status == (int)OperationStatus.Success)
            {
                TempData["success"] = result.Message;
            }
            else
            {
                TempData["error"] = result.Message;
            }

            return RedirectToPage();
        }

        public async Task OnGetDownload(string fileName)
        {
            string folderPath = @"E:\Microsoft Visual Studio\Leave Management System\LeaveManagementPortal\WfhDocuments";
            string filePath = Path.Combine(folderPath, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                Response.StatusCode = 404;
                return;
            }

            string extension = Path.GetExtension(fileName).ToLowerInvariant();
            string contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };

            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            Response.Clear();
            Response.Headers.Clear();
            Response.ContentType = contentType;
            Response.Headers["Content-Disposition"] = $"inline; filename=\"{fileName}\"";
            Response.Headers["Content-Length"] = fileBytes.Length.ToString();
            Response.Headers["Cache-Control"] = "no-cache";

            await Response.Body.WriteAsync(fileBytes, 0, fileBytes.Length);
            await Response.Body.FlushAsync();
        }

    }
}