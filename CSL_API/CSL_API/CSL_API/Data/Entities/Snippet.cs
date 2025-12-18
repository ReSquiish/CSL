using System.ComponentModel.DataAnnotations.Schema;

namespace CSL_API.Data.Entities
{
    public class Snippet
    {
        public Guid Id { get; set; }

        public Guid LanguageId { get; set; }
        [ForeignKey("LanguageId")]
        public virtual Language? Language { get; set; }

        public Guid TypeId { get; set; }
        [ForeignKey("TypeId")]
        public virtual Type? Type { get; set; }

        public required string Code { get; set; }
        public required string Description { get; set; }
    }
}
