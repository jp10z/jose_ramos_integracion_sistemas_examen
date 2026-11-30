using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AukanGym.AdapterXml
{
    public static class DivisorPagosXml
    {
        private static readonly Regex NombreArchivo =
            new Regex(@"^suc_(?<suc>\d{3})-pagos-(?<fecha>\d{8})\.xml$", RegexOptions.IgnoreCase);

        public static List<string> Dividir(string rutaArchivo)
        {
            var archivo = Path.GetFileName(rutaArchivo);
            var coincidencia = NombreArchivo.Match(archivo);
            if (!coincidencia.Success)
            {
                throw new FormatException("Nombre de archivo no sigue el patrón suc_XXX-pagos-AAAAMMDD.xml: " + archivo);
            }
            var sucursal = coincidencia.Groups["suc"].Value;

            var doc = LeerXml(rutaArchivo);
            var raiz = doc.Root;
            if (raiz == null || raiz.Name.LocalName != "Pagos")
            {
                throw new FormatException("El archivo no tiene raíz <Pagos>: " + archivo);
            }

            var fecha = (string)raiz.Attribute("fecha")
                        ?? DateTime.ParseExact(coincidencia.Groups["fecha"].Value, "yyyyMMdd", null).ToString("yyyy-MM-dd");

            var mensajes = new List<string>();
            int numero = 0;
            foreach (var pago in raiz.Elements().Where(e => e.Name.LocalName == "Pago"))
            {
                numero++;
                var copia = new XElement(pago);
                copia.SetAttributeValue("sucursal", sucursal);
                copia.SetAttributeValue("fecha", fecha);
                copia.SetAttributeValue("archivo", archivo);
                copia.SetAttributeValue("numero", numero);
                mensajes.Add(copia.ToString(SaveOptions.DisableFormatting));
            }
            return mensajes;
        }

        public static XDocument LeerXml(string rutaArchivo)
        {
            var bytes = File.ReadAllBytes(rutaArchivo);
            var tieneBom = bytes.Length >= 2 && ((bytes[0] == 0xEF && bytes[1] == 0xBB) || (bytes[0] == 0xFF && bytes[1] == 0xFE) || (bytes[0] == 0xFE && bytes[1] == 0xFF));
            var inicio = Encoding.ASCII.GetString(bytes, 0, Math.Min(bytes.Length, 200));
            if (tieneBom || inicio.Contains("encoding="))
            {
                using (var stream = new MemoryStream(bytes))
                {
                    return XDocument.Load(stream);
                }
            }

            string texto;
            try
            {
                texto = new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                texto = Encoding.GetEncoding(1252).GetString(bytes);
            }
            return XDocument.Parse(texto);
        }
    }
}
