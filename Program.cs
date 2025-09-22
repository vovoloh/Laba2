using System;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        public abstract class Department
        {
            private string _name;
            private int _age;

            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            public int Age
            {
                get { return _age; }
                set { _age = value; }
            }

            public Department(string name, int age)
            {
                _name = name;
                _age = age;
            }
            public abstract void DisplayInfo();

            public virtual void ShowBasicInfo()
            {
                Console.WriteLine("Имя Фамилия: {0}, Возраст: {1}", _name, _age);
            }
        }

        public class Worker : Department
        {
            private int _experience;

            public int Experience
            {
                get { return _experience; }
                set { _experience = value; }
            }

            public Worker(string name, int age, int experience) : base(name, age)
            {
                _experience = experience;
            }
            public override void DisplayInfo()
            {
                ShowBasicInfo();
                Console.WriteLine("Опыт работы: {0} лет", _experience);
            }

            public void Work()
            {
                Console.WriteLine("{0} выполняет работу", Name);
            }
        }

 
        public class Administration : Department
        {
            private int _experience;

            public int Experience
            {
                get { return _experience; }
                set { _experience = value; }
            }

            public Administration(string name, int age, int experience) : base(name, age)
            {
                _experience = experience;
            }


            public override void DisplayInfo()
            {
                ShowBasicInfo();
                Console.WriteLine("Опыт работы администратора: {0} лет", _experience);
            }

            public void DisplayInfo(string department)
            {
                DisplayInfo();
                Console.WriteLine("Отдел: {0}", department);
            }
        }


        public class Engineer : Worker
        {
            private string _specialization;

            public string Specialization
            {
                get { return _specialization; }
                set { _specialization = value; }
            }

            public Engineer(string name, int age, int experience, string specialization)
                : base(name, age, experience)
            {
                _specialization = specialization;
            }
            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine("Специальность: {0}", _specialization);
            }

            public new void Work()
            {
                Console.WriteLine("{0} работает инженером по специальности {1}", Name, Specialization);
            }
        }

        static void Main(string[] args)
        {

            Worker worker = new Worker("Матвей Матвеев", 32, 10);
            Administration administration = new Administration("Салим Салимов", 19, 9);
            Engineer engineer = new Engineer("Егор Егоров", 23, 6, "3 разряд");

            Department[] departments = { worker, administration, engineer };
            foreach (var dept in departments)
            {
                dept.DisplayInfo();
                Console.WriteLine();
            }
            Console.WriteLine("\nРабота сотрудников:");
            worker.Work();
            engineer.Work();
            Console.ReadLine();
        }
    }
}