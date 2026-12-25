using Microsoft.AspNetCore.Identity;
using ShopFlow.Identity.Application.Abstractions;
using ShopFlow.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopFlow.Identity.Infrastructure.Persistence.Security
{
    public class PasswordHasherAdapter : IPasswordHasher
    {
        private readonly PasswordHasher<User> passwordHasher;
        public PasswordHasherAdapter()
        {
            this.passwordHasher = new PasswordHasher<User>();
        }

        public string HashPassword(User user, string password)
        {
            return passwordHasher.HashPassword(user, password);
        }

        public bool VerifyPassword(User user, string passwordHash, string password)
        {
            PasswordVerificationResult compatible = passwordHasher.VerifyHashedPassword(user, passwordHash, password);
            if(compatible == PasswordVerificationResult.Failed)
            {
                return false;
            }
            return true;
        }
    }
}
