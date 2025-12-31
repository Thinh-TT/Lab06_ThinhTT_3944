namespace Lab06.DAL.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TaiKhoan")]
    public partial class TaiKhoan
    {
        [Key]
        [StringLength(10)]
        public string STK { get; set; }

        [Required]
        [StringLength(150)]
        public string TenNH { get; set; }

        public decimal SoDuDauKy { get; set; }
    }
}
