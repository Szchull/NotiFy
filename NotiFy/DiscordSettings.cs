using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Drawing;
using System.IO;
using System.Net.Http.Headers;
using System.Net;


namespace Opera
{
    public class DiscordSettings
    {
        public async Task MesageGonder(string webhookUrl, string messageContent)
        {
            await SendDiscordMessage(webhookUrl, messageContent);
        }


        static async Task SendDiscordMessage(string webhookUrl, string contentx)
        {
            using (HttpClient client = new HttpClient())
            {
                var payload = new
                {
                    content = contentx
                };

                string jsonPayload = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                await client.PostAsync(webhookUrl, httpContent);
            }
        }

        public async Task SendDc(string message, string webhook)
        {
            using (HttpClient client = new HttpClient())
            {
                var payload = new
                {
                    content = message
                };

                string jsonPayload = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                await client.PostAsync(webhook, httpContent);
            }
        }

    }




}
