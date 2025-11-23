using System;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace Comisiones.Controllers
{
    public class PedidosController : Controller
    {



        [HttpPost]
        public ActionResult Enviar(
            string Nombre,
            string TipoArte,
            string MetodoPago,
            string Descripcion,
            string Correo,
            string Tipocontenido,
            string EstiloArte,
            HttpPostedFileBase[] Imagenes)
        {
            try
            {
                // TU CORREO GMAIL
                string tuCorreo = "sebastia89100@gmail.com";

                // CONTRASEÑA DE APLICACIÓN
                string tuPassword = "yfrxtazpmzzppbsx";

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(tuCorreo);
                mail.To.Add(tuCorreo);
                mail.Subject = "Nuevo Pedido de Arte – Comission Yunami";

                string cuerpo = $@"
Nuevo pedido recibido:

Nombre: {Nombre}
Tipo de Arte: {TipoArte}
Método de Pago: {MetodoPago}
Correo del solicitante: {Correo}
Estilo Arte: {EstiloArte}
Tipo contenido:{Tipocontenido}

Descripción:
{Descripcion}

Fecha: {DateTime.Now}
";

                mail.Body = cuerpo;

                // Adjuntar imágenes
                if (Imagenes != null)
                {
                    foreach (var img in Imagenes)
                    {
                        if (img != null && img.ContentLength > 0)
                        {
                            string fileName = System.IO.Path.GetFileName(img.FileName);
                            mail.Attachments.Add(new Attachment(img.InputStream, fileName));
                        }
                    }
                }

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(tuCorreo, tuPassword)
                };

                smtp.Send(mail);

                // Devuelve JSON para que el modal muestre el mensaje
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }


        }
    }
}
