using Domain.Enums;

namespace Domain.Entities
{
    public class MeasureUnitEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public StateEnum State { get; set; }

        public MeasureUnitEntity(string name, StateEnum state)
        {
            Name = name;
            State = state;
        }
        public virtual List<ResourceEntity>? Resources { get; set; }
        public virtual List<ReceiptResourceEntity>? ReceiptResources { get; set; }
    }
}
