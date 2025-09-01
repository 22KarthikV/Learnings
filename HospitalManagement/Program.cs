using System;
using System.Collections.Generic;
using System.Linq;

public enum Gender { Male, Female, Other }
public enum WardType { GeneralUnit, IntensiveCareUnit, PediatricUnit, SurgicalUnit }

public class Person
{
    public string Name { get; set; }
    public string Title { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string ResidentialAddress { get; set; }
    public Gender Gender { get; set; }
    public string Phone { get; set; }
}

public class Patient : Person
{
    public DateTime AdmittedDate { get; set; }
    public List<string> Allergies { get; set; }
    public string PatientName { get; set; }
    public int Age { get; set; }
}

public abstract class Employee : Person
{
    public DateTime DateOfJoin { get; set; }
    public string Education { get; set; }
}

public class Doctor : Employee
{
    public string Speciality { get; set; }
}

public class ConsultantDoctor : Doctor { }

public class InternalDoctor : Doctor { }

public class Receptionist : Employee { }

public class Nurse : Employee { }

public class Ward
{
    public string WardName { get; set; }
    public WardType WardType { get; set; }
    public double BasicCost { get; set; }
    public List<Patient> Patients { get; set; } = new List<Patient>();

    public double GetWardCost()
    {
        return WardCostCalculator.FindWardCost(BasicCost, WardType);
    }
}

public static class WardCostCalculator
{
    public static double FindWardCost(double basicCost, WardType wardType)
    {
        double percentage;
        switch (wardType)
        {
            case WardType.GeneralUnit:
                percentage = 0.10;
                break;
            case WardType.IntensiveCareUnit:
                percentage = 0.20;
                break;
            case WardType.PediatricUnit:
                percentage = 0.25;
                break;
            case WardType.SurgicalUnit:
                percentage = 0.40;
                break;
            default:
                throw new ArgumentException("Invalid ward type");
        }
        return basicCost * (1 + percentage);
    }
}

public class Hospital
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public List<Ward> Wards { get; set; } = new List<Ward>();
    public List<Employee> Employees { get; set; } = new List<Employee>();

    public void AddWard(Ward ward)
    {
        Wards.Add(ward);
    }

    public void AddEmployee(Employee employee)
    {
        Employees.Add(employee);
    }

    public void AdmitPatient(Patient patient, Ward ward)
    {
        ward.Patients.Add(patient);
    }

    public int GetTotalPatients()
    {
        int total = 0;
        foreach (Ward ward in Wards)
        {
            total += ward.Patients.Count;
        }
        return total;
    }

    public int GetTotalPatientsByWard(Ward ward)
    {
        return ward.Patients.Count;
    }

    public int GetTotalDoctors()
    {
        int count = 0;
        foreach (Employee employee in Employees)
        {
            if (employee is Doctor)
            {
                count++;
            }
        }
        return count;
    }

    public Doctor[] GetDoctorsBySpecialization(string specialization)
    {
        List<Doctor> doctors = new List<Doctor>();
        foreach (Employee employee in Employees)
        {
            if (employee is Doctor doctor && doctor.Speciality == specialization)
            {
                doctors.Add(doctor);
            }
        }
        return doctors.ToArray();
    }

    public int GetTotalConsultants()
    {
        int count = 0;
        foreach (Employee employee in Employees)
        {
            if (employee is ConsultantDoctor)
            {
                count++;
            }
        }
        return count;
    }

    public double GetWardCostByType(WardType type)
    {
        foreach (Ward ward in Wards)
        {
            if (ward.WardType == type)
            {
                return ward.GetWardCost();
            }
        }
        return 0;
    }


}
//class Program
//{
//    static void Main(string[] args)
//    {
//        // Create a hospital
//        Hospital hospital = new Hospital
//        {
//            Name = "City General Hospital",
//            Phone = "123-456-7890",
//            Address = "123 Main St, City, State 12345"
//        };

//        // Create wards
//        Ward generalWard = new Ward 
//        { 
//            WardName = "General Ward", 
//            WardType = WardType.GeneralUnit, 
//            BasicCost = 1000 
//        };
//        Ward icuWard = new Ward 
//        { 
//            WardName = "ICU", 
//            WardType = WardType.IntensiveCareUnit, 
//            BasicCost = 2000 
//        };
//        Ward pediatricWard = new Ward 
//        {
//            WardName = "Pediatric Ward", 
//            WardType = WardType.PediatricUnit, 
//            BasicCost = 1500 
//        };

//        // Add wards to hospital
//        hospital.AddWard(generalWard);
//        hospital.AddWard(icuWard);
//        hospital.AddWard(pediatricWard);

