namespace DRSupplements_APIs.Responses
{
    public class ResponseModel
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = "Something Was Wrong";
        public object Data { get; set; } = null;
    }
}
