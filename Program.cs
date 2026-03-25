using task;
// Laptop laptop = new Laptop(8, 256, 1, 1.8);
//        laptop.CheckWeight();
//
//        SmartPhone phone = new SmartPhone(12, 128, 2, 0);
//        phone.TakeSelfie();
//        phone.TakeSelfie();
//
//        Computer pc = new Computer(4, 128, 1);
//        pc.AddRam(4);
//        pc.AddStorage(256);
//
//        Console.WriteLine($"RAM: {pc.Ram}, Storage: {pc.Storage}");



 PassengerCar car = new PassengerCar("MRS", 180, 4, 5);
        car.GetInfo();
        System.Console.WriteLine("-------------------------------");

        CargoCar truck = new CargoCar("Vector", 140, 6, 10000);
        truck.GetInfo();

     System.Console.WriteLine("-------------------------------");


        PassengerPlane plane = new PassengerPlane("Porche", 950, 10000, 180);
        plane.GetInfo();

      System.Console.WriteLine("-------------------------------");

        CargoPlane cargoPlane = new CargoPlane("xundai", 750, 8000, 50000);
        cargoPlane.GetInfo();

       System.Console.WriteLine("-------------------------------");

        Train train = new Train("Mehri modar", 200, 10);
        train.GetInfo();