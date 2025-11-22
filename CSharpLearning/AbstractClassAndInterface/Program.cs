namespace AbstractClassAndInterface
{
    /*
     POINTS TO REMEMBER:
     ABSTRACT CLASS:
         Abstract Class generally acts as a base class and the class implementing it needs to Override the abstract method implementation.
         An Abstract class can have both abstract methods (without body) and concrete methods (with body)
         Objects of Abstract class cannot be created directly.
         Abstract class can have fields and constructors.
    INTERFACE:
      Multiple Inheritance is possible using Interfaces.
        All methods in an Interface are abstract by default (without body).
        Interfrace cannot have fields or constructors.
    Interfaces Help to achieve loose coupling.
    Interfaces helps in unit testing by allowing the use of mock implementations.
    Interfaces in ASP.NET Core are widely used for Dependency Injection.
     */
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Abstract class and Interface Demo! \n \n");
            HomeLoan homeLoanObj = new HomeLoan();
            homeLoanObj.employeePANNumber = "ABCDE1234F";
            homeLoanObj.accountNumber = 1234567890;
            homeLoanObj.CBILScore = 750;
            homeLoanObj.ShowApplicantDetails();
            homeLoanObj.GetInterestRate();

            VehicleLoan vehicleLoanObj = new VehicleLoan();
            vehicleLoanObj.employeePANNumber = "XYZAB5678K";
            vehicleLoanObj.accountNumber = 987654321;
            vehicleLoanObj.CBILScore = 680;
            vehicleLoanObj.ShowApplicantDetails();
            vehicleLoanObj.ValidateLoanApplication();
            vehicleLoanObj.GetInterestRate();
            vehicleLoanObj.ProcessLoanApplication();

        }
    }
    public abstract class Loan
    {
        public string? employeePANNumber;
        public int accountNumber;
        public int CBILScore;
        
        public abstract void GetInterestRate();
        public void ShowApplicantDetails()
        {
            Console.WriteLine("Employee PAN Number: " + employeePANNumber);
            Console.WriteLine("Account Number: " + accountNumber);
            Console.WriteLine("CIBIL Score: " + CBILScore);
        }

    }

    public class HomeLoan : Loan
    {
        public override void GetInterestRate()
        {
            Console.WriteLine("Home Loan Interest Rate is 8.5%");
        }
    }

    public class VehicleLoan : Loan,ILoanProcessor, ILoanValidator
    {
        public override void GetInterestRate()
        {
            Console.WriteLine("Vehicle Loan Interest Rate is 12.5%");
        }
        public void ProcessLoanApplication()
        {
            Console.WriteLine("Processing Vehicle Loan Application");
        }
        public void ValidateLoanApplication()
        {
            Console.WriteLine("Validating Vehicle Loan Application");
        }
    }

    public interface ILoanProcessor
    {
        void ProcessLoanApplication();
    }
    public interface ILoanValidator
    {
        void ValidateLoanApplication();
    }
}
