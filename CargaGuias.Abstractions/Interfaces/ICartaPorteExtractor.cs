using CargaGuias.Abstractions.DTOs;

namespace CargaGuias.Abstractions.Interfaces
{
    public interface ICartaPorteExtractor
    {
        Task<CartaPorteExtraidaDTO> ExtraerAsync(Stream pdfStream);
    }
}