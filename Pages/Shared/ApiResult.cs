namespace App_FrontEnd.Pages.Shared
{
    /// <summary>
    /// Wrapper for API call results with success/failure state.
    /// Allows distinguishing between genuine zero/empty data and API failures.
    /// </summary>
    public class ApiResult<T> where T : class
    {
        public bool Success { get; private set; }
        public T? Data { get; private set; }
        public string? ErrorMessage { get; private set; }

        private ApiResult() { }

        public static ApiResult<T> Ok(T data) => new() { Success = true, Data = data };
        public static ApiResult<T> Fail(string errorMessage) => new() { Success = false, ErrorMessage = errorMessage };
    }
}
