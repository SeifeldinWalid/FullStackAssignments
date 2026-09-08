using DotNet_Template_31.Enums;
using DotNet_Template_31.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.Security.Claims;

namespace DotNet_Template_31.Authorization
{
    public class TaskAuthorizationHandler
        : AuthorizationHandler<OperationAuthorizationRequirement, TaskItem>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            TaskManagementRequirement requirement,
            TaskItem resource)
        {
            // 1. Get User ID and Role from the JWT claims
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = context.User.FindFirst(ClaimTypes.Role)?.Value;

            // 2. ASSIGNMENT RULE: Admins bypass the ownership check entirely
            if (role == nameof(Role.Admin)) // Or simply "Admin" if you prefer
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // 3. YOUR EXISTING LOGIC: Users succeed if they own the task
            if (resource.UserId.ToString() == userId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask; // If neither is true, returns 403 Forbidden
        }
    }
}
