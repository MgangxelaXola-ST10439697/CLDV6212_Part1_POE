using Microsoft.AspNetCore.Mvc;
using ABCRetailAPP.Models;
using ABCRetailAPP.Services;

namespace ABCRetailAPP.Controllers
{
    public class UploadController : Controller
    {
        private readonly IAzureStorageServices _storageService;

        public UploadController(IAzureStorageServices storageService)
        {
            _storageService = storageService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FileUploadModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (model.ProofOfPayment != null && model.ProofOfPayment.Length > 0)
                    {
                        var fileName = await _storageService.UploadFileAsync(model.ProofOfPayment, "payment-proofs");
                        await _storageService.UploadToFileShareAsync(model.ProofOfPayment, "contracts", "payments");
                        TempData["Success"] = $"File uploaded successfully! File name: {fileName}";

                        return View(new FileUploadModel());
                    }
                    else
                                            {
                        ModelState.AddModelError("ProofOfPayment", "Please select a valid file to upload.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error uploading file: {ex.Message}");
                }
            }
            return View(model);
        }
    }
}
