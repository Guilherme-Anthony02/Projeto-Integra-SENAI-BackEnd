using Microsoft.EntityFrameworkCore;
using ResPro.Api.Models;

namespace ResPro.Api.Data;

// Configuração do mapeamento das entidades do banco de dados (PostgreSQL / Supabase).
public partial class ResiControlContext : DbContext
{
    public ResiControlContext(DbContextOptions<ResiControlContext> options) : base(options) { }

    public virtual DbSet<Anuncio> Anuncios { get; set; }

    public virtual DbSet<Destinacao> Destinacoes { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<ImagemAnuncio> ImagensAnuncios { get; set; }

    public virtual DbSet<ItemNegociacao> ItensNegociacao { get; set; }

    public virtual DbSet<LocalArmazenamento> LocaisArmazenamento { get; set; }

    public virtual DbSet<LoteResiduo> LotesResiduos { get; set; }

    public virtual DbSet<Mensagem> Mensagens { get; set; }

    public virtual DbSet<Negociacao> Negociacoes { get; set; }

    public virtual DbSet<Residuo> Residuos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");

        modelBuilder.Entity<Anuncio>(entity =>
        {
            entity.HasKey(e => e.IdAnuncio).HasName("pk_anuncios");
            entity.ToTable("anuncios");

            entity.HasIndex(e => e.IdLote, "ix_anuncios_id_lote");

            entity.Property(e => e.IdAnuncio).HasColumnName("id_anuncio");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.Titulo).HasMaxLength(150).HasColumnName("titulo");
            entity.Property(e => e.Descricao).HasColumnType("text").HasColumnName("descricao");
            entity.Property(e => e.QuantidadeOfertada).HasPrecision(10, 2).HasColumnName("quantidade_ofertada");
            entity.Property(e => e.Preco).HasPrecision(10, 2).HasColumnName("preco");
            entity.Property(e => e.DataPublicacao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("data_publicacao");
            entity.Property(e => e.DataExpiracao).HasColumnName("data_expiracao");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("ATIVO")
                .HasColumnName("status");
            entity.Property(e => e.Modalidade)
                .HasMaxLength(30)
                .HasColumnName("modalidade");

            entity.HasOne(d => d.Lote).WithMany(p => p.Anuncios)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("anuncios_ibfk_1");
        });

        modelBuilder.Entity<Destinacao>(entity =>
        {
            entity.HasKey(e => e.IdDestinacao).HasName("pk_destinacoes");
            entity.ToTable("destinacoes");

            entity.HasIndex(e => e.IdEmpresaDestinataria, "fk_destinacoes_destinataria_idx");
            entity.HasIndex(e => e.IdEmpresaRemetente, "fk_destinacoes_empresas1_idx");

            entity.Property(e => e.IdDestinacao).HasColumnName("id_destinacao");
            entity.Property(e => e.IdEmpresaRemetente).HasColumnName("id_empresa_remetente");
            entity.Property(e => e.IdEmpresaDestinataria).HasColumnName("id_empresa_destinataria");
            entity.Property(e => e.TipoDestinacao)
                .HasMaxLength(40)
                .HasColumnName("tipo_destinacao");
            entity.Property(e => e.DataDestinacao).HasColumnName("data_destinacao");

            entity.HasOne(d => d.EmpresaDestinataria).WithMany(p => p.DestinacoesRecebidas)
                .HasForeignKey(d => d.IdEmpresaDestinataria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_destinacoes_destinataria");

            entity.HasOne(d => d.EmpresaRemetente).WithMany(p => p.DestinacoesEnviadas)
                .HasForeignKey(d => d.IdEmpresaRemetente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_destinacoes_empresas1");

            entity.HasMany(d => d.Negociacoes).WithMany(p => p.Destinacoes)
                .UsingEntity<Dictionary<string, object>>(
                    "DestinacoesNegociacoes",
                    r => r.HasOne<Negociacao>().WithMany()
                        .HasForeignKey("IdNegociacao")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_destinacoes_has_negociacoes_negociacoes1"),
                    l => l.HasOne<Destinacao>().WithMany()
                        .HasForeignKey("IdDestinacao")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_destinacoes_has_negociacoes_destinacoes1"),
                    j =>
                    {
                        j.HasKey("IdDestinacao", "IdNegociacao").HasName("pk_destinacoes_negociacoes");
                        j.ToTable("destinacoes_negociacoes");
                        j.HasIndex(new[] { "IdDestinacao" }, "fk_destinacoes_has_negociacoes_destinacoes1_idx");
                        j.HasIndex(new[] { "IdNegociacao" }, "fk_destinacoes_has_negociacoes_negociacoes1_idx");
                        j.IndexerProperty<int>("IdDestinacao").HasColumnName("id_destinacao");
                        j.IndexerProperty<int>("IdNegociacao").HasColumnName("id_negociacao");
                    });
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa).HasName("pk_empresas");
            entity.ToTable("empresas");

            entity.HasIndex(e => e.Cnpj, "uq_empresas_cnpj").IsUnique();

            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.RazaoSocial).HasMaxLength(150).HasColumnName("razao_social");
            entity.Property(e => e.NomeFantasia).HasMaxLength(150).HasColumnName("nome_fantasia");
            entity.Property(e => e.Cnpj).HasMaxLength(14).IsFixedLength().HasColumnName("cnpj");
            entity.Property(e => e.Email).HasMaxLength(150).HasColumnName("email");
            entity.Property(e => e.Telefone).HasMaxLength(20).HasColumnName("telefone");
            entity.Property(e => e.Cep).HasMaxLength(8).IsFixedLength().HasColumnName("cep");
            entity.Property(e => e.Logradouro).HasMaxLength(150).HasColumnName("logradouro");
            entity.Property(e => e.Numero).HasMaxLength(10).HasColumnName("numero");
            entity.Property(e => e.Bairro).HasMaxLength(100).HasColumnName("bairro");
            entity.Property(e => e.Cidade).HasMaxLength(100).HasColumnName("cidade");
            entity.Property(e => e.Estado).HasMaxLength(2).IsFixedLength().HasColumnName("estado");
            entity.Property(e => e.Situacao)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("PENDENTE")
                .HasColumnName("situacao");
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValue(true)
                .HasColumnName("ativo");
        });

        modelBuilder.Entity<ImagemAnuncio>(entity =>
        {
            entity.HasKey(e => e.IdImagem).HasName("pk_imagens_anuncios");
            entity.ToTable("imagens_anuncios");

            entity.HasIndex(e => e.IdAnuncio, "ix_imagens_anuncios_id_anuncio");

            entity.Property(e => e.IdImagem).HasColumnName("id_imagem");
            entity.Property(e => e.IdAnuncio).HasColumnName("id_anuncio");
            entity.Property(e => e.UrlImagem).HasMaxLength(500).HasColumnName("url_imagem");
            entity.Property(e => e.OrdemImagem).HasColumnName("ordem_imagem");

            entity.HasOne(d => d.Anuncio).WithMany(p => p.Imagens)
                .HasForeignKey(d => d.IdAnuncio)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItemNegociacao>(entity =>
        {
            entity.HasKey(e => e.IdItem).HasName("pk_itens_negociacao");
            entity.ToTable("itens_negociacao");

            entity.HasIndex(e => e.IdLote, "ix_itens_negociacao_id_lote");
            entity.HasIndex(e => e.IdNegociacao, "ix_itens_negociacao_id_negociacao");

            entity.Property(e => e.IdItem).HasColumnName("id_item");
            entity.Property(e => e.IdNegociacao).HasColumnName("id_negociacao");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.Quantidade).HasPrecision(10, 2).HasColumnName("quantidade");

            entity.HasOne(d => d.Lote).WithMany(p => p.ItensNegociacao)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("itens_negociacao_ibfk_2");

            entity.HasOne(d => d.Negociacao).WithMany(p => p.ItensNegociacao)
                .HasForeignKey(d => d.IdNegociacao)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("itens_negociacao_ibfk_1");
        });

        modelBuilder.Entity<LocalArmazenamento>(entity =>
        {
            entity.HasKey(e => e.IdLocal).HasName("pk_locais_armazenamento");
            entity.ToTable("locais_armazenamento");

            entity.HasIndex(e => e.IdEmpresa, "ix_locais_armazenamento_id_empresa");

            entity.Property(e => e.IdLocal).HasColumnName("id_local");
            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.Nome).HasMaxLength(100).HasColumnName("nome");
            entity.Property(e => e.Descricao).HasMaxLength(255).HasColumnName("descricao");
            entity.Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValue(true)
                .HasColumnName("ativo");

            entity.HasOne(d => d.Empresa).WithMany(p => p.LocaisArmazenamento)
                .HasForeignKey(d => d.IdEmpresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("locais_armazenamento_ibfk_1");
        });

        modelBuilder.Entity<LoteResiduo>(entity =>
        {
            entity.HasKey(e => e.IdLote).HasName("pk_lotes_residuos");
            entity.ToTable("lotes_residuos");

            entity.HasIndex(e => e.IdResiduo, "fk_lotes_residuos_residuos1_idx");

            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.IdResiduo).HasColumnName("id_residuo");
            entity.Property(e => e.QuantidadeInicial).HasPrecision(10, 2).HasColumnName("quantidade_inicial");
            entity.Property(e => e.DataGeracao).HasColumnName("data_geracao");
            entity.Property(e => e.StatusReaproveitamento)
                .HasMaxLength(30)
                .HasColumnName("status_reaproveitamento");

            entity.HasOne(d => d.Residuo).WithMany(p => p.LotesResiduos)
                .HasForeignKey(d => d.IdResiduo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_lotes_residuos_residuos1");
        });

        modelBuilder.Entity<Mensagem>(entity =>
        {
            entity.HasKey(e => e.IdMensagem).HasName("pk_mensagens");
            entity.ToTable("mensagens");

            entity.HasIndex(e => e.IdNegociacao, "fk_mensagens_negociacoes1_idx");
            entity.HasIndex(e => e.IdUsuario, "fk_mensagens_usuarios1_idx");

            entity.Property(e => e.IdMensagem).HasColumnName("id_mensagem");
            entity.Property(e => e.IdNegociacao).HasColumnName("id_negociacao");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Conteudo).HasColumnType("text").HasColumnName("mensagem");
            entity.Property(e => e.DataEnvio).HasColumnName("data_envio");

            entity.HasOne(d => d.Negociacao).WithMany(p => p.Mensagens)
                .HasForeignKey(d => d.IdNegociacao)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_mensagens_negociacoes1");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Mensagens)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mensagens_usuarios1");
        });

