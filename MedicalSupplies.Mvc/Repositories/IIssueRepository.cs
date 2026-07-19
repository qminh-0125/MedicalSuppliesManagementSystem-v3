using Microsoft.EntityFrameworkCore.Storage;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public interface IIssueRepository
{
    Task<List<Issue>> GetAllReadOnlyAsync();
    Task<Issue?> GetByIdAsync(int id);
    Task AddAsync(Issue issue);
    Task SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}
