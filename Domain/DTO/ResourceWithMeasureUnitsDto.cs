namespace Domain.DTO
{
    public class ResourceWithMeasureUnitsDto
    {
        public Guid ResourceId { get; set; }
        public string ResourceName { get; set; }
        public List<MeasureUnitInfo> MeasureUnits { get; set; }
    }
}
