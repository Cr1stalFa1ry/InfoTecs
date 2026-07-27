using System;
using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Domain.Interfaces;

public interface IRewriteService
{
    Task RewriteDataAsync(IFormFile file, CancellationToken cancellationToken);
}
