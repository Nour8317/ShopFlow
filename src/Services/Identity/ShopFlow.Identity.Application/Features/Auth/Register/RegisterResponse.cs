using System;
using System.Collections.Generic;
using System.Text;

namespace ShopFlow.Identity.Application.Features.Auth.Register;

public sealed record RegisterResponse(Guid Id, string Email);

