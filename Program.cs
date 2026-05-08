using SolidPrinciples.SRP;
using SolidPrinciples.OPENCLOSED;
using SolidPrinciples.LISKOVRP;
using SolidPrinciples.InterfaceSegretion;
using SolidPrinciples.DEPENDENCYINVERSION;

class Program
{ 
  public static void Main(String[] args)
    {
        Console.WriteLine("\\\\\\\\\\\\ SINGE RESPONSIBILITY PRINCIPLE \\\\\\\\\\\\");

        //Single Responsibility Principle
        UserService US =new UserService();
        US.CreateUser();


        //OPEN CLOSED Principle
        //here in open closed priciple we defined interface logic we created a common rule for (interface, GetDiscout)
        //and we created calsses festivaldiscout student discount for different purposes(different discount)
        //then we created main class PriceCalculator which calls GetDiscount Method which is common for all class
        //in program.cs we create object and call the specific classes 
        //without editing the existing code we just added extension classes 
        //i.e open for extension and closed for modification.
        Console.WriteLine("\\\\\\\\\\\\ OPEN CLOSED PRINCIPLE \\\\\\\\\\\\");

        var Cal = new PriceCalculator();
        var Result = Cal.Calculator(1000, new FestivalDiscount());
        Console.WriteLine(Result);
        Console.WriteLine( " here we implementend OCP as 1st we write code for only festival discount then witgout touching tht code we just added new studentdiscount class for more discount, here open for modification but not allowed for editing existed code");
        
        var Result2 = Cal.Calculator(1000, new StudentDiscount());
        Console.WriteLine(Result2);


        // LISKOV PRiciple 
        //here child class is behaving like the parent class without changing or breaking the behaviour
        //as parent== vehicle (moves) 
        //child== car and bicycle (both moves) as like parent 
        Console.WriteLine("\\\\\\\\\\\\ LISKOV PRINCIPLE \\\\\\\\\\\\");
        Vehicle v1= new Car();
        v1.Move();

        Vehicle v2= new Bicycle();
        v2.Move();

        //Interface Segration Principle 

        //here we created 2 interfaces iworkable(move) and ieatable (eat)
        // as we have 2 classes human and robot 
        // so human can work and eat but robot cannot eat 
        //so here for human both interfaces must be inherited and for robot only one interface is necessary 
        //so defiantion is classes are not forced to implement the unnecessary method 
        //so created separate interface for specific method 
        Console.WriteLine("|||||||||INTERFACE SEGRETION |||||||||||||||||||");
        Human h=new Human();
        h.Work();
        h.Eat();
       
        
        Robot robot=new Robot();
        robot.Work();


        //DEPENDENCY INVERSION PRINCIPLE
        //high level modules should not depend on the low level modules
        //depends on INTERFACES not on CONCRETE METHOD.
        //Notification does NOT depend on:EmailService, SmsService
        // Notification depends on IMessageservice.



        Console.WriteLine("|||||DEPENDENCY INVERSION PRINCIPLE");

        var note=new Notification(new Emailservice());
        note.Notify("Hello from email");

        var note2 = new Notification(new SmsService());
        note2.Notify("HII from sms");

    }
}
