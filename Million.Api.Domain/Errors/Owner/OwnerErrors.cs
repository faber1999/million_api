using Million.Api.Domain.Abstractions;

namespace Million.Api.Domain.Errors.Owner;

public static class OwnerErrors
{
    public static Error NotFound = new(
        "Owner.NotFound",
        "The owner was not found.");

    public static Error HasAssociatedProperties = new(
        "Owner.HasAssociatedProperties",
        "Cannot delete owner because it has associated properties.");

    public static Error DeleteFailed = new(
        "Owner.DeleteFailed",
        "The owner could not be deleted.");
}