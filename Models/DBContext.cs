using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TDFurniture.Models;

public partial class DBContext : DbContext
{
    public DBContext()
    {
    }

    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<AccountCategory> AccountCategories { get; set; }

    public virtual DbSet<Article> Articles { get; set; }

    public virtual DbSet<ArticleCategory> ArticleCategories { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<ContactCategory> ContactCategories { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderDetail> OrderDetails { get; set; }

    public virtual DbSet<Picture> Pictures { get; set; }

    public virtual DbSet<PictureCategory> PictureCategories { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=TDFurniture;TrustServerCertificate=True;Persist Security Info=True;User ID=sa;Password=123456");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Username)
                .HasName("PK_ACCOUNT")
                .IsClustered(false);

            entity.ToTable("Account");

            entity.Property(e => e.Username).HasMaxLength(50);
            entity.Property(e => e.AccountCategoryId)
                .HasMaxLength(50)
                .HasColumnName("AccountCategoryID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Mobi).HasMaxLength(20);
            entity.Property(e => e.Password).HasMaxLength(150);
            entity.Property(e => e.Thumb).HasMaxLength(255);

            entity.HasOne(d => d.AccountCategory).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.AccountCategoryId)
                .HasConstraintName("FK_ACCOUNT_ACCOUNTTY_ACCOUNTT");
        });

        modelBuilder.Entity<AccountCategory>(entity =>
        {
            entity.HasKey(e => e.AccountCategoryId)
                .HasName("PK_ACCOUNTTYPE")
                .IsClustered(false);

            entity.ToTable("AccountCategory");

            entity.Property(e => e.AccountCategoryId)
                .HasMaxLength(50)
                .HasColumnName("AccountCategoryID");
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.ArticleId)
                .HasName("PK_ARTICLE")
                .IsClustered(false);

            entity.ToTable("Article");

            entity.Property(e => e.ArticleId).HasColumnName("ArticleID");
            entity.Property(e => e.ArticleCategoryId).HasColumnName("ArticleCategoryID");
            entity.Property(e => e.AttachmentFile).HasMaxLength(4000);
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.Content).HasColumnType("ntext");
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.ImageList).HasMaxLength(4000);
            entity.Property(e => e.Label).HasMaxLength(255);
            entity.Property(e => e.LinkTitle).HasMaxLength(255);
            entity.Property(e => e.LinkUrl).HasMaxLength(255);
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.ArticleCategory).WithMany(p => p.Articles)
                .HasForeignKey(d => d.ArticleCategoryId)
                .HasConstraintName("FK_ARTICLE_ARTICLECA_ARTICLEC");

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.Articles)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_ARTICLE_ACCOUNT_A_ACCOUNT");
        });

        modelBuilder.Entity<ArticleCategory>(entity =>
        {
            entity.HasKey(e => e.ArticleCategoryId)
                .HasName("PK_ARTICLECATEGORY")
                .IsClustered(false);

            entity.ToTable("ArticleCategory");

            entity.Property(e => e.ArticleCategoryId).HasColumnName("ArticleCategoryID");
            entity.Property(e => e.ArticleMainCategoryId).HasColumnName("ArticleMainCategoryID");
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.Label).HasMaxLength(50);
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.ArticleMainCategory).WithMany(p => p.InverseArticleMainCategory)
                .HasForeignKey(d => d.ArticleMainCategoryId)
                .HasConstraintName("FK_ARTICLEC_ARTICLEMA_ARTICLEM");

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.ArticleCategories)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_ARTICLEC_ACCOUNT_A_ACCOUNT");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Client");

            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Thumb).HasMaxLength(255);
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.ToTable("Contact");

            entity.Property(e => e.ContactId).HasColumnName("ContactID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.ApproveBy).HasMaxLength(50);
            entity.Property(e => e.AttachmentFile).HasMaxLength(4000);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.ContactCategoryId).HasColumnName("ContactCategoryID");
            entity.Property(e => e.Content).HasColumnType("ntext");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Mobi).HasMaxLength(20);

            entity.HasOne(d => d.ApproveByNavigation).WithMany(p => p.Contacts)
                .HasForeignKey(d => d.ApproveBy)
                .HasConstraintName("FK_Contact_Account");

            entity.HasOne(d => d.ContactCategory).WithMany(p => p.Contacts)
                .HasForeignKey(d => d.ContactCategoryId)
                .HasConstraintName("FK_Contact_ContactCategory");
        });

        modelBuilder.Entity<ContactCategory>(entity =>
        {
            entity.ToTable("ContactCategory");

            entity.Property(e => e.ContactCategoryId).HasColumnName("ContactCategoryID");
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.ContactCategories)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_ContactCategory_Account");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.CancelTime).HasColumnType("datetime");
            entity.Property(e => e.ChargeTime).HasColumnType("datetime");
            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.ConfirmTime).HasColumnType("datetime");
            entity.Property(e => e.DeliverTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(20);
            entity.Property(e => e.OrderTime).HasColumnType("datetime");

            entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK_Order_Client");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.ProductId, e.ProductSize });

            entity.ToTable("OrderDetail");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderDetail_Order");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderDetail_Product");
        });

        modelBuilder.Entity<Picture>(entity =>
        {
            entity.HasKey(e => e.PictureId).IsClustered(false);

            entity.ToTable("Picture");

            entity.Property(e => e.PictureId).HasColumnName("PictureID");
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.ImageList).HasMaxLength(4000);
            entity.Property(e => e.Label).HasMaxLength(50);
            entity.Property(e => e.LinkTitle).HasMaxLength(255);
            entity.Property(e => e.LinkUrl).HasMaxLength(255);
            entity.Property(e => e.PictureCategoryId).HasColumnName("PictureCategoryID");
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.Pictures)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_Picture_ACCOUNT_A_ACCOUNT");

            entity.HasOne(d => d.PictureCategory).WithMany(p => p.Pictures)
                .HasForeignKey(d => d.PictureCategoryId)
                .HasConstraintName("FK_Picture_PictureCA_PictureC");
        });

        modelBuilder.Entity<PictureCategory>(entity =>
        {
            entity.HasKey(e => e.PictureCategoryId)
                .HasName("PK_PictureCATEGORY")
                .IsClustered(false);

            entity.ToTable("PictureCategory");

            entity.Property(e => e.PictureCategoryId).HasColumnName("PictureCategoryID");
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.Label).HasMaxLength(50);
            entity.Property(e => e.PictureMainCategoryId).HasColumnName("PictureMainCategoryID");
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.PictureCategories)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_PictureC_ACCOUNT_A_ACCOUNT");

            entity.HasOne(d => d.PictureMainCategory).WithMany(p => p.InversePictureMainCategory)
                .HasForeignKey(d => d.PictureMainCategoryId)
                .HasConstraintName("FK_PictureC_PictureMA_PictureM");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");

            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.Accessories).HasMaxLength(4000);
            entity.Property(e => e.AttachmentFile).HasMaxLength(4000);
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.Content).HasColumnType("ntext");
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.ImageList).HasMaxLength(4000);
            entity.Property(e => e.Label).HasMaxLength(255);
            entity.Property(e => e.ProductCategoryId).HasColumnName("ProductCategoryID");
            entity.Property(e => e.Promotions).HasMaxLength(4000);
            entity.Property(e => e.Specifications).HasColumnType("ntext");
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.WarrantyPolicy).HasMaxLength(4000);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_Product_Account");

            entity.HasOne(d => d.ProductCategory).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductCategoryId)
                .HasConstraintName("FK_Product_ProductCategory");
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => e.ProductCategoryId)
                .HasName("PK_ProductCATEGORY")
                .IsClustered(false);

            entity.ToTable("ProductCategory");

            entity.Property(e => e.ProductCategoryId).HasColumnName("ProductCategoryID");
            entity.Property(e => e.Avatar).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.Label).HasMaxLength(255);
            entity.Property(e => e.ProductMainCategoryId).HasColumnName("ProductMainCategoryID");
            entity.Property(e => e.Thumb).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.ProductCategories)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_ProductC_ACCOUNT_A_ACCOUNT");

            entity.HasOne(d => d.ProductMainCategory).WithMany(p => p.InverseProductMainCategory)
                .HasForeignKey(d => d.ProductMainCategoryId)
                .HasConstraintName("FK_ProductC_ProductMA_ProductM");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
