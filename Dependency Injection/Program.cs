using Dependency_Injection.Models;

namespace DependencyInjection
{
    internal class Program
    {
        static void Main (string[] args)
        {
            Home home = new Home();
           Person person = new Person(home);
            person.TakeRefuge();
            person.School = new College(); //here in can only change the class and do diff things wihout needinng to change the classes content which reduces dependency and coupling
            person.Study();
            person.GetTreatment(new Hospital());
        }
    }

}
