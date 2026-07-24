namespace Quantum_Radar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("           QUANTUM RADAR SYSTEM         ");
            Console.WriteLine("========================================\n");

            List<IRule> rules = new List<IRule>
            {
                new VehicleSpeedRule(CarType.Truck, 60, 300),
                new VehicleSpeedRule(CarType.Private, 80, 300),
                new SeatbeltRule(100)
            };

            Radar radar = new Radar(rules);

            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Vehicle("ABC-123", DateTime.Now, 95, CarType.Private, true),
                 new Vehicle("TRK-999", DateTime.Now, 75, CarType.Truck, true),
                new Vehicle("XYZ-777", DateTime.Now, 70, CarType.Private, true),
                new Vehicle("ABC-123", DateTime.Now, 100, CarType.Private, false)
            };

            Console.WriteLine("--- Processing Vehicles Passing Through Radar ---\n");
            foreach (var vehicle in vehicles)
            {
                radar.VehiclePassed(vehicle);
            }

            Console.WriteLine("\n========================================");
            Console.WriteLine("           FINAL RADAR REPORTS          ");
            Console.WriteLine("========================================");

            Console.WriteLine("\n1- All Aggregated Fines:");
            radar.PrintAllFines();

            Console.WriteLine("\n2- Violated Rules Breakdown:");
            radar.PrintCountOfEachviolated();

            Console.WriteLine("\n========================================");
        }
    }
}
