using System.ComponentModel.DataAnnotations;

namespace ReadXML.Models;

public class NotaFiscal
{
    [Key]
    public string NumeroNota { get; set; }
    public string CnpjPrestador { get; set; }
    public string CnpjTomador { get; set; }
    public DateTime DataEmissao { get; set; }
    public string Descricao { get; set; }
    public decimal ValorTotal { get; set; }
}

//a. Número da nota
// b. CNPJ do prestador
// c. CNPJ do tomador
// d. Data de emissão
// e. Descrição do serviço
// f. Valor total