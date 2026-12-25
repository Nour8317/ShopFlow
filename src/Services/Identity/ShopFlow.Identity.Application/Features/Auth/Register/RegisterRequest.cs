using System;
using System.Collections.Generic;
using System.Text;

namespace ShopFlow.Identity.Application.Features.Auth.Register;

public sealed record RegisterRequest(string Name, string Email, string Password);
