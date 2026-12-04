using Microsoft.EntityFrameworkCore;
using ResPro.Api.Models;

namespace ResPro.Api.Data;

public partial class ResiControlContext : DbContext
{
    public ResiControlContext(DbContextOptions<ResiControlContext> options) : base(options) { }

    public virtual DbSet<Anuncio> Anuncios { get; set; }
    public virtual DbSet<Destinaco> Destinacoes { get; set; }
    public virtual DbSet<Empresa> Empresas { get; set; }
    public virtual DbSet<Imagen> Imagens { get; set; }
    public virtual DbSet<ItensNegociacao> ItensNegociacaos { get; set; }
    public virtual DbSet<LocaisArmazenamento> LocaisArmazenamentos { get; set; }
    public virtual DbSet<LotesResiduo> LotesResiduos { get; set; }
    public virtual DbSet<Mensagen> Mensagens { get; set; }
    public virtual DbSet<Negociaco> Negociacoes { get; set; }
    public virtual DbSet<Residuo> Residuos { get; set; }
    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("utf8mb4_unicode_ci").HasCharSet("utf8mb4");

        modelBuilder.Entity<Anuncio>(entity =>
        {
            entity.HasKey(e => e.IdAnuncio).HasName("PRIMARY");
            entity.ToTable("anuncios");

            entity.HasIndex(e => e.IdLote, "id_lote");

            entity.Property(e => e.IdAnuncio).HasColumnName("id_anuncio");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.Titulo).HasMaxLength(150).HasColumnName("titulo");
            entity.Property(e => e.Descricao).HasColumnType("text").HasColumnName("descricao");
            entity.Property(e => e.QuantidadeOfertada).HasPrecision(10, 2).HasColumnName("quantidade_ofertada");
            entity.Property(e => e.Preco).HasPrecision(10, 2).HasColumnName("preco");
            entity.Property(e => e.DataPublicacao).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnType("datetime").HasColumnName("data_publicacao");
            entity.Property(e => e.DataExpiracao).HasColumnName("data_expiracao");
            entity.Property(e => e.Status).HasDefaultValueSql("'ATIVO'").HasColumnType("enum('ATIVO','PAUSADO','ENCERRADO')").HasColumnName("status");
            entity.Property(e => e.Modalidade).HasColumnType("enum('VENDA','DOAÇÃO','TROCA')").HasColumnName("modalidade");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.Anuncios)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("anuncios_ibfk_1");
        });

        modelBuilder.Entity<Destinaco>(entity =>
        {
            entity.HasKey(e => e.IdDestinacao).HasName("PRIMARY");
            entity.ToTable("destinacoes");

            entity.HasIndex(e => e.IdEmpresaDestinataria, "fk_destinacoes_destinataria_idx");
            entity.HasIndex(e => e.IdEmpresaRemetente, "fk_destinacoes_empresas1_idx");

            entity.Property(e => e.IdDestinacao).HasColumnName("id_destinacao");
            entity.Property(e => e.IdEmpresaRemetente).HasColumnName("id_empresa_remetente");
            entity.Property(e => e.IdEmpresaDestinataria).HasColumnName("id_empresa_destinataria");
            entity.Property(e => e.TipoDestinacao).HasColumnType("enum('REUTILIZAÇÃO','RECICLAGEM','TRATAMENTO')").HasColumnName("tipo_destinacao");
            entity.Property(e => e.DataDestinacao).HasColumnType("datetime").HasColumnName("data_destinacao");

            entity.HasOne(d => d.IdEmpresaDestinatariaNavigation).WithMany(p => p.DestinacoIdEmpresaDestinatariaNavigations)
                .HasForeignKey(d => d.IdEmpresaDestinataria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_destinacoes_destinataria");

            entity.HasOne(d => d.IdEmpresaRemetenteNavigation).WithMany(p => p.DestinacoIdEmpresaRemetenteNavigations)
                .HasForeignKey(d => d.IdEmpresaRemetente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_destinacoes_empresas1");

            entity.HasMany(d => d.IdNegociacaos).WithMany(p => p.IdDestinacaos)
                .UsingEntity<Dictionary<string, object>>(
                    "DestinacoesNegociaco",
                    r => r.HasOne<Negociaco>().WithMany()
                        .HasForeignKey("IdNegociacao")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_destinacoes_has_negociacoes_negociacoes1"),
                    l => l.HasOne<Destinaco>().WithMany()
                        .HasForeignKey("IdDestinacao")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_destinacoes_has_negociacoes_destinacoes1"),
                    j =>
                    {
                        j.HasKey("IdDestinacao", "IdNegociacao").HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("destinacoes_negociacoes");
                        j.HasIndex(new[] { "IdDestinacao" }, "fk_destinacoes_has_negociacoes_destinacoes1_idx");
                        j.HasIndex(new[] { "IdNegociacao" }, "fk_destinacoes_has_negociacoes_negociacoes1_idx");
                        j.IndexerProperty<int>("IdDestinacao").HasColumnName("id_destinacao");
                        j.IndexerProperty<int>("IdNegociacao").HasColumnName("id_negociacao");
                    });
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa).HasName("PRIMARY");
            entity.ToTable("empresas");

            entity.HasIndex(e => e.Cnpj, "cnpj").IsUnique();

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
            entity.Property(e => e.DataCadastro).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnType("datetime").HasColumnName("data_cadastro");
            entity.Property(e => e.Ativo).IsRequired().HasDefaultValueSql("'1'").HasColumnName("ativo");
        });

        modelBuilder.Entity<Imagen>(entity =>
        {
            entity.HasKey(e => e.IdImagem).HasName("PRIMARY");
            entity.ToTable("imagens");

            entity.HasIndex(e => e.IdLote, "idx_imagens_lote");
            entity.HasIndex(e => e.IdResiduo, "idx_imagens_residuo");

            entity.Property(e => e.IdImagem).HasColumnName("id_imagem");
            entity.Property(e => e.IdResiduo).HasColumnName("id_residuo");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.CaminhoRelativo).HasMaxLength(500).HasColumnName("caminho_relativo");
            entity.Property(e => e.NomeOriginal).HasMaxLength(255).HasColumnName("nome_original");
            entity.Property(e => e.TipoConteudo).HasMaxLength(100).HasColumnName("tipo_conteudo");
            entity.Property(e => e.TamanhoBytes).HasColumnName("tamanho_bytes");
            entity.Property(e => e.Ordem).HasColumnName("ordem");
            entity.Property(e => e.DataUpload).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnType("datetime").HasColumnName("data_upload");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.Imagens)
                .HasForeignKey(d => d.IdLote)
                .HasConstraintName("fk_imagens_lotes");

            entity.HasOne(d => d.IdResiduoNavigation).WithMany(p => p.Imagens)
                .HasForeignKey(d => d.IdResiduo)
                .HasConstraintName("fk_imagens_residuos");
        });

        modelBuilder.Entity<ItensNegociacao>(entity =>
        {
            entity.HasKey(e => e.IdItem).HasName("PRIMARY");
            entity.ToTable("itens_negociacao");

            entity.HasIndex(e => e.IdLote, "id_lote");
            entity.HasIndex(e => e.IdNegociacao, "id_negociacao");

            entity.Property(e => e.IdItem).HasColumnName("id_item");
            entity.Property(e => e.IdNegociacao).HasColumnName("id_negociacao");
            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.Quantidade).HasPrecision(10, 2).HasColumnName("quantidade");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.ItensNegociacaos)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("itens_negociacao_ibfk_2");

            entity.HasOne(d => d.IdNegociacaoNavigation).WithMany(p => p.ItensNegociacaos)
                .HasForeignKey(d => d.IdNegociacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("itens_negociacao_ibfk_1");
        });

        modelBuilder.Entity<LocaisArmazenamento>(entity =>
        {
            entity.HasKey(e => e.IdLocal).HasName("PRIMARY");
            entity.ToTable("locais_armazenamento");

            entity.HasIndex(e => e.IdEmpresa, "id_empresa");

            entity.Property(e => e.IdLocal).HasColumnName("id_local");
            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.Nome).HasMaxLength(100).HasColumnName("nome");
            entity.Property(e => e.Descricao).HasMaxLength(255).HasColumnName("descricao");
            entity.Property(e => e.Ativo).IsRequired().HasDefaultValueSql("'1'").HasColumnName("ativo");

            entity.HasOne(d => d.IdEmpresaNavigation).WithMany(p => p.LocaisArmazenamentos)
                .HasForeignKey(d => d.IdEmpresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("locais_armazenamento_ibfk_1");
        });

        modelBuilder.Entity<LotesResiduo>(entity =>
        {
            entity.HasKey(e => e.IdLote).HasName("PRIMARY");
            entity.ToTable("lotes_residuos");

            entity.HasIndex(e => e.IdResiduo, "fk_lotes_residuos_residuos1_idx");

            entity.Property(e => e.IdLote).HasColumnName("id_lote");
            entity.Property(e => e.IdResiduo).HasColumnName("id_residuo");
            entity.Property(e => e.QuantidadeInicial).HasPrecision(10, 2).HasColumnName("quantidade_inicial");
            entity.Property(e => e.DataGeracao).HasColumnName("data_geracao");
            entity.Property(e => e.StatusReaproveitamento).HasColumnType("enum('PENDENTE','ELEGIVEL','NAO_ELEGIVEL')").HasColumnName("status_reaproveitamento");

            entity.HasOne(d => d.IdResiduoNavigation).WithMany(p => p.LotesResiduos)
                .HasForeignKey(d => d.IdResiduo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_lotes_residuos_residuos1");
        });

        modelBuilder.Entity<Mensagen>(entity =>
        {
            entity.HasKey(e => e.IdMensagem).HasName("PRIMARY");
            entity.ToTable("mensagens");

            entity.HasIndex(e => e.IdNegociacao, "fk_mensagens_negociacoes1_idx");
            entity.HasIndex(e => e.IdUsuario, "fk_mensagens_usuarios1_idx");

            entity.Property(e => e.IdMensagem).HasColumnName("id_mensagem");
            entity.Property(e => e.IdNegociacao).HasColumnName("id_negociacao");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Mensagem).HasColumnType("text").HasColumnName("mensagem");
            entity.Property(e => e.DataEnvio).HasColumnType("datetime").HasColumnName("data_envio");

            entity.HasOne(d => d.IdNegociacaoNavigation).WithMany(p => p.Mensagens)
                .HasForeignKey(d => d.IdNegociacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mensagens_negociacoes1");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Mensagens)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mensagens_usuarios1");
        });

        modelBuilder.Entity<Negociaco>(entity =>
        {
            entity.HasKey(e => e.IdNegociacao).HasName("PRIMARY");
            entity.ToTable("negociacoes");

            entity.HasIndex(e => e.IdEmpresaSolicitante, "id_empresa_solicitante");
            entity.HasIndex(e => e.IdAnuncio, "negociacoes_ibfk_1");

            entity.Property(e => e.IdNegociacao).HasColumnName("id_negociacao");
            entity.Property(e => e.IdAnuncio).HasColumnName("id_anuncio");
            entity.Property(e => e.IdEmpresaSolicitante).HasColumnName("id_empresa_solicitante");
            entity.Property(e => e.QuantidadeSolicitada).HasPrecision(12, 3).HasColumnName("quantidade_solicitada");
            entity.Property(e => e.ValorNegociado).HasPrecision(10, 2).HasColumnName("valor_negociado");
            entity.Property(e => e.DataSolicitacao).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnType("datetime").HasColumnName("data_solicitacao");
            entity.Property(e => e.DataConclusao).HasColumnType("datetime").HasColumnName("data_conclusao");
            entity.Property(e => e.FormaPagamento).HasColumnType("enum('PIX','BOLETO','CRÉDITO','DÉBITO')").HasColumnName("forma_pagamento");
            entity.Property(e => e.Status).HasDefaultValueSql("'PENDENTE'").HasColumnType("enum('PENDENTE','ACEITA','RECUSADA','CONCLUIDA','CANCELADA')").HasColumnName("status");

            entity.HasOne(d => d.IdAnuncioNavigation).WithMany(p => p.Negociacos)
                .HasForeignKey(d => d.IdAnuncio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("negociacoes_ibfk_1");

            entity.HasOne(d => d.IdEmpresaSolicitanteNavigation).WithMany(p => p.Negociacos)
                .HasForeignKey(d => d.IdEmpresaSolicitante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("negociacoes_ibfk_2");
        });

        modelBuilder.Entity<Residuo>(entity =>
        {
            entity.HasKey(e => e.IdResiduo).HasName("PRIMARY");
            entity.ToTable("residuos");

            entity.HasIndex(e => e.IdLocalArmazenamento, "fk_residuos_locais_armazenamento1_idx");
            entity.HasIndex(e => e.IdUsuario, "fk_residuos_usuarios1_idx");

            entity.Property(e => e.IdResiduo).HasColumnName("id_residuo");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.IdLocalArmazenamento).HasColumnName("id_local_armazenamento");
            entity.Property(e => e.Nome).HasMaxLength(150).HasColumnName("nome");
            entity.Property(e => e.Descricao).HasMaxLength(255).HasColumnName("descricao");
            entity.Property(e => e.Classificacao).HasColumnType("enum('PERIGOSO','NAO_PERIGOSO','NAO_CLASSIFICADO')").HasColumnName("classificacao");
            entity.Property(e => e.UnidadeMedida).HasColumnType("enum('kg','t','L','m3','unidade')").HasColumnName("unidade_medida");
            entity.Property(e => e.DataCadastro).HasColumnType("datetime").HasColumnName("data_cadastro");
            entity.Property(e => e.Ativo).IsRequired().HasDefaultValueSql("'1'").HasColumnName("ativo");

            entity.HasOne(d => d.IdLocalArmazenamentoNavigation).WithMany(p => p.Residuos)
                .HasForeignKey(d => d.IdLocalArmazenamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_residuos_locais_armazenamento1");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Residuos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_residuos_usuarios1");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");
            entity.ToTable("usuarios");

            entity.HasIndex(e => e.Cpf, "cpf_UNIQUE").IsUnique();
            entity.HasIndex(e => e.Email, "email").IsUnique();
            entity.HasIndex(e => e.IdEmpresa, "id_empresa");

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.Nome).HasMaxLength(150).HasColumnName("nome");
            entity.Property(e => e.Cpf).HasMaxLength(11).IsFixedLength().HasColumnName("cpf");
            entity.Property(e => e.Email).HasMaxLength(150).HasColumnName("email");
            entity.Property(e => e.Senha).HasMaxLength(255).HasColumnName("senha");
            entity.Property(e => e.Telefone).HasMaxLength(20).HasColumnName("telefone");
            entity.Property(e => e.Cargo).HasColumnType("enum('ADMINISTRADOR','GESTOR','OPERADOR')").HasColumnName("cargo");
            entity.Property(e => e.DataCadastro).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnType("datetime").HasColumnName("data_cadastro");
            entity.Property(e => e.Ativo).IsRequired().HasDefaultValueSql("'1'").HasColumnName("ativo");

            entity.HasOne(d => d.IdEmpresaNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdEmpresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuarios_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
