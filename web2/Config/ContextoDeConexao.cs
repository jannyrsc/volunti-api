using Microsoft.EntityFrameworkCore;
using web2.Model.Autenticacao;
using web2.Model.Autenticacao.Enums;
using web2.Model.Endereco;
using web2.Model.Vaga;
using web2.Model.Vaga.@enum;

namespace web2.Config
{
    public class ContextoDeConexao : DbContext
    {
        public ContextoDeConexao()
        {
        }

        public ContextoDeConexao(DbContextOptions<ContextoDeConexao> options)
            : base(options)
        {
        }

        public DbSet<VagaEntidade> Vagas { get; set; }
        public DbSet<CidadeEntidade> Cidades { get; set; }
        public DbSet<EstadoEntidade> Estados { get; set; }
        public DbSet<EmpresaEntidade> Empresas { get; set; }
        public DbSet<PerfilEntidade> Perfis { get; set; }
        public DbSet<UsuarioEntidade> Usuarios { get; set; }
        public DbSet<CandidatoEntidade> Candidatos { get; set; }
        public DbSet<VagaCandidatoEntidade> VagasCandidatos { get; set; }
        public DbSet<CurriculoEntidade> Curriculos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Server=localhost;Port=5432;Database=web2;User Id=postgres;Password=18?!Kn70/8465");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configura a enumeração PerfilEnum para ser armazenada como string no banco de dados
            modelBuilder.Entity<PerfilEntidade>()
                .Property(p => p.PerTxNome)
                .HasConversion(
                    v => v.ToString(),  // Converte o enum para string ao salvar no banco
                    v => (PerfilEnum)Enum.Parse(typeof(PerfilEnum), v)  // Converte a string de volta para enum ao ler do banco
                );

            modelBuilder.Entity<VagaEntidade>()
              .Property(v => v.VagTxFormacao)
              .HasConversion(
                  v => v.ToString(),  // Converte o enum para string ao salvar no banco
                  v => (FormacaoEnum)Enum.Parse(typeof(FormacaoEnum), v)  // Converte a string de volta para enum ao ler do banco
              );

            modelBuilder.Entity<VagaEntidade>()
             .Property(v => v.VagTxExperiencia)
             .HasConversion(
                 v => v.ToString(),  // Converte o enum para string ao salvar no banco
                 v => (ExperienciaEnum)Enum.Parse(typeof(ExperienciaEnum), v)  // Converte a string de volta para enum ao ler do banco
             );

            modelBuilder.Entity<VagaEntidade>()
             .Property(v => v.VagTxModalidade)
             .HasConversion(
                 v => v.ToString(),  // Converte o enum para string ao salvar no banco
                 v => (ModalidadeEnum)Enum.Parse(typeof(ModalidadeEnum), v)  // Converte a string de volta para enum ao ler do banco
             );

            modelBuilder.Entity<VagaEntidade>()
             .Property(v => v.VagTxTipo)
             .HasConversion(
                 v => v.ToString(),  // Converte o enum para string ao salvar no banco
                 v => (TipoVagaEnum)Enum.Parse(typeof(TipoVagaEnum), v)  // Converte a string de volta para enum ao ler do banco
             );
        }
    }
}
