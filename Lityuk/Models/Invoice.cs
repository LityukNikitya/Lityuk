using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace WarehouseData.Models
{
    [Table("invoices")]
    public class Invoice
    {
        public static BigInteger InvoiceCounter = BigInteger.Zero;

        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public BigInteger Id { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }

        [Column("type")]
        public string Type { get; set; } = string.Empty; 

        [Column("org_id")]
        public BigInteger OrgId { get; set; }

        [Column("warehouse_id")]
        public BigInteger WarehouseId { get; set; }


        [Column("target_org_id")]
        public BigInteger? TargetOrgId { get; set; }

        [Column("target_warehouse_id")]
        public BigInteger? TargetWarehouseId { get; set; }

        [ForeignKey("OrgId")]
        public Organization Organization { get; set; } = null!;

        [ForeignKey("WarehouseId")]
        public Warehouse Warehouse { get; set; } = null!;

        [ForeignKey("TargetOrgId")]
        public Organization? TargetOrganization { get; set; }

        [ForeignKey("TargetWarehouseId")]
        public Warehouse? TargetWarehouse { get; set; }

        public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

        public Invoice()
        {
            Date = DateTime.Now;
        }
    }
}