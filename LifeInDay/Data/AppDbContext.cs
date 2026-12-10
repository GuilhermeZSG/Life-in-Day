using LifeInDay.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace LifeInDay.Data
{
    public class BancoContext : DbContext
    {
        public DbSet<LifeInDay.Models.User> ControleUsuarios { get; set; }
        public DbSet<HabitoModelo> HabitosModelo { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string conexao = "server=127.0.0.1;port=3306;database=vida_em_dia;user=root;";
            // var versao = new MariaDbServerVersion(new Version(8, 0, 0));
            options.UseMySql(conexao, ServerVersion.AutoDetect(conexao));
            // base.OnConfiguring(options);
        }
    }
}
