using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record StaffPermissionGroup
{
    /// <summary>
    /// The name of the permission group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionGroupName")]
    public string? PermissionGroupName { get; init; }

    /// <summary>
    /// When <c>true</c>, the staff member’s permissions are restricted to specific IP addresses.&lt;br /&gt;
    /// When <c>false</c>, the staff member’s permissions are not restricted to specific IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpRestricted")]
    public bool? IpRestricted { get; init; }

    /// <summary>
    /// A list of the permissions allowed to the staff member. See <see href="https://developers.mindbodyonline.com/PublicDocumentation/V6#epermission-values">Permission Values</see> for descriptions of the possible permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedPermissions")]
    public IReadOnlyList<AllowedPermission>? AllowedPermissions { get; init; }

    /// <summary>
    /// A list of the permissions that the staff member is not allowed to exercise. See <see href="https://developers.mindbodyonline.com/PublicDocumentation/V6#epermission-values">Permission Values</see> for descriptions of the possible permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeniedPermissions")]
    public IReadOnlyList<DeniedPermission>? DeniedPermissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StaffPermissionGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PermissionGroupName.ValueEquals(other.PermissionGroupName)
            && IpRestricted.ValueEquals(other.IpRestricted)
            && AllowedPermissions.ValueEquals(other.AllowedPermissions)
            && DeniedPermissions.ValueEquals(other.DeniedPermissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PermissionGroupName);
        hash.AddValue(IpRestricted);
        hash.AddValue(AllowedPermissions);
        hash.AddValue(DeniedPermissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
