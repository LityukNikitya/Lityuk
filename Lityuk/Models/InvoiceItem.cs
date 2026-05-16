using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace WarehouseData.Models
{
    [Table("invoice_items")]
    public class InvoiceItem
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public BigInteger Id { get; set; }

        [Column("invoice_id")]
        public BigInteger InvoiceId { get; set; }

        [Column("product_article")]
        public string ProductArticle { get; set; } = string.Empty;

        [Column("quantity")]
        public int Quantity { get; set; }

        [ForeignKey("InvoiceId")]
        public Invoice Invoice { get; set; } = null!;

        [ForeignKey("ProductArticle")]
        public Product Product { get; set; } = null!;

        public InvoiceItem() { }
    }
}