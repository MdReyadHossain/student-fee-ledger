namespace backend_asp_template.Helpers.Utils
{
    public class ServiceReturn<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;
    }
}
