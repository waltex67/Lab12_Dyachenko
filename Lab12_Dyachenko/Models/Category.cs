using System.Text.Json.Serialization;

namespace Lab12_Dyachenko.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Product> Products { get; set; } = new();
    }
}