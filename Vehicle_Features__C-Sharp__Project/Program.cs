using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Features__C_Sharp__Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MotorCycle m = new MotorCycle
            {
                Model = "Yamaha R15",
                YearMake = 2015,
                CC = 160,
                StartingMethod = "Self start",
                Type = VehicleType.MotorCycle,
                Mileage = 13.5
            };
            m.AddExteriorFeatures("Fog Light", "Hydralic Horn", "Something");
            Console.WriteLine(m.Details());
            Console.WriteLine(m.GetExteriorFeatures());
            Console.WriteLine($"============================================");
            Console.WriteLine();

            Car c = new Car
            {
                Model = "Toyota XCorolla",
                YearMake = 2010,
                CC = 1500,
                Doors = 4,
                Type = VehicleType.Car
            };
            c.AddInteriorFeatures("Auto Gear", "GPS", "AC");
            Console.WriteLine(c.Details());
            Console.WriteLine(c.GetInteriorFeatures());
            Console.WriteLine($"============================================");

            Console.WriteLine("Generic Test C");
            Console.WriteLine($"============================================");
            GenericInfo<Car> gi = new GenericInfo<Car>();
            Console.WriteLine(gi.GetDetails(c));
            Console.WriteLine();

            Console.WriteLine("Generic Test M");
            Console.WriteLine($"============================================");
            TypeSpecificInfo<MotorCycle> th = new TypeSpecificInfo<MotorCycle>();
            Console.WriteLine(th.GetDetails<MotorCycle>(m));



            Console.ReadLine();




        }
    }
    public enum VehicleType
    {
        MotorCycle,
        Car

    }
    public abstract class Vehicle
    {
        public string Model { get; set; }
        public int YearMake { get; set; }
        public VehicleType Type { get; set; }
        public Vehicle() { }
        public Vehicle(string model, int yearMake, VehicleType type)
        {
            this.Model = model;
            this.YearMake = yearMake;
            this.Type = type;
        }
        public abstract string Details();
    }
    public class TwoWheeler : Vehicle
    {
        public int CC { get; set; }

        public string StartingMethod { get; set; }
        public double Mileage { get; set; }
        public TwoWheeler() { }
        public TwoWheeler(string model, int yearMake, VehicleType type, int cC, string startingMethod, double mileage) : base(model, yearMake, type)
        {
            CC = cC;
            StartingMethod = startingMethod;
            Mileage = mileage;
        }
        public override string Details()
        {
            return $"{Model}\n{YearMake}\n{Type}\n{CC}\n{StartingMethod}\n{Mileage}\n";
        }
    }
    public sealed class MotorCycle : TwoWheeler, IExteriorDesign
    {
        public MotorCycle() { }
        public MotorCycle(string model, int yearMake, VehicleType type, int cC, string startingMethod, double mileage) : base(model, yearMake, type, cC, startingMethod, mileage)
        {
        }
        string[] features;
        public void AddExteriorFeatures(params string[] features)
        {
            this.features = features;
        }
        public string GetExteriorFeatures()
        {
            return string.Join(",", this.features);
        }
    }
    public interface IExteriorDesign
    {
        void AddExteriorFeatures(params string[] features);
        string GetExteriorFeatures();
    }

    public class FourWheeler : Vehicle
    {
        public FourWheeler() { }
        public FourWheeler(string model, int yearMake, VehicleType vehicleType, int doors, int cc) : base(model, yearMake, vehicleType)
        {
            this.Doors = doors;
            this.CC = cc;
        }
        public int Doors { get; set; }
        public int CC { get; set; }
        public override string Details()
        {
            return $"{Type} car\n{Model}, {YearMake}\n{CC}cc, {Doors} doors";
        }
    }
    public sealed class Car : FourWheeler, IInteriorDesign
    {
        public Car() { }
        public Car(string model, int yearMake, VehicleType vehicleType, int doors, int cc) : base(model, yearMake, vehicleType, doors, cc)
        {

        }
        string[] features;
        public void AddInteriorFeatures(params string[] features)
        {
            this.features = features;
        }
        public string GetInteriorFeatures()
        {
            return string.Join(",", features);
        }
    }
    public interface IInteriorDesign
    {
        void AddInteriorFeatures(params string[] features);
        string GetInteriorFeatures();
    }
    public interface IGenericInfo<T>
    {
        string GetDetails<T1>(T1 obj) where T1 : Vehicle;
    }
    public class GenericInfo<T> : IGenericInfo<T>
    {
        public string GetDetails<T1>(T1 obj) where T1 : Vehicle
        {
            return obj.Details();
        }
    }
    public interface ITypeSpecificInfo<T>
    {
        string GetDetails<T1>(T1 obj) where T1 : Vehicle;
    }
    public class TypeSpecificInfo<T> : ITypeSpecificInfo<T>
    {
        public string GetDetails<T1>(T1 obj) where T1 : Vehicle
        {
            return obj.Details();
        }
    }

}
