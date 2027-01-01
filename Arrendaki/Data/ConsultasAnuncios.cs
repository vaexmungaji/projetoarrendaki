using Arrendaki.Models;
namespace Arrendaki.Data;

public static class ConsultasAnuncios
{
    public static IQueryable<Imovel> Visiveis(this IQueryable<Imovel> imoveis)
    {
        var agora = DateTime.UtcNow;
        return imoveis.Where(i => i.Publicado && !i.Bloqueado
            && i.Estado == EstadoAnuncio.Publicado && i.PublicadoAte > agora);
    }
}