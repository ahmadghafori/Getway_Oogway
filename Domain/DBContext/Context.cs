using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Domain.DBContext;

public partial class Context : DbContext
{
    public Context() {}

    public Context(DbContextOptions<Context> options): base(options) {}

    public virtual DbSet<Microservice> Microservices { get; set; }

    public virtual DbSet<MicroserviceProject> MicroserviceProjects { get; set; }

    public virtual DbSet<MicroserviceServer> MicroserviceServers { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Server> Servers { get; set; }

    public virtual DbSet<ServiceLog> ServiceLogs { get; set; }

    public virtual DbSet<Usermanager> Usermanagers { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string con = string.Format("Server={0};Database={1};User Id={2};Password={3};TrustServerCertificate=True;MultipleActiveResultSets=True",
            DatabaseDomain.Server, DatabaseDomain.DatabaseName, DatabaseDomain.UserID, DatabaseDomain.Password);

        optionsBuilder.UseSqlServer(con);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Microservice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tenant");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DestinationPath).HasMaxLength(100);
            entity.Property(e => e.Guid).HasDefaultValueSql("(newsequentialid())", "DF_Microservices_Guid");
            entity.Property(e => e.Ishttp)
                .HasDefaultValue(true, "DF_Microservices_ISHttp")
                .HasColumnName("ISHttp");
            entity.Property(e => e.Ishttps).HasColumnName("ISHttps");
            entity.Property(e => e.LoadBalancingPolicy).HasDefaultValue(3, "DF_Microservices_LoadBalancingPolicy");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<MicroserviceProject>(entity =>
        {
            entity.ToTable("MicroserviceProject");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdMicroservices).HasColumnName("ID_Microservices");
            entity.Property(e => e.IdProject).HasColumnName("ID_Project");

            entity.HasOne(d => d.IdMicroservicesNavigation).WithMany(p => p.MicroserviceProjects)
                .HasForeignKey(d => d.IdMicroservices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MicroserviceProject_Microservices");

            entity.HasOne(d => d.IdProjectNavigation).WithMany(p => p.MicroserviceProjects)
                .HasForeignKey(d => d.IdProject)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MicroserviceProject_Project");
        });

        modelBuilder.Entity<MicroserviceServer>(entity =>
        {
            entity.ToTable("MicroserviceServer");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdMicroservices).HasColumnName("ID_Microservices");
            entity.Property(e => e.IdServer).HasColumnName("ID_Server");

            entity.HasOne(d => d.IdMicroservicesNavigation).WithMany(p => p.MicroserviceServers)
                .HasForeignKey(d => d.IdMicroservices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MicroserviceServer_Microservices");

            entity.HasOne(d => d.IdServerNavigation).WithMany(p => p.MicroserviceServers)
                .HasForeignKey(d => d.IdServer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MicroserviceServer_Server");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Realm");

            entity.ToTable("Project");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Guid).HasDefaultValueSql("(newsequentialid())", "DF_Realm_Guid");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Server>(entity =>
        {
            entity.ToTable("Server");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Guid).HasDefaultValueSql("(newsequentialid())", "DF_Server_Guid");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<ServiceLog>(entity =>
        {
            entity.ToTable("ServiceLog");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Fingerprint).HasMaxLength(200);
            entity.Property(e => e.RealmId).HasColumnName("RealmID");
            entity.Property(e => e.Realmname).HasMaxLength(200);
            entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            entity.Property(e => e.Servicename).HasMaxLength(200);
            entity.Property(e => e.StatusCode).HasMaxLength(50);
            entity.Property(e => e.TenantId).HasColumnName("TenantID");
            entity.Property(e => e.Tenantname).HasMaxLength(200);
            entity.Property(e => e.Token).HasMaxLength(200);
            entity.Property(e => e.Url).HasMaxLength(200);
        });

        modelBuilder.Entity<Usermanager>(entity =>
        {
            entity.ToTable("Usermanager");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
