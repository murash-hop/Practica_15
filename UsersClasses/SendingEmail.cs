using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using static Practica_15.UsersClasses.InfoEmailEnding;

namespace Practica_15.UsersClasses
{
    internal class SendingEmail
    {
        private InfoEmailSending InfoEmailSending { get; set; }

        public SendingEmail(InfoEmailSending infoEmailSending)
        {
            InfoEmailSending = infoEmailSending
                ?? throw new ArgumentNullException(nameof(infoEmailSending));
        }

        public void Send()
        {
            // Добавляем обработку исключений
            try
            {
                // Вносим адрес SMTP сервера
                SmtpClient mySmtpClient =
                    new SmtpClient(InfoEmailSending.SmtpClientAdress);

                // Задаём учётные данные пользователя
                mySmtpClient.UseDefaultCredentials = false;
                // Включаем использование протокола Ssl
                mySmtpClient.EnableSsl = true;

                // Задаём учётные данные пользователя
                NetworkCredential basicAuthenticationInfo = new
                    NetworkCredential(
                    InfoEmailSending.EmailAdressFrom.EmailAdress,
                    InfoEmailSending.EmailPassword);

                mySmtpClient.Credentials = basicAuthenticationInfo;

                // Добавляем адрес откуда отправлено сообщение
                MailAddress from = new MailAddress(
                    InfoEmailSending.EmailAdressFrom.EmailAdress,
                    InfoEmailSending.EmailAdressFrom.Name);

                // Добавляем адрес куда будет отправлено сообщение
                MailAddress to = new MailAddress(
                    InfoEmailSending.EmailAdressTo.EmailAdress,
                    InfoEmailSending.EmailAdressTo.Name);

                MailMessage myMail = new MailMessage(from, to);
                MailAddress replyTo =
             new MailAddress(InfoEmailSending.EmailAdressFrom.EmailAdress);
                myMail.ReplyToList.Add(replyTo);

                // Выбираем кодировку символов в письме
                // В нашем случае UTF8
                Encoding encoding = Encoding.UTF8;

                // Задаем значение Заголовка и его кодировку
                myMail.Subject = InfoEmailSending.Subject;
                myMail.SubjectEncoding = encoding;

                // Задаём значение Сообщения и его кодировку
                myMail.Body = InfoEmailSending.Body;
                myMail.BodyEncoding = encoding;

                // Отправляем письмо
                mySmtpClient.Send(myMail);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
