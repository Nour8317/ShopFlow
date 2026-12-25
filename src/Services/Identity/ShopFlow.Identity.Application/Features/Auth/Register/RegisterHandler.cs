using ShopFlow.Identity.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using ShopFlow.Identity.Domain;
using ShopFlow.Identity.Domain.Entities;
namespace ShopFlow.Identity.Application.Features.Auth.Register
{
    public class RegisterHandler
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserRepository _userRepository;

        public RegisterHandler(IPasswordHasher passwordHasher, IUserRepository userRepository)
        {
            _passwordHasher = passwordHasher;
            _userRepository = userRepository;
        }
        public async Task<RegisterResponse?> HandleAsync(RegisterRequest request, CancellationToken ct = default)
        {
            string normalizedEmail = request.Email.Trim().ToUpperInvariant();
            var exist = await _userRepository.ExistByNormalizedEmailAsync(normalizedEmail, ct);
            if(exist)
            {
                return null;
            }
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Email = request.Email.Trim(),
                NormalizedEmail = normalizedEmail,
                EmailConfirmed = false,
                SecurityStamp = Guid.NewGuid().ToString("N"),
                LockoutEnabled = true,
                AccessFailedCount = 0,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _userRepository.AddAsync(user, ct);
            await _userRepository.SaveChangesAsync(ct);
            return new RegisterResponse(user.Id, user.Email);

        }
    }
}
