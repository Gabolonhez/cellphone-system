using cellphone_system.Models;

Iphone i1 = new Iphone("12345", "10", "0001", 128, "Iphone");
Nokia n1 = new Nokia("54321", "3310", "0002", 32, "Nokia");

Console.WriteLine("Iphone Actions:");
i1.PowerOn();
i1.Call();  
i1.ReceiveCall();
i1.InstallApp("Facebook");
i1.SendMessage();
i1.ReceiveMessage();
i1.PowerOff();

Console.WriteLine("\n-----------------------");

Console.WriteLine("\nNokia Actions:");
n1.PowerOn();
n1.Call();
n1.ReceiveCall();
n1.InstallApp("Whatsapp");
n1.SendMessage();
n1.ReceiveMessage();
n1.PowerOff();

