using System.Runtime.InteropServices.JavaScript;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReadXML.Services.Services;

namespace ReadXML.Controllers;

public class NotaFiscalController : Controller
{

    private readonly INotasFiscaisService _notasFiscaisService;

    public NotaFiscalController(INotasFiscaisService notasFiscaisService)
    {
        _notasFiscaisService = notasFiscaisService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var listaNotas = _notasFiscaisService.GetNotas();
        return View(listaNotas);
    }

    [HttpGet]
    public IActionResult UploadNotaFiscal()
    {
        return View();
    }
    
    [HttpPost]    
    public async Task<IActionResult> UploadNotaFiscal(IFormFile xmlFile)
    {
        var tempFilePath = Path.GetTempFileName();
        using (var stream = new FileStream(tempFilePath, FileMode.Create))
        {
            await xmlFile.CopyToAsync(stream);
        }
    
        try
        {
            var notaFiscal = _notasFiscaisService.ReadXml(tempFilePath);
            
            return RedirectToAction("GetNotasFiscal", notaFiscal.NumeroNota);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao processar arquivo XML: {ex.Message}", ex);
        }
        finally
        {
            if (System.IO.File.Exists(tempFilePath))
            {
                System.IO.File.Delete(tempFilePath);
            }
        }
    }

    [HttpGet("/getnotafiscal/{numeroNota}")]
    public async Task<IActionResult> GetNotaFiscal(string numeroNota)
    {
        if (string.IsNullOrEmpty(numeroNota))
        {
            return null;
        }
        var notaFiscal = _notasFiscaisService.GetNotaFiscal(numeroNota);

        return View(notaFiscal);
    }
}