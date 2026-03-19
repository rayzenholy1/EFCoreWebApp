using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using EFCoreWebApp.Data;

#nullable disable

namespace EFCoreWebApp.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("EFCoreWebApp.Models.Category", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");
            b.HasKey("Id");
            b.ToTable("Categories");
            b.HasData(
                new { Id = 1, Name = "Electronics" },
                new { Id = 2, Name = "Clothing" },
                new { Id = 3, Name = "Books" });
        });

        modelBuilder.Entity("EFCoreWebApp.Models.Product", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("CategoryId").HasColumnType("int");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Description").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<decimal>("Price").HasColumnType("decimal(18,2)");
            b.Property<int>("Stock").HasColumnType("int");
            b.Property<DateTime?>("UpdatedAt").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("CategoryId");
            b.ToTable("Products");
        });

        modelBuilder.Entity("EFCoreWebApp.Models.Product", b =>
        {
            b.HasOne("EFCoreWebApp.Models.Category", "Category")
                .WithMany("Products")
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            b.Navigation("Category");
        });

        modelBuilder.Entity("EFCoreWebApp.Models.Category", b =>
        {
            b.Navigation("Products");
        });
#pragma warning restore 612, 618
    }
}
