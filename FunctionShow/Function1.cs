using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Data.Tables;
using Azure.Storage.Queues;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using AuthorizationLevel = Microsoft.Azure.WebJobs.Extensions.Http.AuthorizationLevel;
using HttpTriggerAttribute = Microsoft.Azure.Functions.Worker.HttpTriggerAttribute;
using mvcGroupProject.Models;

namespace FunctionShow
{
    public class Function1
    {
        public static async Task Run(
         [QueueTrigger("messagequeue", Connection = "AzureWebJobsStorage")] string msg,
         ILogger log)
        {
            string storageConn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

            var table = new TableClient(storageConn, "Messages");
            await table.CreateIfNotExistsAsync();

            var processed = new Message
            {
                Name = "Processor",
                MessageText = $"{msg} - processed",
                PartitionKey = "Processed",
                RowKey = Guid.NewGuid().ToString()
            };

            await table.AddEntityAsync(processed);
            log.LogInformation($"Processed message saved: {processed.MessageText}");
        }
    }
}
