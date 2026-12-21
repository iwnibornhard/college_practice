using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BrokerageAccount> BrokerageAccounts { get; set; }

    public virtual DbSet<BrokerageAccountSecurity> BrokerageAccountSecurities { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Deal> Deals { get; set; }

    public virtual DbSet<Dividend> Dividends { get; set; }

    public virtual DbSet<EconomySector> EconomySectors { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Issuer> Issuers { get; set; }

    public virtual DbSet<IssuerEconomySector> IssuerEconomySectors { get; set; }

    public virtual DbSet<IssuerTest> IssuerTests { get; set; }

    public virtual DbSet<OrderTable> OrderTables { get; set; }

    public virtual DbSet<Quotation> Quotations { get; set; }

    public virtual DbSet<Security> Securities { get; set; }

    public virtual DbSet<TradingPlatform> TradingPlatforms { get; set; }

    public virtual DbSet<TradingPlatformSecurity> TradingPlatformSecurities { get; set; }

    public virtual DbSet<VwIssuerEconomySectorTy> VwIssuerEconomySectorTies { get; set; }

    public virtual DbSet<VwSecuritiesToAccount> VwSecuritiesToAccounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BrokerageAccount>(entity =>
        {
            entity.HasKey(e => e.IdbrokerageAccount);

            entity.ToTable("BrokerageAccount", tb =>
                {
                    tb.HasTrigger("TR_BrokerageAccount_Client_SyncStatus");
                    tb.HasTrigger("TR_BrokerageAccount_Client_Sync_Blocked");
                    tb.HasTrigger("TR_BrokerageAccount_IndividualClient");
                });

            entity.HasIndex(e => e.Idclient, "IX_BrokerageAccount_IDClient");

            entity.HasIndex(e => e.AccountNumber, "UQ__Brokerag__BE2ACD6F285B6A82").IsUnique();

            entity.Property(e => e.IdbrokerageAccount).HasColumnName("IDBrokerageAccount");
            entity.Property(e => e.AccountNumber).HasMaxLength(20);
            entity.Property(e => e.AccountType)
                .HasMaxLength(20)
                .HasDefaultValue("Обычный");
            entity.Property(e => e.Idclient).HasColumnName("IDClient");
            entity.Property(e => e.Idemployee).HasColumnName("IDEmployee");
            entity.Property(e => e.RegistrationDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ReservedSavings).HasColumnType("numeric(15, 2)");
            entity.Property(e => e.SavingsRub)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("SavingsRUB");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Активен");

            entity.HasOne(d => d.IdclientNavigation).WithMany(p => p.BrokerageAccounts)
                .HasForeignKey(d => d.Idclient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BrokerageAccount_Client");

            entity.HasOne(d => d.IdemployeeNavigation).WithMany(p => p.BrokerageAccounts)
                .HasForeignKey(d => d.Idemployee)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BrokerageAccount_Employee");
        });

        modelBuilder.Entity<BrokerageAccountSecurity>(entity =>
        {
            entity.HasKey(e => e.IdbrokerageAccountSecurities);

            entity.HasIndex(e => new { e.IdbrokerageAccount, e.Idsecurities }, "UQ_BrokerageAccountSecurities").IsUnique();

            entity.Property(e => e.IdbrokerageAccountSecurities).HasColumnName("IDBrokerageAccountSecurities");
            entity.Property(e => e.AvgPriceBought).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.IdbrokerageAccount).HasColumnName("IDBrokerageAccount");
            entity.Property(e => e.Idsecurities).HasColumnName("IDSecurities");
            entity.Property(e => e.LastChangeDateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdbrokerageAccountNavigation).WithMany(p => p.BrokerageAccountSecurities)
                .HasForeignKey(d => d.IdbrokerageAccount)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BrokerageAccountSecurities_BrokerageAccount");

            entity.HasOne(d => d.IdsecuritiesNavigation).WithMany(p => p.BrokerageAccountSecurities)
                .HasForeignKey(d => d.Idsecurities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BrokerageAccountSecurities_Securities");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Idclient);

            entity.ToTable("Client", tb =>
                {
                    tb.HasTrigger("TR_ClientIsDeleted");
                    tb.HasTrigger("TR_Client_BrokerageAccount_SyncStatus");
                    tb.HasTrigger("TR_Client_BrokerageAccount_Sync_Blocked");
                });

            entity.HasIndex(e => e.Phone, "UQ__Client__5C7E359E5C129EB5").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Client__A9D10534B16AC122").IsUnique();

            entity.Property(e => e.Idclient).HasColumnName("IDClient");
            entity.Property(e => e.ClientType).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.InvestorType).HasMaxLength(30);
            entity.Property(e => e.OrganizationName).HasMaxLength(50);
            entity.Property(e => e.Patronymic).HasMaxLength(30);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.RegistrationDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Неактивен");
            entity.Property(e => e.SurName).HasMaxLength(30);
        });

        modelBuilder.Entity<Deal>(entity =>
        {
            entity.HasKey(e => e.Iddeal);

            entity.ToTable("Deal", tb => tb.HasTrigger("TR_Deal_AmountValidation"));

            entity.Property(e => e.Iddeal).HasColumnName("IDDeal");
            entity.Property(e => e.ComplitionDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CostPerSecurity).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.Fees).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.Idorder).HasColumnName("IDOrder");

            entity.HasOne(d => d.IdorderNavigation).WithMany(p => p.Deals)
                .HasForeignKey(d => d.Idorder)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Deal_Order");
        });

        modelBuilder.Entity<Dividend>(entity =>
        {
            entity.HasKey(e => e.Iddividend);

            entity.ToTable("Dividend");

            entity.Property(e => e.Iddividend).HasColumnName("IDDividend");
            entity.Property(e => e.Idsecurities).HasColumnName("IDSecurities");
            entity.Property(e => e.PaycheckPerSecurity).HasColumnType("numeric(15, 4)");

            entity.HasOne(d => d.IdsecuritiesNavigation).WithMany(p => p.Dividends)
                .HasForeignKey(d => d.Idsecurities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Dividend_Securities");
        });

        modelBuilder.Entity<EconomySector>(entity =>
        {
            entity.HasKey(e => e.IdeconomySector);

            entity.ToTable("EconomySector");

            entity.HasIndex(e => e.Name, "UQ__EconomyS__737584F62D1D6424").IsUnique();

            entity.Property(e => e.IdeconomySector).HasColumnName("IDEconomySector");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Idemployee);

            entity.ToTable("Employee");

            entity.HasIndex(e => e.Phone, "UQ__Employee__5C7E359E0AA29C8B").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Employee__A9D105342E9A9270").IsUnique();

            entity.Property(e => e.Idemployee).HasColumnName("IDEmployee");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.EmployementDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.Patronymic).HasMaxLength(30);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.SurName).HasMaxLength(30);
        });

        modelBuilder.Entity<Issuer>(entity =>
        {
            entity.HasKey(e => e.Idissuer);

            entity.ToTable("Issuer");

            entity.HasIndex(e => e.Name, "UQ__Issuer__737584F6F109DC8B").IsUnique();

            entity.HasIndex(e => e.Ogrn, "UQ__Issuer__ADEA7DF8351534F1").IsUnique();

            entity.HasIndex(e => e.Inn, "UQ__Issuer__C490CCF581ED8AD5").IsUnique();

            entity.Property(e => e.Idissuer).HasColumnName("IDIssuer");
            entity.Property(e => e.Inn)
                .HasMaxLength(12)
                .HasColumnName("INN");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Ogrn)
                .HasMaxLength(15)
                .HasColumnName("OGRN");
            entity.Property(e => e.RegistrationDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<IssuerEconomySector>(entity =>
        {
            entity.HasKey(e => e.IdissuerEconomySector);

            entity.ToTable("IssuerEconomySector");

            entity.Property(e => e.IdissuerEconomySector).HasColumnName("IDIssuerEconomySector");
            entity.Property(e => e.IdeconomySector).HasColumnName("IDEconomySector");
            entity.Property(e => e.Idissuer).HasColumnName("IDIssuer");

            entity.HasOne(d => d.IdeconomySectorNavigation).WithMany(p => p.IssuerEconomySectors)
                .HasForeignKey(d => d.IdeconomySector)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IssuerEconomySector_EconomySector");

            entity.HasOne(d => d.IdissuerNavigation).WithMany(p => p.IssuerEconomySectors)
                .HasForeignKey(d => d.Idissuer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IssuerEconomySector_Issuer");
        });

        modelBuilder.Entity<IssuerTest>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("IssuerTest");

            entity.HasIndex(e => e.Idissuer, "IX_IssuerTest_IDIssuer");

            entity.Property(e => e.Idissuer)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDIssuer");
            entity.Property(e => e.Inn)
                .HasMaxLength(12)
                .HasColumnName("INN");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Ogrn)
                .HasMaxLength(15)
                .HasColumnName("OGRN");
        });

        modelBuilder.Entity<OrderTable>(entity =>
        {
            entity.HasKey(e => e.Idorder).HasName("PK_Order");

            entity.ToTable("OrderTable", tb =>
                {
                    tb.HasTrigger("TR_Order_Securities_Reservation");
                    tb.HasTrigger("TR_Order_Validation");
                });

            entity.Property(e => e.Idorder).HasColumnName("IDOrder");
            entity.Property(e => e.Cost).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.IdbrokerageAccount).HasColumnName("IDBrokerageAccount");
            entity.Property(e => e.IdtradingPlatformSecurities).HasColumnName("IDTradingPlatformSecurities");
            entity.Property(e => e.IssueDateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OperationType).HasMaxLength(10);
            entity.Property(e => e.OrderType).HasMaxLength(10);
            entity.Property(e => e.ReservedFunds).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.Status)
                .HasMaxLength(25)
                .HasDefaultValue("Активен");

            entity.HasOne(d => d.IdbrokerageAccountNavigation).WithMany(p => p.OrderTables)
                .HasForeignKey(d => d.IdbrokerageAccount)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_BrokerageAccount");

            entity.HasOne(d => d.IdtradingPlatformSecuritiesNavigation).WithMany(p => p.OrderTables)
                .HasForeignKey(d => d.IdtradingPlatformSecurities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Securities");
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.HasKey(e => e.Idquotation);

            entity.ToTable("Quotation");

            entity.HasIndex(e => new { e.IdtradingPlatformSecurities, e.TradingDate }, "UQ_Quotation_TradingDate").IsUnique();

            entity.Property(e => e.Idquotation).HasColumnName("IDQuotation");
            entity.Property(e => e.ClosingPrice).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.IdtradingPlatformSecurities).HasColumnName("IDTradingPlatformSecurities");
            entity.Property(e => e.MaxPrice).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.MinPrice).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.OpeningPrice).HasColumnType("numeric(15, 4)");
            entity.Property(e => e.TradingDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdtradingPlatformSecuritiesNavigation).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.IdtradingPlatformSecurities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quotation_TradingPlatformSecurities");
        });

        modelBuilder.Entity<Security>(entity =>
        {
            entity.HasKey(e => e.Idsecurities);

            entity.HasIndex(e => e.Isin, "UQ__Securiti__447D6FC5BCF1FAC7").IsUnique();

            entity.Property(e => e.Idsecurities).HasColumnName("IDSecurities");
            entity.Property(e => e.Idissuer).HasColumnName("IDIssuer");
            entity.Property(e => e.Isin)
                .HasMaxLength(12)
                .HasColumnName("ISIN");
            entity.Property(e => e.SecurityType).HasMaxLength(20);

            entity.HasOne(d => d.IdissuerNavigation).WithMany(p => p.Securities)
                .HasForeignKey(d => d.Idissuer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Securities_Issuer");
        });

        modelBuilder.Entity<TradingPlatform>(entity =>
        {
            entity.HasKey(e => e.IdtradingPlatform);

            entity.ToTable("TradingPlatform");

            entity.HasIndex(e => e.Name, "UQ__TradingP__737584F63643DB87").IsUnique();

            entity.Property(e => e.IdtradingPlatform).HasColumnName("IDTradingPlatform");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<TradingPlatformSecurity>(entity =>
        {
            entity.HasKey(e => e.IdtradingPlatformSecurities);

            entity.HasIndex(e => new { e.IdtradingPlatform, e.Idsecurities }, "UQ_TradingPlatformSecurities").IsUnique();

            entity.HasIndex(e => new { e.Ticker, e.IdtradingPlatform }, "UQ_TradingPlatformSecurities_Ticker").IsUnique();

            entity.Property(e => e.IdtradingPlatformSecurities).HasColumnName("IDTradingPlatformSecurities");
            entity.Property(e => e.Idsecurities).HasColumnName("IDSecurities");
            entity.Property(e => e.IdtradingPlatform).HasColumnName("IDTradingPlatform");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Торгуется");
            entity.Property(e => e.Ticker).HasMaxLength(12);

            entity.HasOne(d => d.IdsecuritiesNavigation).WithMany(p => p.TradingPlatformSecurities)
                .HasForeignKey(d => d.Idsecurities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TradingPlatformSecurities_Security");

            entity.HasOne(d => d.IdtradingPlatformNavigation).WithMany(p => p.TradingPlatformSecurities)
                .HasForeignKey(d => d.IdtradingPlatform)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TradingPlatformSecurities_TradingPlatform");
        });

        modelBuilder.Entity<VwIssuerEconomySectorTy>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_IssuerEconomySectorTies");

            entity.Property(e => e.IdСвязи).HasColumnName("ID Связи");
            entity.Property(e => e.СекторЭкономики)
                .HasMaxLength(100)
                .HasColumnName("Сектор экономики");
            entity.Property(e => e.Эмитент).HasMaxLength(150);
        });

        modelBuilder.Entity<VwSecuritiesToAccount>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_SecuritiesToAccount");

            entity.Property(e => e.Исин)
                .HasMaxLength(12)
                .HasColumnName("ИСИН");
            entity.Property(e => e.КоличествоНаСчету).HasColumnName("Количество на счету");
            entity.Property(e => e.НомерСчета)
                .HasMaxLength(20)
                .HasColumnName("Номер счета");
            entity.Property(e => e.ПодПродажу).HasColumnName("Под продажу");
            entity.Property(e => e.СредняяЦенаПокупки)
                .HasColumnType("numeric(15, 4)")
                .HasColumnName("Средняя цена покупки");
            entity.Property(e => e.Тикер).HasMaxLength(12);
            entity.Property(e => e.Тип).HasMaxLength(20);
            entity.Property(e => e.Эмитент).HasMaxLength(150);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
