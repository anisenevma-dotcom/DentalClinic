using DentalClinic.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DentalClinic.Data;

public class ClinicContext : DbContext
{
    private readonly string? _connectionString;
    private readonly bool _useExternalOptions;

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<MedicalCard> MedicalCards => Set<MedicalCard>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Schedule> Schedules => Set<Schedule>();

    /// <summary>Конструктор по умолчанию — файл clinic.db в рабочем каталоге.</summary>
    public ClinicContext() : this("Data Source=clinic.db") { }

    /// <summary>Конструктор со строкой подключения.</summary>
    public ClinicContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>Конструктор для тестов — готовые DbContextOptions (in-memory SQLite).</summary>
    public ClinicContext(DbContextOptions<ClinicContext> options) : base(options)
    {
        _useExternalOptions = true;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!_useExternalOptions)
            optionsBuilder.UseSqlite(_connectionString!);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<MedicalCard>()
          .HasOne(m => m.Patient)
          .WithMany()
          .HasForeignKey(m => m.PatientId);
    }
}

public static class DbSeeder
{
    public static void Seed()
    {
        using var db = new ClinicContext();
        db.Database.EnsureCreated();
        if (db.Doctors.Any()) return;

        var d1 = new Doctor { FullName = "Иванов И.И.", Specialization = "Терапевт" };
        var d2 = new Doctor { FullName = "Петрова А.С.", Specialization = "Хирург" };
        db.Doctors.AddRange(d1, d2);

        db.Services.AddRange(
            new Service { Name = "Осмотр", Price = 500 },
            new Service { Name = "Лечение кариеса", Price = 3000 },
            new Service { Name = "Удаление зуба", Price = 2500 },
            new Service { Name = "Проф. чистка", Price = 4000 },
            new Service { Name = "Пломба", Price = 1800 }
        );

        db.Patients.AddRange(
            new Patient
            {
                FullName = "Сидоров П.П.",
                Phone = "+7-900-123-45-67",
                BirthDate = new DateTime(1985, 5, 10)
            },
            new Patient
            {
                FullName = "Кузнецова М.В.",
                Phone = "+7-900-765-43-21",
                BirthDate = new DateTime(1992, 11, 2)
            }
        );

        for (int i = 1; i <= 5; i++)
            db.Schedules.Add(new Schedule
            {
                Doctor = d1,
                DayOfWeek = (DayOfWeek)i,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(18, 0, 0)
            });

        db.SaveChanges();
    }
}