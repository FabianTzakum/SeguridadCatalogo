namespace SeguridadCatalogo.Api.Entities.Common;

public abstract class SoftDeleteEntity : AuditableEntity
{
    public DateTime? DeletedAt { get; set; }
}
