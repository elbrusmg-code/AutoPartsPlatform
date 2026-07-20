using AutoParts.Business.Features.Reports.Dtos;

namespace AutoParts.Business.Features.Reports.Interfaces;

public interface IReportService
{
    Task<CreateReportResult> CreateAsync(
        int reporterUserId,
        CreateReportRequest request,
        CancellationToken cancellationToken = default);
}

public enum CreateReportOutcome
{
    Created,
    Invalid,
    NotFound,
    Forbidden,
    Duplicate
}

public record CreateReportResult(
    CreateReportOutcome Outcome,
    string Message,
    CreatedReportDto? Report = null);
