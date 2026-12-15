using System;
using Microsoft.EntityFrameworkCore;

namespace RemontBackground.Data;

public class AppDataContext :DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options) {}

    // public DbSet<> zaglush {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // modelBuilder.Entity<Category>().ToTable("category");
        // modelBuilder.Entity<SecondCategory>().ToTable("second_category");
        // modelBuilder.Entity<Comment>().ToTable("comment");
        // modelBuilder.Entity<AttributeProduct>().ToTable("attribute");
        // modelBuilder.Entity<AttributesProduct>().ToTable("attributes_product").HasKey(ap => new {ap.IdProduct, ap.IdAttribute});
        // modelBuilder.Entity<Datalogs>().ToTable("datalogs");
        // modelBuilder.Entity<District>().ToTable("district");
        // modelBuilder.Entity<Town>().ToTable("town");
        // modelBuilder.Entity<Street>().ToTable("street");
        // modelBuilder.Entity<Product>().ToTable("product");
        // modelBuilder.Entity<ProductImage>().ToTable("image");
        // modelBuilder.Entity<Option>().ToTable("option");
        // modelBuilder.Entity<UsersOptions>().ToTable("users_options").HasKey(ap => new {ap.IdOption, ap.IdUser});
        // modelBuilder.Entity<User>().ToTable("users");
        // modelBuilder.Entity<Order>().ToTable("orders");
        // modelBuilder.Entity<CommentsAboutProduct>().ToTable("comment_product").HasKey(ap => new {ap.IdComment, ap.IdProduct, ap.IdUser});
        // modelBuilder.Entity<ProductInCart>().ToTable("product_in_cart").HasKey(ap => new {ap.IdOrder, ap.IdProduct, ap.IdUser});
        // modelBuilder.Entity<CardsUser>().ToTable("cards_user");

        // modelBuilder.HasPostgresEnum<CommentStatusEnum>("comment_status");
        // modelBuilder.HasPostgresEnum<CommentTypeEnum>("comment_type");
        // modelBuilder.HasPostgresEnum<NunitEnum>("nunit");
        // modelBuilder.HasPostgresEnum<PaymentSystemEnum>("payment_status");
        // modelBuilder.HasPostgresEnum<CardTypeEnum>("card_type");
        // modelBuilder.HasPostgresEnum<CardStatusEnum>("card_status");

        // modelBuilder.HasPostgresEnum<AccountStatusEnum>("account_status");
        // modelBuilder.HasPostgresEnum<OrderStatusEnum>("order_status");
        // modelBuilder.HasPostgresEnum<TypeDeliveryEnum>("type_delivery");
        // modelBuilder.HasPostgresEnum<TypePaymentEnum>("type_payment");
        // modelBuilder.HasPostgresEnum<RoleEnum>("role");
    } 
}
