using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pattern_prototype
{
    
    public interface IMyCloneable<T> where T : class
    {
        T Clone();
    }


    public abstract class Vehicle : IMyCloneable<Vehicle>, ICloneable
    {
        public string Name { get; set; }
        public int Year { get; set; }

        protected Vehicle(string name, int year)
        {
            Name = name;
            Year = year;
        }

        protected Vehicle(Vehicle other)
        {
            Name = other.Name;
            Year = other.Year;
        }

        public abstract Vehicle Clone();
              
        Vehicle IMyCloneable<Vehicle>.Clone() => Clone();
               
        object ICloneable.Clone() => Clone();

        public override string ToString() => $"Vehicle: {Name}, {Year}";
    }


    public class Car : Vehicle, IMyCloneable<Car>, ICloneable
    {
        public int Doors { get; set; }
        public string BodyType { get; set; }

        public Car(string name, int year, int doors, string bodyType)
            : base(name, year)
        {
            Doors = doors;
            BodyType = bodyType;
        }

        protected Car(Car other) : base(other)
        {
            Doors = other.Doors;
            BodyType = other.BodyType;
        }

        public override Vehicle Clone() => new Car(this);
 
        Car IMyCloneable<Car>.Clone() => new Car(this);

        object ICloneable.Clone() => new Car(this);

        public override string ToString() =>
            $"Car: {Name}, {Year}, doors={Doors}, body={BodyType}";
    }


    public class Truck : Vehicle, IMyCloneable<Truck>, ICloneable
    {
        public double PayloadTons { get; set; }
        public int Axles { get; set; }

        public Truck(string name, int year, double payloadTons, int axles)
            : base(name, year)
        {
            PayloadTons = payloadTons;
            Axles = axles;
        }

        protected Truck(Truck other) : base(other)
        {
            PayloadTons = other.PayloadTons;
            Axles = other.Axles;
        }

        public override Vehicle Clone() => new Truck(this);

        Truck IMyCloneable<Truck>.Clone() => new Truck(this);

        object ICloneable.Clone() => new Truck(this);

        public override string ToString() =>
            $"Truck: {Name}, {Year}, payload={PayloadTons}t, axles={Axles}";
    }



    public class ElectricCar : Car, IMyCloneable<ElectricCar>, ICloneable
    {
        public int BatteryCapacityKwh { get; set; }
        public int RangeKm { get; set; }

        public ElectricCar(string name, int year, int doors, string bodyType,
                           int batteryCapacityKwh, int rangeKm)
            : base(name, year, doors, bodyType)
        {
            BatteryCapacityKwh = batteryCapacityKwh;
            RangeKm = rangeKm;
        }

        protected ElectricCar(ElectricCar other) : base(other)
        {
            BatteryCapacityKwh = other.BatteryCapacityKwh;
            RangeKm = other.RangeKm;
        }

        public override Vehicle Clone() => new ElectricCar(this);

        ElectricCar IMyCloneable<ElectricCar>.Clone() => new ElectricCar(this);

        object ICloneable.Clone() => new ElectricCar(this);

        public override string ToString() =>
            $"ElectricCar: {Name}, {Year}, doors={Doors}, body={BodyType}, " +
            $"battery={BatteryCapacityKwh}kWh, range={RangeKm}km";
    }

    internal class Program
    {
        static void Main()
        {
            var car = new Car("Lada", 2022, 4, "Sedan");
            var truck = new Truck("KAMAZ", 2019, 20.0, 3);
            var ev = new ElectricCar("Tesla ", 2023, 4, "Sedan", 75, 500);

            Car carClone = ((IMyCloneable<Car>)car).Clone();
            carClone.Name = "Lada (копия)";

            Truck truckClone = ((IMyCloneable<Truck>)truck).Clone();
            truckClone.PayloadTons = 25.0;

            ElectricCar evClone = ((IMyCloneable<ElectricCar>)ev).Clone();
            evClone.RangeKm = 600;

            Car carViaICloneable = (Car)((ICloneable)car).Clone();

            Vehicle vehicleBase = car.Clone();

            Console.WriteLine("=== Оригиналы ===");
            Console.WriteLine(car);
            Console.WriteLine(truck);
            Console.WriteLine(ev);
            Console.WriteLine();

            Console.WriteLine("=== Клоны (изменены независимо) ===");
            Console.WriteLine(carClone);
            Console.WriteLine(truckClone);
            Console.WriteLine(evClone);
            Console.WriteLine();

            Console.WriteLine("=== Проверка независимости ===");
            Console.WriteLine($"car.Name      = {car.Name}");
            Console.WriteLine($"carClone.Name = {carClone.Name}");
            Console.WriteLine($"ReferenceEquals(car, carClone):            {ReferenceEquals(car, carClone)}");
            Console.WriteLine($"ReferenceEquals(car, carViaICloneable):    {ReferenceEquals(car, carViaICloneable)}");
            Console.WriteLine($"ReferenceEquals(car, vehicleBase):         {ReferenceEquals(car, vehicleBase)}");
        }
    }


}
