using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public class IssueRepository : IIssueRepository
{
    private readonly AppDbContext _context;

    public IssueRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Issue>> GetAllReadOnlyAsync()
    {
        return _context.Issues
            .Include(i => i.IssueItems)
                .ThenInclude(ii => ii.Supply)
            .AsNoTracking()
            .OrderByDescending(i => i.IssueDate)
            .ToListAsync();
    }

    public Task<Issue?> GetByIdAsync(int id)
    {
        return _context.Issues
            .Include(i => i.IssueItems)
                .ThenInclude(ii => ii.Supply)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task AddAsync(Issue issue)
    {
        await _context.Issues.AddAsync(issue);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return _context.Database.BeginTransactionAsync();
    }
}
