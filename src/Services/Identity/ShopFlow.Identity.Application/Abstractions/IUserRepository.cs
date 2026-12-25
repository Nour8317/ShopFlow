using ShopFlow.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopFlow.Identity.Application.Abstractions
{
    public interface IUserRepository
    {
        Task<bool> ExistByNormalizedEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken = default);

        Task<User?> GetByNormalizedEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken = default);

        Task AddAsync(User user, CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
