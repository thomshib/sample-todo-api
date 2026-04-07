namespace TodoApi.Shared.Models;

public record ApiResponse<T>(T Data, string? Message = null);
