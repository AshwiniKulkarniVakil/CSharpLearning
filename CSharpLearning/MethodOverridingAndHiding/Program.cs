namespace MethodOverridingAndHiding
{
    /* POINTS TO NOTE
     Method Overriding and Hiding can be seen in Inheritance scenarios.
     Method Overriding is done using 'virtual' keyword in base class and 'override' keyword in derived class.
     When we create Base class reference and assign it to Derived class object, the overridden method in derived class is called.
     E.g., BaseClassNew bn = new DerivedClassNew(); bn.VirtualShow(); calls DerivedClassNew's overridden method.
        
    Method Hiding is done using 'new' keyword in derived class.
    When we create Base class reference and assign it to Derived class object, the base class method is called 
        if derived class method is marked with new keyword.
    E.g., BaseClassNew bn = new DerivedClassNew(); bn.NewShow(); calls BaseClassNew's NewShow method.
     */
    public class Program
    {
        static void Main(string[] args)
        {
            BaseClassNew bn = new DerivedClassNew();
            bn.VirtualShow(); // Calls DerivedClassNew overriden VirtualShow method
            bn.NewShow(); // Calls BaseClassNew New Show method
            bn.NormalShow(); // Calls BaseClassNew Show method

            DerivedClassNew dn = new DerivedClassNew();
            dn.NewShow(); // Calls DerivedClassNew New Show method
        }
    }
    public class BaseClassNew
    {

        public void NormalShow()
        {
            Console.WriteLine("BaseClassNew Show method");
        }

        public virtual void VirtualShow()
        {
            Console.WriteLine("BaseClassNew virtual Display method");
        }

        public void NewShow()
        {
            Console.WriteLine("BaseClassNew New Show method");
        }
    }

    public class DerivedClassNew : BaseClassNew
    {
        public new void Show()
        {
            Console.WriteLine("DerivedClassNew Show method");
        }
        public override void VirtualShow()
        {
            Console.WriteLine("DerivedClassNew overriden VirtualShow method");
        }
        public new void NewShow()
        {
            Console.WriteLine("DerivedClassNew New Show method");
        }
    }

    public class DemoAccessModifiers
    {
        private int PanNo;
        protected int AadhaarNo;
        internal int VoterId;
        public int PassportNo;

        private void PrivateMethod()
        {
            PanNo= 123456;
            Console.WriteLine("Private Method");
        }
        protected void ProtectedMethod()
        {
            PanNo= 234567;
            Console.WriteLine("Protected Method");
        }
        internal void InternalMethod()
        {
            PanNo= 654321;
            Console.WriteLine("Internal Method");
        }
        public void PublicMethod()
        {
            Console.WriteLine("Public Method");
        }
    }
}
