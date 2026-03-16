using UM.DAL.Models.General.Interfaces;

namespace UM.DAL.Models.General
{
    public abstract class EntityBase<TKey> : IEntityBase<TKey>
    {
        public TKey Id { get; set; }
    }
}
