using ReadXML.Models;

namespace ReadXML.Services.Services;

public interface INotasFiscaisService
{
    public List<NotaFiscal> GetNotas();
    public NotaFiscal ReadXml(string filePath);
    public NotaFiscal GetNotaFiscal(string numeroNota);

}