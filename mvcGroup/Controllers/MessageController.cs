using Azure.Data.Tables;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using mvcGroupProject.Models;

namespace mvcGroup.Controllers
{
    public class MessageController : Controller
    {
        private readonly string functionUrl = "https://<your-function-app>.azurewebsites.net/api/SendMessage";
        private readonly string storageConn = "Your_Azure_Storage_Connection_String";

        public IActionResult Index() => View();

        // POST: Send message to Function 1
        [HttpPost]
        public async Task<IActionResult> Send(string name, string message)
        {
            using var client = new HttpClient();
            var payload = new
            {
                Name = name,
                MessageText = message
            };

            var content = new StringContent(JsonSerializer.Serialize(payload),
                Encoding.UTF8, "application/json");

            await client.PostAsync(functionUrl, content);

            return RedirectToAction("List");
        }

        // GET: Display all messages
        public IActionResult List()
        {
            var table = new TableClient(storageConn, "Messages");
            var messages = table.Query<Message>();
            return View(messages);
        }
    }
}
