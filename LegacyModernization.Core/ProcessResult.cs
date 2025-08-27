using System;

namespace LegacyModernization.Core
{
    public class ProcessResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Exception? Exception { get; set; }
        public object? Data { get; set; }

        public static ProcessResult CreateSuccess(string message = "Operation completed successfully", object? data = null)
        {
            return new ProcessResult
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ProcessResult Error(string message, Exception? exception = null)
        {
            return new ProcessResult
            {
                Success = false,
                Message = message,
                Exception = exception
            };
        }
    }

    public class ValueCalculationResult
    {
        public int TotalRecords { get; set; }
        public double TotalWeight { get; set; }
        public double TotalPostage { get; set; }
    }
}
