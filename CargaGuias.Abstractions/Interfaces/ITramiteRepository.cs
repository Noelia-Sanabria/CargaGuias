using CargaGuias.Abstractions.DTOs;

namespace CargaGuias.Abstractions.Interfaces
{
    public interface ITramiteRepository
    {
        Task<TramiteDTO?> ObtenerPorCartaPorteAsync(string numeroCartaPorte);

        Task<List<TramiteDTO>> ObtenerPorAnioFiscalAsync(int anioFiscal);

        Task<int> CrearAsync(TramiteDTO tramite);
    }
}