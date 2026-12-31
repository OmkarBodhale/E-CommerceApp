namespace E_Commerce.ProductService.Models
{
    public class ResponsePayLoad
    {
        public string? statusCode { get; set; }
        public string? statusMessage { get; set; }
        public object? jsonData
        {
            get; set;
        }
    }
}
