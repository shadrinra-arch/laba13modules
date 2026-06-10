using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace laba9modules;

public partial class PhoneBookDbShadrin2307e1Context : DbContext
{
    public PhoneBookDbShadrin2307e1Context()
    {
    }

    public PhoneBookDbShadrin2307e1Context(DbContextOptions<PhoneBookDbShadrin2307e1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<ContactsLaba12> ContactsLaba12s { get; set; }

    public virtual DbSet<MeasurementsFull> MeasurementsFulls { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DBSRV\\ag2025;Initial Catalog=PhoneBookDB_Shadrin_2307e1;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ContactsLaba12>(entity =>
        {
            // Указываем составной ключ, если физического одиночного Id нет в таблице
            entity.HasKey(e => new { e.Name, e.Phone });

            entity.ToTable("ContactsLaba12");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });
    }

}