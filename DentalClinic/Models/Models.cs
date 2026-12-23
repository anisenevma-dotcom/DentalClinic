using System;
using System.Collections.Generic;
using System.Text;

namespace DentalClinic.Models;

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime BirthDate { get; set; } = DateTime.Today;
}

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialization { get; set; } = "";
}

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}

public class MedicalCard
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public string Complaints { get; set; } = "";
    public string ToothStatesJson { get; set; } = "{}";
}

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public DateTime DateTime { get; set; }
    public string Status { get; set; } = "Запланирован";
}

public class Schedule
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
