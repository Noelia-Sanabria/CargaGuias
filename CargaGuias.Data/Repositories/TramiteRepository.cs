using CargaGuias.Abstractions.DTOs;
using CargaGuias.Abstractions.Interfaces;
using CargaGuias.Data.EF;
using Microsoft.EntityFrameworkCore;

namespace CargaGuias.Data.Repositories
{
    public class TramiteRepository(CargaGuiasContext _context) : ITramiteRepository
    {
        public async Task<TramiteDTO?> ObtenerPorCartaPorteAsync(string numeroCartaPorte)
        {
            var tramite = await (
                from t in _context.Tramites.AsNoTracking()
                where t.NumeroCartaPorte == numeroCartaPorte
                select new TramiteDTO
                {
                    IdTramite = t.IdTramite,
                    NumeroCartaPorte = t.NumeroCartaPorte,
                    NumeroTramiteDgr = t.NumeroTramiteDgr,
                    FechaFinalizacion = t.FechaFinalizacion,
                    AnioFiscal = t.AnioFiscal
                }
            ).FirstOrDefaultAsync();

            return tramite;
        }

        public async Task<List<TramiteDTO>> ObtenerPorAnioFiscalAsync(int anioFiscal)
        {
            var tramites = await (
                from a in _context.Tramites.AsNoTracking()
                where a.AnioFiscal == anioFiscal
                select new TramiteDTO
                {
                    IdTramite = a.IdTramite,
                    NumeroCartaPorte = a.NumeroCartaPorte,
                    NumeroTramiteDgr = a.NumeroTramiteDgr,
                    FechaFinalizacion = a.FechaFinalizacion,
                    AnioFiscal = a.AnioFiscal
                }
            ).ToListAsync();

            return tramites;
        }

        public async Task<int> CrearAsync(TramiteDTO tramite)
        {
            var usuario = await _context.Usuarios.FirstAsync();

            var nuevoTramite = new Models.Tramite
            {
                IdUsuario = usuario.IdUsuario,
                NumeroCartaPorte = tramite.NumeroCartaPorte,
                NumeroTramiteDgr = tramite.NumeroTramiteDgr,
                FechaFinalizacion = tramite.FechaFinalizacion,
                AnioFiscal = tramite.AnioFiscal
            };

            _context.Tramites.Add(nuevoTramite);

            await _context.SaveChangesAsync();

            return nuevoTramite.IdTramite;
        }
    }
}