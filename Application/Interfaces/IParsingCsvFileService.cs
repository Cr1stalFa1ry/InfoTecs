using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces;

public interface IParsingFileService
{
    Task<List<ValueModel>> ParsingFileAsync(IFormFile file, CancellationToken cancellationToken);
}
