    namespace Boolmify.Dtos.Occasion;

    public class OccasionSearchDto
    {
        public int OccasionId { get; set; }
        public string Name { get; set; } = default!;
        public string? IconUrl { get; set; }
    }