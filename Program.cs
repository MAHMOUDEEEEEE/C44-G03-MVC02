namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region GetAll
            using System;
            using System.Collections.Generic;

public class TrainerRepository
        {

            private List<Trainer> trainers = new List<Trainer>();


            public List<Trainer> GetAll()
            {
                return trainers;
            }
        }

        #endregion
        #region GetById
        using System;
using System.Collections.Generic;
using System.Linq; 

public class TrainerRepository
    {
        private List<Trainer> trainers = new List<Trainer>();


        public List<Trainer> GetAll()
        {
            return trainers;
        }


        public Trainer GetById(int id)
        {
            return trainers.FirstOrDefault(t => t.Id == id);
        }
    }

    #endregion
}
#region Create
using System;
using System.Collections.Generic;

public class TrainerRepository
{
    private List<Trainer> trainers = new List<Trainer>();

   
    public List<Trainer> GetAll()
    {
        return trainers;
    }

    
    public Trainer GetById(int id)
    {
        return trainers.FirstOrDefault(t => t.Id == id);
    }
    public void Create(Trainer newTrainer)
    {
        trainers.Add(newTrainer);
    }
}

#endregion
#region Update
class Program
{
    static void Main()
    {
        TrainerRepository repo = new TrainerRepository();

       
        repo.Create(new Trainer { Id = 1, FullName = "Mahmoud Salah", Age = 25, Specialty = "Fitness" });

        Console.WriteLine("قبل التعديل:");
        foreach (var t in repo.GetAll())
        {
            Console.WriteLine($"{t.Id} - {t.FullName} - {t.Age} - {t.Specialty}");
        }

       
        Trainer updatedTrainer = new Trainer
        {
            Id = 1, 
            FullName = "Mahmoud S. Salah",
            Age = 26,
            Specialty = "Bodybuilding"
        };

       
        bool updated = repo.Update(updatedTrainer);

        if (updated)
            Console.WriteLine("\n✅ تم تعديل بيانات المدرب بنجاح!");
        else
            Console.WriteLine("\n❌ المدرب غير موجود!");

        Console.WriteLine("\nبعد التعديل:");
        foreach (var t in repo.GetAll())
        {
            Console.WriteLine($"{t.Id} - {t.FullName} - {t.Age} - {t.Specialty}");
        }
    }
}

#endregion

