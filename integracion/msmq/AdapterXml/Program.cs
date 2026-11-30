using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Messaging;
using AukanGym.Comun;

namespace AukanGym.AdapterXml
{
    internal class Program
    {
        private static int Main(string[] args)
        {
            var carpeta = args.Length > 0 ? args[0] : (ConfigurationManager.AppSettings["CarpetaPagosXml"] ?? @"C:\AukanGym\PagosXML");
            var fecha = args.Length > 1 ? args[1] : DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

            Log.Info("Adapter XML: carpeta " + carpeta + ", fecha " + fecha + " -> cola " + Msmq.Ruta(Colas.SucPagos));
            if (!Directory.Exists(carpeta))
            {
                Log.Error("La carpeta " + carpeta + " no existe.");
                return 1;
            }

            var archivos = Directory.GetFiles(carpeta, "suc_*-pagos-" + fecha + ".xml");
            if (archivos.Length == 0)
            {
                Log.Aviso("No hay archivos suc_*-pagos-" + fecha + ".xml en " + carpeta);
                return 0;
            }

            int totalPagos = 0, errores = 0;
            foreach (var archivo in archivos)
            {
                try
                {
                    var pagos = DivisorPagosXml.Dividir(archivo);
                    using (var tx = new MessageQueueTransaction())
                    {
                        tx.Begin();
                        try
                        {
                            foreach (var pagoXml in pagos)
                            {
                                Msmq.Enviar(Colas.SucPagos, pagoXml, "pago " + Path.GetFileName(archivo), tx);
                                Log.Info("Pago enviado a " + Colas.SucPagos + ":\n" + pagoXml);
                            }
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Abort();
                            throw;
                        }
                    }
                    MoverAProcesados(archivo);
                    totalPagos += pagos.Count;
                    Log.Ok(Path.GetFileName(archivo) + ": " + pagos.Count + " pago(s) enviados.");
                }
                catch (Exception e)
                {
                    errores++;
                    Log.Error("No se pudo procesar " + archivo + ": " + e.Message);
                }
            }
            Log.Ok("Fin: " + archivos.Length + " archivo(s), " + totalPagos + " pago(s) enviados, " + errores + " error(es).");
            return errores == 0 ? 0 : 1;
        }

        private static void MoverAProcesados(string archivo)
        {
            var destino = Path.Combine(Path.GetDirectoryName(archivo), "procesados");
            Directory.CreateDirectory(destino);
            var final = Path.Combine(destino, Path.GetFileName(archivo));
            if (File.Exists(final)) File.Delete(final);
            File.Move(archivo, final);
        }
    }
}
