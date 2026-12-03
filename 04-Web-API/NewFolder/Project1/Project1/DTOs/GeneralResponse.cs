namespace Project1.DTOs
{
    public class GeneralResponse<T> where T : class
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
    }
}
