namespace Generics
{
    internal class Program_Old
    {
        static void MainOld(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //UPIPayment uPIPayment = new UPIPayment();
            //uPIPayment.amount = 10000;
            //Payment<UPIPayment> uPIpayment = new Payment<UPIPayment>();
            //uPIpayment.ProcessPayment(uPIPayment);
            //Payment<CardPayment> cardPayment = new Payment<CardPayment>();
            //cardPayment.ProcessPayment(new CardPayment() { amount = 5000 });
            // Generic implementation of Loan
            Loan<HomeLoan> homeLoan = new Loan<HomeLoan>();
            homeLoan.ApplyLoan(new HomeLoan() { loanAmount = 500000 });
            homeLoan.GetAllLoans();
            homeLoan.GetLoanById(1);

        }

        public interface IPayment
        {
            public int amount { get; set; }
        }

        public class Payment<T> where T : IPayment
        {
            public void ProcessPayment(T payment)
            {
                Console.WriteLine($"Payment processed for amount:{payment.amount}");

            }
        }

        public class UPIPayment : IPayment
        {
            public int amount { get; set; }
        }
        public class CardPayment : IPayment
        {
            public int amount { get; set; }
        }

        public class Loan<T> where T : class
        {
            public void ApplyLoan(T loanType)
            {
                Console.WriteLine($"Loan applied for type: {loanType.GetType().Name}");
            }
            public List<Loan<T>> GetAllLoans()
            {
                return new List<Loan<T>>();
            }
            public Loan<T> GetLoanById(int id)
            {
                return new Loan<T>();
            }
        }

        public class HomeLoan
        {
            public int loanAmount { get; set; }
        }
        public class VehicleLoan 
        {
            public int loanAmount { get; set; }
        }
        public class PersonalLoan
        {
            public int loanAmount { get; set; }
        }
        public class EducationLoan
        {
            public int loanAmount { get; set; }
        }

        }
}
