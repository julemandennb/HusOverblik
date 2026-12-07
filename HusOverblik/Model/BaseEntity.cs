using System.Text.Json.Serialization;

namespace HusOverblik.Model
{
    public abstract class BaseEntity
    {
        [JsonIgnore]
        public int Id { get; set; }

        public Guid Uuid { get; set; } = Guid.NewGuid();
    }
}
