using DentalClinic.Data;
using DentalClinic.Models;  
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace DentalClinic.tests;
public abstract class DbTestBase : IDisposable
{
    private readonly SqliteConnection _connection;
    protected DbContextOptions<ClinicContext> Options { get; }

    protected DbTestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        Options = new DbContextOptionsBuilder<ClinicContext>()
            .UseSqlite(_connection)
            .Options;

        using var db = new ClinicContext(Options);
        db.Database.EnsureCreated();
    }

    protected ClinicContext NewContext() => new ClinicContext(Options);

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }
}

public class ClinicContextTests : DbTestBase
{


    [Fact]
    public void Patient_AddAndRetrieve()
    {
        using (var db = NewContext())
        {
            db.Patients.Add(new Patient
            {
                FullName = "Тестов Тест",
                Phone = "+7-999-000-00-00",
                BirthDate = new DateTime(1990, 1, 1)
            });
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var p = db.Patients.Single(x => x.FullName == "Тестов Тест");
            Assert.Equal("+7-999-000-00-00", p.Phone);
            Assert.Equal(new DateTime(1990, 1, 1), p.BirthDate);
        }
    }

    [Fact]
    public void Patient_Update_ChangesData()
    {
        int id;
        using (var db = NewContext())
        {
            var p = new Patient { FullName = "Старое Имя", Phone = "111" };
            db.Patients.Add(p);
            db.SaveChanges();
            id = p.Id;
        }

        using (var db = NewContext())
        {
            var p = db.Patients.Find(id)!;
            p.FullName = "Новое Имя";
            p.Phone = "222";
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var p = db.Patients.Find(id)!;
            Assert.Equal("Новое Имя", p.FullName);
            Assert.Equal("222", p.Phone);
        }
    }

    [Fact]
    public void Patient_Delete_Removes()
    {
        int id;
        using (var db = NewContext())
        {
            var p = new Patient { FullName = "Удаляемый" };
            db.Patients.Add(p);
            db.SaveChanges();
            id = p.Id;
        }

        using (var db = NewContext())
        {
            db.Patients.Remove(db.Patients.Find(id)!);
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            Assert.Null(db.Patients.Find(id));
        }
    }


    [Fact]
    public void Doctor_AddAndRetrieve()
    {
        using (var db = NewContext())
        {
            db.Doctors.Add(new Doctor
            {
                FullName = "Сидоров С.С.",
                Specialization = "Ортодонт"
            });
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var d = db.Doctors.Single();
            Assert.Equal("Ортодонт", d.Specialization);
        }
    }

    [Fact]
    public void Service_AddAndRetrieve()
    {
        using (var db = NewContext())
        {
            db.Services.Add(new Service { Name = "Чистка", Price = 1500.50m });
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var s = db.Services.Single();
            Assert.Equal("Чистка", s.Name);
            Assert.Equal(1500.50m, s.Price);
        }
    }


    [Fact]
    public void MedicalCard_LinkedToPatient()
    {
        using (var db = NewContext())
        {
            var p = new Patient { FullName = "Пациент" };
            db.Patients.Add(p);
            db.SaveChanges();

            db.MedicalCards.Add(new MedicalCard
            {
                PatientId = p.Id,
                Complaints = "Боль в зубе 36",
                ToothStatesJson = "{\"36\":\"Caries\"}"
            });
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var card = db.MedicalCards.Single();
            Assert.Equal("Боль в зубе 36", card.Complaints);
            Assert.Contains("Caries", card.ToothStatesJson);
        }
    }

    [Fact]
    public void MedicalCard_ToothStatesJson_RoundTrip()
    {
        var original = new Dictionary<int, string>
        {
            [11] = "Healthy",
            [16] = "Caries",
            [26] = "Treated",
            [36] = "Missing"
        };
        var json = System.Text.Json.JsonSerializer.Serialize(original);

        using (var db = NewContext())
        {
            var p = new Patient { FullName = "P" };
            db.Patients.Add(p);
            db.SaveChanges();
            db.MedicalCards.Add(new MedicalCard
            {
                PatientId = p.Id,
                ToothStatesJson = json
            });
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var saved = db.MedicalCards.Single().ToothStatesJson;
            var restored = System.Text.Json.JsonSerializer
                .Deserialize<Dictionary<int, string>>(saved)!;

            Assert.Equal(4, restored.Count);
            Assert.Equal("Caries", restored[16]);
            Assert.Equal("Missing", restored[36]);
        }
    }

    [Fact]
    public void Appointment_WithPatientAndDoctor()
    {
        using (var db = NewContext())
        {
            var p = new Patient { FullName = "Пациент" };
            var d = new Doctor { FullName = "Врач", Specialization = "Терапевт" };
            db.Patients.Add(p);
            db.Doctors.Add(d);
            db.SaveChanges();

            db.Appointments.Add(new Appointment
            {
                PatientId = p.Id,
                DoctorId = d.Id,
                DateTime = new DateTime(2025, 6, 1, 10, 0, 0),
                Status = "Запланирован"
            });
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var a = db.Appointments
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .Single();
            Assert.Equal("Пациент", a.Patient!.FullName);
            Assert.Equal("Врач", a.Doctor!.FullName);
            Assert.Equal("Запланирован", a.Status);
        }
    }

    [Fact]
    public void Schedule_LinkedToDoctor()
    {
        using (var db = NewContext())
        {
            var d = new Doctor { FullName = "Врач" };
            db.Doctors.Add(d);
            db.SaveChanges();

            db.Schedules.Add(new Schedule
            {
                DoctorId = d.Id,
                DayOfWeek = DayOfWeek.Monday,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(18, 0, 0)
            });
            db.SaveChanges();
        }

        using (var db = NewContext())
        {
            var s = db.Schedules.Include(x => x.Doctor).Single();
            Assert.Equal(DayOfWeek.Monday, s.DayOfWeek);
            Assert.Equal(new TimeSpan(9, 0, 0), s.StartTime);
            Assert.Equal(new TimeSpan(18, 0, 0), s.EndTime);
            Assert.Equal("Врач", s.Doctor!.FullName);
        }
    }
}