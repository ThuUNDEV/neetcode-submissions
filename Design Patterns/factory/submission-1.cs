public interface IVehicle {
    string getType();
}

public class Car : IVehicle {
    public string getType() {
        return "Car";
    }
}

public class Bike : IVehicle {
    public string getType() {
        return "Bike";
    }
}

public class Truck : IVehicle {
    public string getType() {
        return "Truck";
    }
}

public abstract class VehicleFactory {
    public abstract IVehicle createVehicle();
}

public class CarFactory : VehicleFactory {
    public override IVehicle createVehicle(){

        Car car= new Car();
        return car;
    }
}

public class BikeFactory : VehicleFactory {
     public override IVehicle createVehicle(){
        Bike car = new Bike();

        return car;
    }
}

public class TruckFactory : VehicleFactory {
     public override IVehicle createVehicle(){

       Truck car = new Truck();

        return car;
    }
}
