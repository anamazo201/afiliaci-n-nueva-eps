using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;


#region csEmail
/// <summary>
/// Descripción breve de csEmail
/// </summary>
public class csEmail
{
    public csEmail()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    private string _mensaje;

    public string Mensaje
    {
        set
        {
            _mensaje = value;
        }
        get
        {
            return _mensaje;
        }
    }

    /// <summary>
    /// Envia un email
    /// </summary>
    /// <param name="sFrom">Quien lo envía </param>
    /// <param name="sTo">Para quien es el correo</param>
    /// <param name="sSubject">Subject</param>
    /// <param name="sBody">Cuerpo</param>
    public bool SendMail(string sFrom, string sTo, string sSubject, string sBody,
                            string sCC, System.String[] sFile, string SmtpWinSP,
                            string sPass, int nPuerto, bool Ssl)
    {
        string[] toAddresses = sTo.Split(';');
        string[] toAddressesCC = sCC.Split(';');
        System.Net.Mail.MailMessage mailNew = new MailMessage();

        //Asigna propiedades
        mailNew.From = new System.Net.Mail.MailAddress(sFrom);
        //mailNew.To.Add(sTo);
        //To
        foreach (string toAddress in toAddresses)
        {
            mailNew.To.Add(new MailAddress(toAddress));
        }

        foreach (string toAddressCC in toAddressesCC)
        {
            if (toAddressCC != string.Empty)
                mailNew.Bcc.Add(new MailAddress(toAddressCC));
        }

        //if (sCC != string.Empty)
        //    mailNew.Bcc.Add(sCC);

        mailNew.Subject = sSubject;
        mailNew.Body = sBody;
        mailNew.BodyEncoding = System.Text.Encoding.UTF8;
        mailNew.IsBodyHtml = true;

        //mailNew.BodyEncoding = MailFormat.Html;
        //mailNew.IsBodyHtml = true;

        mailNew.Priority = MailPriority.Normal;
        mailNew.Attachments.Clear();

        System.Net.Mail.SmtpClient SmtpWinSiper = new System.Net.Mail.SmtpClient();
        //SmtpWinSP = "smtp.gmail.com";
        SmtpWinSiper.Host = SmtpWinSP;
        SmtpWinSiper.Port = nPuerto; //587;
        SmtpWinSiper.EnableSsl = Ssl; //true;
        //SmtpWinSiper.EnableSsl = true;
        //SmtpWinSiper.UseDefaultCredentials = false;

        SmtpWinSiper.Credentials = new System.Net.NetworkCredential(sFrom, sPass); //"soporte@winsiper.com", "Mama2010");

        try
        {
            if (sFile != null)
            {
                for (int i = 0; i < sFile.Length; i++)
                {
                    if (!string.IsNullOrEmpty(sFile[i].ToString())) mailNew.Attachments.Add(new System.Net.Mail.Attachment(sFile[i].ToString()));
                }
            }

            SmtpWinSiper.Send(mailNew);
            mailNew.Attachments.Dispose();
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception Ex)
        {
            _mensaje = Ex.Message;
            return false;
        }
        return true;
    }


}
#endregion
