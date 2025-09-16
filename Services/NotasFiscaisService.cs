using ReadXML.Models;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using ReadXML.Data;
using ReadXML.Services.Services;

namespace ReadXML.Services;

public class NotasFiscaisService : INotasFiscaisService
{
    private readonly AppDbContext _context;

    public NotasFiscaisService(AppDbContext context)
    {
        _context = context;
    }

    public List<NotaFiscal> GetNotas()
    {
        return _context.NotaFiscais.ToList();
    }
    
    public NotaFiscal GetNotaFiscal(string numeroNota)
    {
        var notaFiscal = _context.NotaFiscais.FirstOrDefault(n => n.NumeroNota.Equals(numeroNota));
        
        return notaFiscal;
    }

    public NotaFiscal ReadXml(string filePath)
    {
        try
        {
            var xmlDocument = XDocument.Load(filePath);

            var notaXml = xmlDocument.Descendants("NotaFiscal").FirstOrDefault();

            if (notaXml == null)
            {
                return null;
            }

            var notaFiscal = new NotaFiscal()
                {
                    NumeroNota = notaXml.Element("Numero")?.Value,
                    DataEmissao = DateTime.TryParse(notaXml.Element("DataEmissao")?.Value, out var dataEmissao)
                        ? dataEmissao
                        : DateTime.MinValue
                };

            var prestadorXml = notaXml.Element("Prestador");
            if (prestadorXml != null)
            {
                notaFiscal.CnpjPrestador = prestadorXml.Element("CNPJ")?.Value;
            }

            var tomadorXml = notaXml.Element("Tomador");
            if (prestadorXml != null)
            {
                notaFiscal.CnpjTomador = tomadorXml.Element("CNPJ")?.Value;
            }

            var servicoXml = notaXml.Element("Servico");
            if (servicoXml != null)
            {
                notaFiscal.Descricao = servicoXml.Element("Descricao")?.Value;
                if (decimal.TryParse(servicoXml.Element("Valor")?.Value, out var valorTotal))
                {
                    notaFiscal.ValorTotal = valorTotal;
                }
            }

            _context.Add(notaFiscal);
            _context.SaveChanges();

            return notaFiscal;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao processar arquivo XML: {ex.Message}", ex);
        }
    }
}