using Domain.Enums;

namespace Domain.Entities
{
    public class ResourceEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public StateEnum State { get; set; }
        public Guid MeasureUnitId { get; set; }

        public ResourceEntity(string name, StateEnum state, Guid measureUnitId)
        {
            Name = name;
            State = state;
            MeasureUnitId = measureUnitId;
        }
        public virtual MeasureUnitEntity MeasureUnit { get; set; }
        public virtual List<ReceiptResourceEntity> ReceiptResources { get; set; }
    }
}
