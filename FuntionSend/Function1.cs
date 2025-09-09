using Azure.Data.Tables;
using Azure.Storage.Queues;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using mvcGroupProject.Models;
using Newtonsoft.Json;

namespace FuntionSend
{
    public class Function1
    {

        public static async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req)
        {
            string storageConn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

            
            string body = await new StreamReader(req.Body).ReadToEndAsync();
            var data = JsonConvert.DeserializeObject<Message>(body);

            if (string.IsNullOrEmpty(data?.MessageText))
                return new BadRequestObjectResult("Message cannot be empty.");

         
            data.PartitionKey = "Original";
            data.RowKey = Guid.NewGuid().ToString();

       
            var table = new TableClient(storageConn, "Messages");
            await table.CreateIfNotExistsAsync();
            await table.AddEntityAsync(data);

            var queue = new QueueClient(storageConn, "messagequeue");
            await queue.CreateIfNotExistsAsync();
            await queue.SendMessageAsync(data.MessageText);

            return new OkObjectResult($"Message saved and queued: {data.MessageText}");
        }
    }
}