        modelBuilder.Entity<Negociacao>(entity =>
        {
            entity.HasKey(e => e.IdNegociacao).HasName("pk_negociacoes");
            entity.ToTable("negociacoes");

            entity.HasIndex(e => e.IdEmpresaSolicitante, "ix_negociacoes_id_empresa_solicitante");
            entity.HasIndex(e => e.IdAnuncio, "negociacoes_ibfk_1");

            entity.Property(e => e.IdNegociacao).HasColumnName("id_negociacao");
            entity.Property(e => e.IdAnuncio).HasColumnName("id_anuncio");
            entity.Property(e => e.IdEmpresaSolicitante).HasColumnName("id_empresa_solicitante");
            entity.Property(e => e.QuantidadeSolicitada).HasPrecision(12, 3).HasColumnName("quantidade_solicitada");
            entity.Property(e => e.ValorNegociado).HasPrecision(10, 2).HasColumnName("valor_negociado");
            entity.Property(e => e.DataSolicitacao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("data_solicitacao");
            entity.Property(e => e.DataConclusao)
                .IsRequired(false)
                .HasColumnName("data_conclusao");
            entity.Property(e => e.FormaPagamento)
                .HasMaxLength(30)
                .HasColumnName("forma_pagamento");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("PENDENTE")
                .HasColumnName("status");

            entity.HasOne(d => d.Anuncio).WithMany(p => p.Negociacoes)
                .HasForeignKey(d => d.IdAnuncio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("negociacoes_ibfk_1");

            entity.HasOne(d => d.EmpresaSolicitante).WithMany(p => p.Negociacoes)
                .HasForeignKey(d => d.IdEmpresaSolicitante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("negociacoes_ibfk_2");
        });

        modelBuilder.Entity<Residuo>(entity =>
        {
            entity.HasKey(e => e.IdResiduo).HasName("pk_residuos");
            entity.ToTable("residuos");

            entity.HasIndex(e => e.IdLocalArmazenamento, "fk_residuos_locais_armazenamento1_idx");
            entity.HasIndex(e => e.IdUsuario, "fk_residuos_usuarios1_idx");

            entity.Property(e => e.IdResiduo).HasColumnName("id_residuo");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.IdLocalArmazenamento).HasColumnName("id_local_armazenamento");
            entity.Property(e => e.Nome).HasMaxLength(150).HasColumnName("nome");
            entity.Property(e => e.Descricao).HasMaxLength(255).HasColumnName("descricao");
            entity.Property(e => e.Classificacao)
                .HasMaxLength(30)
                .HasColumnName("classificacao");
            entity.Property(e => e.UnidadeMedida)
                .HasMaxLength(20)
                .HasColumnName("unidade_medida");
            entity.Property(e => e.DataCadastro).HasColumnName("data_cadastro");
            entity.Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValue(true)
                .HasColumnName("ativo");

            entity.HasOne(d => d.LocalArmazenamento).WithMany(p => p.Residuos)
                .HasForeignKey(d => d.IdLocalArmazenamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_residuos_locais_armazenamento1");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Residuos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_residuos_usuarios1");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("pk_usuarios");
            entity.ToTable("usuarios");

            entity.HasIndex(e => e.Cpf, "uq_usuarios_cpf").IsUnique();
            entity.HasIndex(e => e.Email, "uq_usuarios_email").IsUnique();
            entity.HasIndex(e => e.IdEmpresa, "ix_usuarios_id_empresa");

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.Nome).HasMaxLength(150).HasColumnName("nome");
            entity.Property(e => e.Cpf).HasMaxLength(11).IsFixedLength().HasColumnName("cpf");
            entity.Property(e => e.Email).HasMaxLength(150).HasColumnName("email");
            entity.Property(e => e.Senha).HasMaxLength(255).HasColumnName("senha");
            entity.Property(e => e.Telefone).HasMaxLength(20).HasColumnName("telefone");
            entity.Property(e => e.Cargo)
                .HasMaxLength(30)
                .HasColumnName("cargo");
            entity.Property(e => e.PodeAnunciar)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("pode_anunciar");
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValue(true)
                .HasColumnName("ativo");

            entity.HasOne(d => d.Empresa).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdEmpresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuarios_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}