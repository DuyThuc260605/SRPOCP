using SRPOCP.log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //IShape shape = new Circle(5);
            //Console.WriteLine($"Area of Circle with radius {5} is {shape.Area()}");
            //IShape square = new Square(4);
            //Console.WriteLine($"Area of Square with side {4} is {square.Area()}");
            //IShape triangle = new Triangle(3, 4);
            //Console.WriteLine($"Area of Triangle with base {3} and height {4} is {triangle.Area()}");
            //IShape rectangle = new Rectangle(4, 5);
            //Console.WriteLine($"Area of Rectangle with length {4} and width {5} is {rectangle.Area()}");



            //ILogger fileLogger = new FileLogger();
            //Logger logger = new Logger(fileLogger);
            //logger.Log("This is a log message to file.");
            //ILogger dbLogger = new DatabaseLogger();
            //Logger dbLog = new Logger(dbLogger);
            //dbLog.Log("This is a log message to database.");


            IPaymentProcessor paypalProcessor = new PayPalPayment();
            PaymentGateway paymentGateway = new PaymentGateway(paypalProcessor);
            paymentGateway.ProcessPayment(100.00m);
            IPaymentProcessor momoProcessor = new MomoPayment();
            PaymentGateway momoPayment = new PaymentGateway(momoProcessor);
            momoPayment.ProcessPayment(50.00m);


        }
    }
}
