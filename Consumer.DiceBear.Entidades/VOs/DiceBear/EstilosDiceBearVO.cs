using System.Text.Json.Serialization;

namespace Consumer.DiceBear.Entidades.VOs.DiceBear
{
    public class EstilosDiceBearVO
    {
        [JsonPropertyName("styles")]
        public required List<string> Styles { get; set; }
    }
}
