using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Domain.Interfaces;

public interface ICsvImportService
{
    Task Upload(IFormFile file, CancellationToken cancellationToken);
}
