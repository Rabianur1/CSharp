using System;
using System.Collections.Generic;

namespace PersonnelManagementSystem
{
    enum Department{ HR, IT, Finance, Marketing }  //Departmanları temsil eden enum

//Tüm çalışan tipleri için ortak temel soyut sınıf
    abstract class Employee
    {
        private string _name=string.Empty;
        private int _age;
        private Department _department;

        public Employee(string name, int age, Department department)
        {
            Name = name;           
            Age = age;             
            Department = department;
        }

//Name property- boş isim kontrolünü yapar
        public string Name
        {
            get { return _name; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("İsim boş olamaz!");
                }
                _name = value;
            }
        }

//Age property- Age 18'den küçük olamaz şartı
        public int Age
        {
            get { return _age; }
            set
            {
                if(value < 18)
                {
                    throw new ArgumentException("Yaş 18'den küçük olamaz!");
                }
                _age = value;
            }
        }

//Department property
        public Department Department
        {
            get { return _department; }
            set { _department = value; }
        }

//Çalışanın yapacağı iş için soyut metot- türeyen sınıflar implement edilir.
        public abstract void Work();
//Çalışan bilgilerini görüntüleme metodu- gerektiğinde override edilebilir.
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"İsim: {Name}, Yaş: {Age}, Departman: {Department}");
        }
    }

//Rapor hazırlayabilen çalışanlar için arayüz
    interface IReportable
    {
        void GenerateReport();
    }

//Eğitime katılabilen çalışanlar için arayüz
    interface ITrainable
    {
        void AttendTraining();
    }

    class Developer : Employee, IReportable
    {
        public Developer(string name, int age, Department department) : base(name, age, department) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Developer) kod yazıyor ve teknik sorunları çözüyor.");
        }

        public void GenerateReport()
        {
            Console.WriteLine($"{Name} (Developer) teknik rapor hazırlıyor.");
        }
    }

    class Manager : Employee, IReportable, ITrainable
    {
        public Manager(string name, int age, Department department) : base(name, age, department) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Manager) ekip yönetimi ve toplantılar üzerinde çalışıyor.");
        }

        public void GenerateReport()
        {
            Console.WriteLine($"{Name} (Manager) yönetim raporu hazırlıyor.");
        }

        public void AttendTraining()
        {
            Console.WriteLine($"{Name} (Manager) liderlik eğitimine katılıyor.");
        }
    }

    class Intern : Employee, ITrainable
    {
        public Intern(string name, int age, Department department) : base(name, age, department) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Intern) basit görevler yapıyor, staj görevlerini yerine getiriyor.");
        }

        public void AttendTraining()
        {
            Console.WriteLine($"{Name} (Intern) temel eğitim programına katılıyor.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Personel Yönetim Sistemi----");
            List<Employee> staff = new List<Employee>();  //Çalışan listesini oluştur

//Geçerli çalışanları try ile ekler (constructor içi validasyon hataları yakalanır)
            try
            {
                staff.Add(new Manager("Fatma Yılmaz", 35, Department.HR));
                staff.Add(new Developer("Mehmet Kaya", 28, Department.IT));
                staff.Add(new Intern("Buse Ak", 20, Department.IT));
                staff.Add(new Developer("Esma Yıldırım", 30, Department.Finance)); 
            }

            catch(ArgumentException ex)
            {
                Console.WriteLine("Çalışan eklenirken hata: " + ex.Message);
            }
            
//Geçersiz yaşta stajyer eklenmesi- hata mesajı gösterilir
            try
            {
                var badIntern = new Intern("Genç Stajyer", 16, Department.HR);
                staff.Add(badIntern);
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine("Hata (stajyer): " + ex.Message);
            }

//Boş isimli geliştirici- hata mesajı gösterilir
            try
            {
                var unnamed = new Developer("   ", 25, Department.IT);
                staff.Add(unnamed);
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine("Hata (isim boş): " + ex.Message);
            }

            Console.WriteLine("\n----Personel Listesi----");
            foreach (var emp in staff)  //Personel listesini döngü ile gez
            {
                Console.WriteLine("\n" + emp.ToString());
                emp.Work();

//Çalışan rapor üretebiliyorsa GenerateReport çağırır
                if(emp is IReportable r)
                {
                    r.GenerateReport();
                }

//Çalışan eğitime katılabiliyorsa AttendTraining çağırır
                if(emp is ITrainable t)
                {
                    t.AttendTraining();
                }
            }

            Console.WriteLine("\nProgram sonlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }   
    }
}