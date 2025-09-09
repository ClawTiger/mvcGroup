using Azure;

using Azure.Data.Tables;

namespace mvcGroupProject.Models
{
    public class Message : ITableEntity
    {
        public string Name { get; set; }       
        public string MessageText { get; set; } 
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
