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
    public class AppliedOnDutyListModel : PageModel
    {
        private readonly IApplyOnDutyService onDutyService;
        public AppliedOnDutyListModel(IApplyOnDutyService onDutyService)
        {
            this.onDutyService = onDutyService;
        }

        public List<ApplyOnDuty> OnDutyList { get; set; } = new List<ApplyOnDuty>();

        public void OnGet()
        {
            string employeeName = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";
            OnDutyList = onDutyService.GetOnDutyByEmployeeName(employeeName);
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0) return RedirectToPage();

            OperationResult result = onDutyService.DeleteOnDutyApplication(id);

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
            string folderPath = @"E:\Microsoft Visual Studio\Leave Management System\LeaveManagementPortal\OnDutyDocuments";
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