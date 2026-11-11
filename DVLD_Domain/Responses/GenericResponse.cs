namespace DVLD_Domain.Responses
{
    public class GenericResponse<T>
    {
        public T Data { get; set; }
        public string OutputMessage { get; set; }
        public bool IsSuccess { get; set; }

        public static GenericResponse<T> Success(T data, string message = "Success")
        {
            return new GenericResponse<T>
            {
                Data = data,
                OutputMessage = message,
                IsSuccess = true
            };
        }

        public static GenericResponse<T> Fail(string message)
        {
            return new GenericResponse<T>
            {
                Data = default(T),
                OutputMessage = message,
                IsSuccess = false
            };
        }
    }
}
