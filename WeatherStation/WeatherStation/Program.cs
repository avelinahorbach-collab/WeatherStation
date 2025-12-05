using Database;

var user = new User("", 999);
var sensor = new Sensor { Id = 1, Type = "Temp", Name = "T1", MeasurementDate = DateTime.Now };

Console.WriteLine(user.Name);
Console.WriteLine(sensor.Name);