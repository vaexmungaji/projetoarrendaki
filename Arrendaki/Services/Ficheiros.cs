namespace Arrendaki.Services;

public static class Ficheiros
{
    // confirma que o início do ficheiro corresponde à extensão
    public static async Task<bool> ConteudoValidoAsync(IFormFile ficheiro, string ext)
    {
        var inicio = new byte[8];
        await using var s = ficheiro.OpenReadStream();
        var lidos = await s.ReadAtLeastAsync(inicio, inicio.Length, throwOnEndOfStream: false);
        var dados = inicio.AsSpan(0, lidos);

        return ext switch
        {
            ".jpg" or ".jpeg" => dados.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
            ".png" => dados.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".pdf" => dados.StartsWith("%PDF-"u8),
            _ => false
        };
    }
}