//        // Create employees
//        Doctor drSmith = new Doctor 
//        { 
//            Name = "Dr. Smith", 
//            Speciality = "Cardiology", 
//            DateOfJoin = DateTime.Now.AddYears(-5) 
//        };
//        Doctor drJones = new ConsultantDoctor 
//        { 
//             Name = "Dr. Jones", 
//            Speciality = "Pediatrics", 
//            DateOfJoin = DateTime.Now.AddYears(-10) 
//        };

//        Nurse nurseJohnson = new Nurse 
//        { 
//            Name = "Nurse Johnson", 
//            DateOfJoin = DateTime.Now.AddYears(-3) 
//        };

//        // Add employees to hospital
//        hospital.AddEmployee(drSmith);
//        hospital.AddEmployee(drJones);
//        hospital.AddEmployee(nurseJohnson);

//        // Create and admit patients
//        Patient patient1 = new Patient { Name = "John Doe", Age = 45, AdmittedDate = DateTime.Now.AddDays(-3) };
//        Patient patient2 = new Patient { Name = "Jane Smith", Age = 30, AdmittedDate = DateTime.Now.AddDays(-1) };
//        Patient patient3 = new Patient { Name = "Tommy Brown", Age = 10, AdmittedDate = DateTime.Now.AddDays(-2) };

//        hospital.AdmitPatient(patient1, generalWard);
//        hospital.AdmitPatient(patient2, icuWard);
//        hospital.AdmitPatient(patient3, pediatricWard);

//        // Demonstrate hospital operations
//        Console.WriteLine($"Total patients: {hospital.GetTotalPatients()}");
//        Console.WriteLine($"Patients in General Ward: {hospital.GetTotalPatientsByWard(generalWard)}");
//        Console.WriteLine($"Total doctors: {hospital.GetTotalDoctors()}");
//        Console.WriteLine($"Total consultants: {hospital.GetTotalConsultants()}");

//        Doctor[] cardiologists = hospital.GetDoctorsBySpecialization("Cardiology");
//        Console.WriteLine($"Cardiologists: {cardiologists.Length}");

//        Console.WriteLine($"ICU Ward cost: ${hospital.GetWardCostByType(WardType.IntensiveCareUnit):F2}");
//    }
//}

