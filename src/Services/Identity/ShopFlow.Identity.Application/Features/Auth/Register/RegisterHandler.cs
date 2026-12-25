using System;
using System.Collections.Generic;
using System.Text;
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
            if(exist != null)
            {
                return Exception();
            }
            
        }
    }
}
