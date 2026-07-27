using System;
using Domain.Models;

namespace Domain.Interfaces;

public interface IOutputValuesService
{
    Task<List<ValueModel>> GetLastTenValuesAsync(string fileName, CancellationToken cancellationToken);
}
