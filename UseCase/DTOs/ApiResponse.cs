namespace Application.DTOs
{
    public class ApiResponse<T>
    {
        public T Data { get; set; } = default!; // default! để tránh lỗi CS8618 khi T là reference type, nhưng vẫn đảm bảo rằng Data sẽ được gán giá trị trước khi sử dụng.
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; } = true;

        public ApiResponse() { }
    }
}
