using System.ComponentModel.DataAnnotations;
namespace Arrendaki.Models;

public class Plano
{
    public int Id { get; set; }
    [MaxLength(50)] public string Nome { get; set; } = "";
    public decimal PrecoMensal { get; set; }
    public bool PodePublicar { get; set; }
    public int? LimiteImoveis { get; set; }   // null = sem limite
}

public class Subscricao
{
    public int Id { get; set; }
    [MaxLength(255)] public string UtilizadorId { get; set; } = "";
    public int PlanoId { get; set; }
    public Plano Plano { get; set; } = null!;
    public DateTime ValidaAte { get; set; }
}

public class Imovel
{
    public int Id { get; set; }
    [MaxLength(255)] public string ProprietarioId { get; set; } = "";
    [Required, MaxLength(150)] public string Titulo { get; set; } = "";
    public bool Publicado { get; set; }
    public bool Bloqueado { get; set; }
    [Microsoft.EntityFrameworkCore.Precision(14, 2)]
    public decimal PrecoMensal { get; set; }   // em kwanzas
    [MaxLength(50)] public string Provincia { get; set; } = "";
    [MaxLength(80)] public string Municipio { get; set; } = "";
    [MaxLength(80)] public string Bairro { get; set; } = "";
    [MaxLength(10)] public string Tipologia { get; set; } = "";   // T0, T1, T2...
    [MaxLength(2000)] public string Descricao { get; set; } = "";
    public EstadoAnuncio Estado { get; set; }
    public DateTime? PublicadoAte { get; set; }
    public DateTime? DestaqueAte { get; set; }

}
public class Fotografia
{
    public int Id { get; set; }
    public int ImovelId { get; set; }
    public Imovel Imovel { get; set; } = null!;
    [MaxLength(100)] public string NomeFicheiro { get; set; } = "";
}
public class PedidoVisita
{
    public const string EstadoPendente = "Pendente";
    public const string EstadoAceite = "Aceite";
    public const string EstadoRejeitado = "Rejeitado";

    public int Id { get; set; }
    public int ImovelId { get; set; }
    public Imovel Imovel { get; set; } = null!;
    [MaxLength(255)] public string? UtilizadorId { get; set; }
    [MaxLength(100)] public string Nome { get; set; } = "";
    [MaxLength(20)] public string Telefone { get; set; } = "";
    [MaxLength(500)] public string? Mensagem { get; set; }
    public DateTime DataPreferida { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    [MaxLength(20)] public string Estado { get; set; } = EstadoPendente;
    public bool RespostaVisualizada { get; set; }
}
public enum EstadoAnuncio
{
    Rascunho, AguardaPagamento, EmAnalise, Publicado, Expirado, Arrendado, Arquivado
}

public enum TipoPagamento { Anuncio, Destaque }

public class Pagamento
{
    public int Id { get; set; }
    public int ImovelId { get; set; }
    public Imovel Imovel { get; set; } = null!;
    public TipoPagamento Tipo { get; set; }
    [Microsoft.EntityFrameworkCore.Precision(12, 2)]
    public decimal Valor { get; set; }
    [MaxLength(100)] public string? Comprovativo { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AprovadoEm { get; set; }
    [MaxLength(300)] public string? MotivoRejeicao { get; set; }
}