class Program
{
    static void Main(string[] args)
    {
        // Create a hospital
        Hospital hospital = new Hospital
        {
            Name = "City General Hospital",
            Phone = "123-456-7890",
            Address = "123 Main St, City, State 12345"
        };

        // Create wards
        Ward generalWard = new Ward { WardName = "General Ward", WardType = WardType.GeneralUnit, BasicCost = 1000 };
        Ward icuWard = new Ward { WardName = "ICU", WardType = WardType.IntensiveCareUnit, BasicCost = 2000 };
        Ward pediatricWard = new Ward { WardName = "Pediatric Ward", WardType = WardType.PediatricUnit, BasicCost = 1500 };
        Ward surgicalWard = new Ward { WardName = "Surgical Ward", WardType = WardType.SurgicalUnit, BasicCost = 2500 };

        // Add wards to hospital
        hospital.AddWard(generalWard);
        hospital.AddWard(icuWard);
        hospital.AddWard(pediatricWard);
        hospital.AddWard(surgicalWard);

        // Create employees
        Doctor drSmith = new Doctor
        {
            Name = "Dr. Smith",
            Title = "Cardiologist",
            DateOfBirth = new DateTime(1980, 5, 15),
            ResidentialAddress = "456 Oak St, City, State 12345",
            Gender = Gender.Male,
            Phone = "111-222-3333",
            DateOfJoin = DateTime.Now.AddYears(-5),
            Education = "MD, Cardiology",
            Speciality = "Cardiology"
        };

        ConsultantDoctor drJones = new ConsultantDoctor
        {
            Name = "Dr. Jones",
            Title = "Senior Pediatrician",
            DateOfBirth = new DateTime(1975, 8, 20),
            ResidentialAddress = "789 Elm St, City, State 12345",
            Gender = Gender.Female,
            Phone = "444-555-6666",
            DateOfJoin = DateTime.Now.AddYears(-10),
            Education = "MD, PhD, Pediatrics",
            Speciality = "Pediatrics"
        };

        InternalDoctor drBrown = new InternalDoctor
        {
            Name = "Dr. Brown",
            Title = "Internal Medicine Specialist",
            DateOfBirth = new DateTime(1985, 3, 10),
            ResidentialAddress = "101 Pine St, City, State 12345",
            Gender = Gender.Male,
            Phone = "777-888-9999",
            DateOfJoin = DateTime.Now.AddYears(-3),
            Education = "MD, Internal Medicine",
            Speciality = "Internal Medicine"
        };

        Nurse nurseJohnson = new Nurse
        {
            Name = "Nurse Johnson",
            Title = "Head Nurse",
            DateOfBirth = new DateTime(1990, 11, 30),
            ResidentialAddress = "202 Maple St, City, State 12345",
            Gender = Gender.Female,
            Phone = "000-111-2222",
            DateOfJoin = DateTime.Now.AddYears(-3),
            Education = "BSN, Nursing"
        };

        Receptionist mrsDavis = new Receptionist
        {
            Name = "Mrs. Davis",
            Title = "Front Desk Receptionist",
            DateOfBirth = new DateTime(1988, 7, 25),
            ResidentialAddress = "303 Birch St, City, State 12345",
            Gender = Gender.Female,
            Phone = "333-444-5555",
            DateOfJoin = DateTime.Now.AddYears(-2),
            Education = "BA, Hospital Administration"
        };

        // Add employees to hospital
        hospital.AddEmployee(drSmith);
        hospital.AddEmployee(drJones);
        hospital.AddEmployee(drBrown);
        hospital.AddEmployee(nurseJohnson);
        hospital.AddEmployee(mrsDavis);

        // Create and admit patients
        Patient patient1 = new Patient
        {
            Name = "John Doe",
            Age = 45,
            AdmittedDate = DateTime.Now.AddDays(-3),
            PatientName = "John Doe",
            Allergies = new List<string> { "Penicillin" },
            DateOfBirth = new DateTime(1978, 4, 12),
            ResidentialAddress = "505 Cedar St, City, State 12345",
            Gender = Gender.Male,
            Phone = "666-777-8888"
        };

        Patient patient2 = new Patient
        {
            Name = "Jane Smith",
            Age = 30,
            AdmittedDate = DateTime.Now.AddDays(-1),
            PatientName = "Jane Smith",
            Allergies = new List<string> { "Latex" },
            DateOfBirth = new DateTime(1993, 9, 18),
            ResidentialAddress = "606 Walnut St, City, State 12345",
            Gender = Gender.Female,
            Phone = "999-000-1111"
        };

        Patient patient3 = new Patient
        {
            Name = "Tommy Brown",
            Age = 10,
            AdmittedDate = DateTime.Now.AddDays(-2),
            PatientName = "Tommy Brown",
            Allergies = new List<string> { "Peanuts" },
            DateOfBirth = new DateTime(2013, 2, 28),
            ResidentialAddress = "707 Ash St, City, State 12345",
            Gender = Gender.Male,
            Phone = "222-333-4444"
        };

        hospital.AdmitPatient(patient1, generalWard);
        hospital.AdmitPatient(patient2, icuWard);
        hospital.AdmitPatient(patient3, pediatricWard);

        // Demonstrate hospital operations
        Console.WriteLine($"Hospital Name: {hospital.Name}");
        Console.WriteLine($"Total patients: {hospital.GetTotalPatients()}");
        Console.WriteLine($"Patients in General Ward: {hospital.GetTotalPatientsByWard(generalWard)}");
        Console.WriteLine($"Patients in ICU: {hospital.GetTotalPatientsByWard(icuWard)}");
        Console.WriteLine($"Patients in Pediatric Ward: {hospital.GetTotalPatientsByWard(pediatricWard)}");
        Console.WriteLine($"Total doctors: {hospital.GetTotalDoctors()}");
        Console.WriteLine($"Total consultants: {hospital.GetTotalConsultants()}");

        Doctor[] cardiologists = hospital.GetDoctorsBySpecialization("Cardiology");
        Console.WriteLine($"Cardiologists: {cardiologists.Length}");

        Doctor[] pediatricians = hospital.GetDoctorsBySpecialization("Pediatrics");
        Console.WriteLine($"Pediatricians: {pediatricians.Length}");

        Console.WriteLine($"General Ward cost: {hospital.GetWardCostByType(WardType.GeneralUnit):F2}");
        Console.WriteLine($"ICU Ward cost: {hospital.GetWardCostByType(WardType.IntensiveCareUnit):F2}");
        Console.WriteLine($"Pediatric Ward cost: {hospital.GetWardCostByType(WardType.PediatricUnit):F2}");
        Console.WriteLine($"Surgical Ward cost: {hospital.GetWardCostByType(WardType.SurgicalUnit):F2}");
    }
}






