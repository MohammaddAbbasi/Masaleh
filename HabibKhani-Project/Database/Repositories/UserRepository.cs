using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using Database.Context;
using Microsoft.EntityFrameworkCore;

namespace Database.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MasalehDbContext _context;

    public UserRepository(MasalehDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default)
    {
        return _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken ct = default)
    {
        return _context.Users.AnyAsync(u => u.Email == normalizedEmail, ct);
    }

    public Task<List<AdminUserDto>> GetAllWithOrderCountAsync(CancellationToken ct = default)
    {
        return _context.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new AdminUserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role.ToString(),
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                OrderCount = u.Orders.Count
            })
            .ToListAsync(ct);
    }

    public Task<int> CountAsync(CancellationToken ct = default)
    {
        return _context.Users.CountAsync(ct);
    }

    public Task AddAsync(User user, CancellationToken ct = default)
    {
        return _context.Users.AddAsync(user, ct).AsTask();
    }
}
