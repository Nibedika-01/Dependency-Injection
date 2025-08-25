using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dependency_Injection.Models
{
    public class Person
    {
        private Home _home;
        private IEducationInstitution _school;

        public IEducationInstitution School
        {
            set
            {
                _school = value;
            }
        }


        public Person(Home home)
        {
            _home = home; //constructor injection
            //_school = new School(); yesko lagi property injection wala
        }

        public void TakeRefuge()
        {
            _home.ProvideShelter(this);
        }
        public void Study()
        {
            if(_school != null)
            { 
                _school.Teach(this);
            }
        }
        public void GetTreatment(Hospital hospital)
        {
            hospital.Cure(this);
        }
    }
}
