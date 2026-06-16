namespace E_Commerce.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string  Name        { get; set; } = null!;
        public string  Description { get; set; } = null!;
        public string  PictureUrl  { get; set; } = null!;
        public decimal Price       { get; set; }

        // ── Relationships ─────────────────────────────────────────────────────
        public int          BrandId { get; set; }
        public ProductBrand Brand   { get; set; } = null!;

        public int         TypeId { get; set; }
        public ProductType Type   { get; set; } = null!;
    }
}
