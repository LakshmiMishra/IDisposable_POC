namespace IDisposable_POC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("IDisposbale example");
            using(var db=new DatabaseClass())// using statement ensures that Dispose() is called even if an exception occurs
            {
                db.ExecuteQuery("SELECT * FROM Users");
            }// automatically calls Dispose() at the end of the using block
        

            SomeMethod();
            Console.ReadLine();
        }
        static void SomeMethod()
        //in c# 8.0 and later, you can use a using declaration which is more concise and does not require an additional block scope
        {
            using var db3 = new DatabaseClass(); // using declaration, Dispose() will be called at the end of the scope (end of SomeMethod)
            db3.ExecuteQuery("SELECT * FROM Orders");
        }//dispose will be called here when db3 goes out of scope
    }
}
