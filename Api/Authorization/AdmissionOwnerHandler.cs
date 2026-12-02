using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Abstractions.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Api.Authorization;

public sealed class AdmissionOwnerHandler(IAppDbContext dbContext)
    : AuthorizationHandler<AdmissionOwnerRequirement, Guid>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AdmissionOwnerRequirement requirement,
        Guid admissionId)
    {
        if (context.User.IsInRole("Registrar") || context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return;
        }

        var sub = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(sub, out var currentUserId))
        {
            return;
        }

        var currentUserStudentId = await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == currentUserId)
            .Select(u => u.StudentId)
            .FirstOrDefaultAsync();

        if (!currentUserStudentId.HasValue)
        {
            return;
        }

        var admissionStudentId = await dbContext.Admissions
            .AsNoTracking()
            .Where(a => a.Id == admissionId)
            .Select(a => (Guid?)a.StudentId)
            .FirstOrDefaultAsync();

        if (admissionStudentId.HasValue && admissionStudentId.Value == currentUserStudentId.Value)
        {
            context.Succeed(requirement);
        }
    }
}