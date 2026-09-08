using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace DotNet_Template_31.helper
{
    public static class Operations
    {
        public static readonly
            OperationAuthorizationRequirement
            Create = new() { Name = "Create" };

        public static readonly
            OperationAuthorizationRequirement
            Read = new() { Name = "Read" };

        public static readonly
            OperationAuthorizationRequirement
            Update = new() { Name = "Update" };

        public static readonly
            OperationAuthorizationRequirement
            Delete = new() { Name = "Delete" };
    }
}
