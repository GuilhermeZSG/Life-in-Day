using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeInDay.Models
{
    [Table("habitos_modelo")]
    public class HabitoModelo
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("tipo")]
        public string Tipo { get; set; } = "sim_nao";

        [Column("unidade")]
        public string? Unidade { get; set; }

        [Column("meta_padrao")]
        public decimal? MetaPadrao { get; set; }

        [Column("ativo")]
        public bool Ativo { get; set; } = true;
    }
}