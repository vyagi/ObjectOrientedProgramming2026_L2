Car car1 = new Car("Ford", "Mondeo", 6.1, 60);

//Console.WriteLine(car1.Brand);
//Console.WriteLine(car1.Model);
//Console.WriteLine(car1.FuelConsumption);
//Console.WriteLine(car1.TankCapacity);

//Console.WriteLine(car1.CurrentFuelLevel);
car1.AddFuel(40);
//Console.WriteLine(car1.CurrentFuelLevel);
car1.AddFuel(40);
//Console.WriteLine(car1.CurrentFuelLevel);

car1.Drive(800);
Console.WriteLine(car1.Odometer);
Console.WriteLine(car1.CurrentFuelLevel);
car1.Drive(800);
Console.WriteLine(car1.Odometer);
Console.WriteLine(car1.CurrentFuelLevel);

public class Car
{
    private string _brand;
    private string _model;
    private double _fuelConsumption;
    private int _tankCapacity;
    private double _currentFuelLevel;
    private double _odometer;

    public string Brand => _brand;
    public string Model => _model;
    public double FuelConsumption => _fuelConsumption;
    public int TankCapacity => _tankCapacity;
    public int CurrentFuelLevel => (int)_currentFuelLevel;
    public int Odometer => (int)_odometer;

    public void Drive(double distance)
    {
        if (distance < 0)
            throw new ArgumentOutOfRangeException(nameof(distance), "The distance cannot be negative");

        var maximumDistance = _currentFuelLevel / _fuelConsumption * 100;

        if (distance <= maximumDistance)
        {
            _odometer += distance;
            _currentFuelLevel -= distance * _fuelConsumption / 100;
        }
        else
        {
            _odometer += maximumDistance;
            _currentFuelLevel = 0;
        }
    }

    public void AddFuel(double addedFuel)
    {
        if (addedFuel < 0)
            throw new ArgumentOutOfRangeException(nameof(addedFuel), "The added fuel cannot be negative");

        _currentFuelLevel += addedFuel;

        if (_currentFuelLevel > _tankCapacity)
            _currentFuelLevel = _tankCapacity;
    }


    public Car(string brand, string model, double fuelConsumption, int tankCapacity)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentNullException(nameof(brand), "The brand cannot be null or empty");

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentNullException(nameof(model), "The model cannot be null or empty");

        if (fuelConsumption <= 0)
            throw new ArgumentOutOfRangeException(nameof(fuelConsumption), "The fuel consumption must be positive");

        if (tankCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(tankCapacity), "The tank capacity must be positive");

        _brand = brand;
        _model = model;
        _fuelConsumption = fuelConsumption;
        _tankCapacity = tankCapacity;
    }
}