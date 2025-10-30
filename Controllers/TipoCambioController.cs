using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using TipoCambioGT.Models;
using TipoCambioGT.BanguatService;
using System.Net.Http;
using System.Xml;
using System.Globalization;

namespace TipoCambioGT.Controllers
{
    public class TipoCambioController : Controller
    {
        private TipoCambioContext db = new TipoCambioContext();

        public ActionResult Index()
        {
            var tipos = db.TiposCambio.OrderByDescending(t => t.Fecha).ToList();
            return View(tipos);
        }

        public async Task<ActionResult> ActualizarRango()
        {
            try
            {
                string url = "https://www.banguat.gob.gt/variables/ws/TipoCambio.asmx";
                string fechaInicial = "01/07/2025";
                string fechaFinal = "31/07/2025";

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("SOAPAction", "http://www.banguat.gob.gt/variables/ws/TipoCambioRango");

                    string soapBody = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
               xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
               xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
  <soap:Body>
    <TipoCambioRango xmlns=""http://www.banguat.gob.gt/variables/ws/"">
      <fechainit>{fechaInicial}</fechainit>
      <fechafin>{fechaFinal}</fechafin>
    </TipoCambioRango>
  </soap:Body>
</soap:Envelope>";

                    var content = new StringContent(soapBody, System.Text.Encoding.UTF8, "text/xml");

                    var response = await client.PostAsync(url, content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"Error HTTP {response.StatusCode}: {responseString}");
                    }

                    var xmlDoc = new System.Xml.XmlDocument();
                    xmlDoc.LoadXml(responseString);

                    var nsMgr = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsMgr.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
                    nsMgr.AddNamespace("b", "http://www.banguat.gob.gt/variables/ws/");

                    var nodes = xmlDoc.SelectNodes("//b:Var", nsMgr);

                    int insertados = 0;
                    foreach (XmlNode node in nodes)
                    {
                        string monedaStr = node["moneda"]?.InnerText;
                        string fechaStr = node["fecha"]?.InnerText;
                        string ventaStr = node["venta"]?.InnerText;
                        string compraStr = node["compra"]?.InnerText;

                        if (DateTime.TryParse(fechaStr, out DateTime fecha) &&
                            decimal.TryParse(ventaStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal venta) &&
                            decimal.TryParse(compraStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal compra))
                        {

                                var tipoCambio = new TipoCambio
                                {
                                    Id = (insertados+1),
                                    Fecha = fecha,
                                    Moneda = monedaStr,
                                    Venta = venta,
                                    Compra = compra,
                                    FechaCreacion = DateTime.Parse("2025-10-29")
                                };

                                db.TiposCambio.Add(tipoCambio);
                                insertados++;
                            
                        }
                    }

                    //await db.SaveChangesAsync();
                    //db.SaveChanges();
                    //TempData["Mensaje"] = $"Se guardaron {insertados} registros de tipo de cambio correctamente.";

                    //return RedirectToAction("Index");
                    // Guardar en la base
                    try
                    {
                        await db.SaveChangesAsync();
                        TempData["Mensaje"] = $"Se guardaron {insertados} registros correctamente.";
                        var count = db.TiposCambio.ToList();
                        TempData["Mensaje"] = $"Conexión OK. Registros en la tabla: {count}";
                    }
                    catch (Exception ex)
                    {
                        string mensaje = "Error al guardar en la base de datos: " + ex.Message;
                        if (ex.InnerException != null)
                            mensaje += " | Detalle: " + ex.InnerException.Message;

                        TempData["Error"] = mensaje;
                    }
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = $"Error al actualizar: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
            
