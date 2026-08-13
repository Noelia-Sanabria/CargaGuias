using CargaGuias.Abstractions.DTOs;
using CargaGuias.Abstractions.Interfaces;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace CargaGuias.Backend.Services
{
    public class CartaPorteExtractor : ICartaPorteExtractor
    {
        public Task<CartaPorteExtraidaDTO> ExtraerAsync(Stream pdfStream)
        {
            var textoCompleto = new StringBuilder();

            using (var documento = PdfDocument.Open(pdfStream))
            {
                foreach (var pagina in documento.GetPages())
                {
                    var palabras = pagina.GetWords().ToList();

                    var lineas = palabras
                        .GroupBy(p => Math.Round(p.BoundingBox.Bottom, 1))
                        .OrderByDescending(g => g.Key);

                    foreach (var linea in lineas)
                    {
                        var textoLinea = string.Join(
                            " ",
                            linea
                                .OrderBy(p => p.BoundingBox.Left)
                                .Select(p => p.Text)
                        );

                        textoCompleto.AppendLine(textoLinea);
                    }
                }
            }

            var texto = textoCompleto.ToString();

            Console.WriteLine("===== TEXTO ORDENADO PDF =====");
            Console.WriteLine(texto);
            Console.WriteLine("===============================");

            var dto = new CartaPorteExtraidaDTO
            {
                NumeroCpe = ExtraerNumeroCpe(texto),
                Fecha = ExtraerFecha(texto),

                CuitProductor = ExtraerCuit(
                    texto,
                    "Titular Carta de Porte:"),

                RazonSocialProductor = ExtraerRazonSocial(
                    texto,
                    "Titular Carta de Porte:"),

                TipoOperacion = ExtraerTipoOperacion(texto),

                Producto = ExtraerProducto(texto),

                CategoriaProducto = ExtraerCategoriaProducto(texto),

                PesoBruto = ExtraerPeso(texto, "Peso Bruto"),
                PesoTara = ExtraerPeso(texto, "Peso Tara"),
                PesoNeto = ExtraerPeso(texto, "Peso Neto"),

                LocalidadOrigen = ExtraerLocalidadOrigen(texto),
                ProvinciaOrigen = ExtraerProvinciaOrigen(texto),

                LocalidadDestino = ExtraerLocalidadDestino(texto),
                ProvinciaDestino = ExtraerProvinciaDestino(texto),
                DireccionDestino = ExtraerDireccionDestino(texto),
                NumeroPlanta = ExtraerNumeroPlanta(texto),

                CuitDestinatario = ExtraerCuit(
                    texto,
                    "Destinatario:"),

                RazonSocialDestinatario = ExtraerRazonSocial(
                    texto,
                    "Destinatario:"),

                CuitTransportista = ExtraerCuit(
                    texto,
                    "Empresa Transportista:"),

                RazonSocialTransportista = ExtraerRazonSocial(
                    texto,
                    "Empresa Transportista:"),

                DominioVehiculo = ExtraerDominio(texto, 0),
                DominioAcoplado = ExtraerDominio(texto, 1)
            };

            return Task.FromResult(dto);
        }

        // =====================================================
        // DATOS GENERALES
        // =====================================================

        private static string ExtraerNumeroCpe(string texto)
        {
            var match = Regex.Match(
                texto,
                @"\b\d{5}-\d{8}\b");

            return match.Success
                ? match.Value
                : string.Empty;
        }

        private static DateTime ExtraerFecha(string texto)
        {
            var match = Regex.Match(
                texto,
                @"Fecha:\s*(\d{2}/\d{2}/\d{4})",
                RegexOptions.IgnoreCase);

            if (match.Success &&
                DateTime.TryParseExact(
                    match.Groups[1].Value,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var fecha))
            {
                return fecha;
            }

            return default;
        }

        // =====================================================
        // INTERVINIENTES
        // =====================================================

        private static string ExtraerCuit(
            string texto,
            string etiqueta)
        {
            var linea = BuscarLinea(texto, etiqueta);

            if (string.IsNullOrEmpty(linea))
                return string.Empty;

            var match = Regex.Match(
                linea,
                @"\b(\d{11})\b");

            return match.Success
                ? match.Groups[1].Value
                : string.Empty;
        }

        private static string ExtraerRazonSocial(
            string texto,
            string etiqueta)
        {
            var linea = BuscarLinea(texto, etiqueta);

            if (string.IsNullOrEmpty(linea))
                return string.Empty;

            var match = Regex.Match(
                linea,
                @"\d{11}\s*-\s*(.+)$");

            return match.Success
                ? Limpiar(match.Groups[1].Value)
                : string.Empty;
        }

        private static string ExtraerTipoOperacion(string texto)
        {
            var lineas = ObtenerLineas(texto);

            foreach (var linea in lineas)
            {
                if (linea.Contains(
                        "Rte. Comercial Venta Primaria:",
                        StringComparison.OrdinalIgnoreCase)
                    && ContieneCuit(linea))
                {
                    return "Venta";
                }

                if (linea.Contains(
                        "Rte. Comercial Venta secundaria:",
                        StringComparison.OrdinalIgnoreCase)
                    && ContieneCuit(linea))
                {
                    return "Venta";
                }

                if (linea.Contains(
                        "Rte. Comercial Venta secundaria 2:",
                        StringComparison.OrdinalIgnoreCase)
                    && ContieneCuit(linea))
                {
                    return "Venta";
                }
            }

            return string.Empty;
        }

        // =====================================================
        // PRODUCTO
        // =====================================================

        private static string ExtraerProducto(string texto)
        {
            var lineas = ObtenerLineas(texto);

            var linea = lineas.FirstOrDefault(l =>
                l.Contains(
                    "Grano /",
                    StringComparison.OrdinalIgnoreCase)
                &&
                !l.Contains(
                    "B - GRANO / ESPECIE",
                    StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(linea))
                return string.Empty;

            var matchTipo = Regex.Match(
                linea,
                @"Tipo\s*:\s*(.+)$",
                RegexOptions.IgnoreCase);

            if (matchTipo.Success)
            {
                return Limpiar(matchTipo.Groups[1].Value);
            }

            var matchGrano = Regex.Match(
                linea,
                @"Grano\s*/\s*(.+?)(?=\s+Tipo\s*:|$)",
                RegexOptions.IgnoreCase);

            return matchGrano.Success
                ? Limpiar(matchGrano.Groups[1].Value)
                : string.Empty;
        }

        private static string ExtraerCategoriaProducto(string texto)
        {
            var producto = ExtraerProducto(texto);

            if (string.IsNullOrWhiteSpace(producto))
                return string.Empty;

            if (texto.Contains(
                    "B - GRANO / ESPECIE",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "PRODUCTOS AGRÍCOLAS";
            }

            return string.Empty;
        }

        // =====================================================
        // PESOS
        // =====================================================

        private static decimal ExtraerPeso(
            string texto,
            string etiqueta)
        {
            var linea = BuscarLinea(texto, etiqueta);

            if (string.IsNullOrEmpty(linea))
                return 0;

            var patron =
                Regex.Escape(etiqueta) +
                @"\s*:?\s*(\d+(?:[.,]\d+)?)";

            var match = Regex.Match(
                linea,
                patron,
                RegexOptions.IgnoreCase);

            if (!match.Success)
                return 0;

            var numero = match.Groups[1].Value
                .Replace(".", "")
                .Replace(",", ".");

            return decimal.TryParse(
                numero,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out var resultado)
                ? resultado
                : 0;
        }

        // =====================================================
        // ORIGEN
        // =====================================================

        private static string ExtraerLocalidadOrigen(string texto)
        {
            var seccion = ExtraerSeccion(
                texto,
                "C - PROCEDENCIA",
                "D - DESTINO DE LA MERCADERÍA");

            var linea = BuscarLinea(
                seccion,
                "Localidad:");

            if (string.IsNullOrEmpty(linea))
                return string.Empty;

            var match = Regex.Match(
                linea,
                @"Localidad:\s*(.+?)\s+Provincia\s*:?\s*",
                RegexOptions.IgnoreCase);

            return match.Success
                ? Limpiar(match.Groups[1].Value)
                : string.Empty;
        }

        private static string ExtraerProvinciaOrigen(string texto)
        {
            var seccion = ExtraerSeccion(
                texto,
                "C - PROCEDENCIA",
                "D - DESTINO DE LA MERCADERÍA");

            var linea = BuscarLinea(
                seccion,
                "Localidad:");

            if (string.IsNullOrEmpty(linea))
                return string.Empty;

            var match = Regex.Match(
                linea,
                @"Provincia\s*:?\s*(.+)$",
                RegexOptions.IgnoreCase);

            return match.Success
                ? Limpiar(match.Groups[1].Value)
                : string.Empty;
        }

        // =====================================================
        // DESTINO
        // =====================================================

        private static string ExtraerLocalidadDestino(string texto)
        {
            var seccion = ExtraerSeccion(
                texto,
                "D - DESTINO DE LA MERCADERÍA",
                "E - DATOS DEL TRANSPORTE");

            var linea = BuscarLinea(
                seccion,
                "Localidad:");

            var match = Regex.Match(
                linea,
                @"Localidad:\s*(.+?)(?=\s+Provincia:|$)",
                RegexOptions.IgnoreCase);

            return match.Success
                ? Limpiar(match.Groups[1].Value)
                : string.Empty;
        }

        private static string ExtraerProvinciaDestino(string texto)
        {
            var seccion = ExtraerSeccion(
                texto,
                "D - DESTINO DE LA MERCADERÍA",
                "E - DATOS DEL TRANSPORTE");

            var linea = BuscarLinea(
                seccion,
                "Provincia:");

            var match = Regex.Match(
                linea,
                @"Provincia:\s*(.+)$",
                RegexOptions.IgnoreCase);

            return match.Success
                ? Limpiar(match.Groups[1].Value)
                : string.Empty;
        }

        private static string ExtraerDireccionDestino(string texto)
        {
            var seccion = ExtraerSeccion(
                texto,
                "D - DESTINO DE LA MERCADERÍA",
                "E - DATOS DEL TRANSPORTE");

            var linea = BuscarLinea(
                seccion,
                "Dirección:");

            if (string.IsNullOrEmpty(linea))
            {
                linea = BuscarLinea(
                    seccion,
                    "Direccion:");
            }

            var match = Regex.Match(
                linea,
                @"Direcci[oó]n:\s*(.+)$",
                RegexOptions.IgnoreCase);

            return match.Success
                ? Limpiar(match.Groups[1].Value)
                : string.Empty;
        }

        private static string ExtraerNumeroPlanta(string texto)
        {
            var seccion = ExtraerSeccion(
                texto,
                "D - DESTINO DE LA MERCADERÍA",
                "E - DATOS DEL TRANSPORTE");

            var linea = BuscarLinea(
                seccion,
                "N° Planta");

            if (string.IsNullOrEmpty(linea))
            {
                linea = BuscarLinea(
                    seccion,
                    "Nº Planta");
            }

            var match = Regex.Match(
                linea,
                @"Planta\s*:?\s*(\d+)",
                RegexOptions.IgnoreCase);

            return match.Success
                ? match.Groups[1].Value
                : string.Empty;
        }

        // =====================================================
        // TRANSPORTE
        // =====================================================

        private static string ExtraerDominio(
            string texto,
            int posicion)
        {
            var seccion = ExtraerSeccion(
                texto,
                "E - DATOS DEL TRANSPORTE",
                "F - CONTINGENCIAS");

            var match = Regex.Match(
                seccion,
                @"\b([A-Z]{2,3}\d{3})\s*-\s*([A-Z0-9]{6,7})\b",
                RegexOptions.IgnoreCase);

            if (!match.Success)
                return string.Empty;

            return posicion == 0
                ? match.Groups[1].Value.Trim()
                : match.Groups[2].Value.Trim();
        }

        // =====================================================
        // HELPERS
        // =====================================================

        private static string[] ObtenerLineas(string texto)
        {
            return texto
                .Split(
                    new[] { "\r\n", "\n" },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(Limpiar)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToArray();
        }

        private static string BuscarLinea(
            string texto,
            string etiqueta)
        {
            return ObtenerLineas(texto)
                .FirstOrDefault(
                    l => l.Contains(
                        etiqueta,
                        StringComparison.OrdinalIgnoreCase))
                ?? string.Empty;
        }

        private static string ExtraerSeccion(
            string texto,
            string inicio,
            string fin)
        {
            var inicioIndex = texto.IndexOf(
                inicio,
                StringComparison.OrdinalIgnoreCase);

            if (inicioIndex < 0)
                return string.Empty;

            var finIndex = texto.IndexOf(
                fin,
                inicioIndex + inicio.Length,
                StringComparison.OrdinalIgnoreCase);

            if (finIndex < 0)
                return texto[inicioIndex..];

            return texto[inicioIndex..finIndex];
        }

        private static bool ContieneCuit(string texto)
        {
            return Regex.IsMatch(
                texto,
                @"\b\d{11}\b");
        }

        private static string Limpiar(string valor)
        {
            return Regex.Replace(
                valor.Trim(),
                @"\s+",
                " ");
        }
    }
}