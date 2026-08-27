using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Common
{
    public sealed class ApiResponse<T>
    {
        public string Code { get; init; } = string.Empty;

        public string Message { get; init; } = string.Empty;

        public T? Data { get; init; }

        public IReadOnlyCollection<ApiError>? Errors { get; init; }

        // Parameterless ctor required for System.Text.Json deserialization in tests
        public ApiResponse()
        {
        }

        private ApiResponse(
            string code,
            string message,
            T? data,
            IReadOnlyCollection<ApiError>? errors)
        {
            Code = code;
            Message = message;
            Data = data;
            Errors = errors;
        }

        public static ApiResponse<T> Success(
            T data,
            string message = "Request successful",
            string code = ResponseCodes.Success)
        {
            return new ApiResponse<T>(
                code,
                message,
                data,
                null);
        }

        public static ApiResponse<T> Failure(
            string code,
            string message,
            IReadOnlyCollection<ApiError>? errors = null)
        {
            return new ApiResponse<T>(
                code,
                message,
                default,
                errors);
        }
    }
}
