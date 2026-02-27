using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13_2_Giniyatullina
{
    class Student
    {
        private string name;
        private string surname;
        private string recordBookNumber;
        private string _group;
        private string _specialization;
        public Student(string name, string surname, string recordBookNumber, string group, string specialization)
        {
            this.name = name;
            this.surname = surname;
            this.recordBookNumber = recordBookNumber;
            this._group = group;
            this._specialization = specialization;
        }
        public string getName()
        {
            return this.name;
        }
        public string getSurname()
        {
            return this.surname;
        }
        public string getRecordBookNumber()
        {
            return this.recordBookNumber;
        }
        public void setName(string name)
        {
            this.name = name;
        }
        public void setSurname(string surname)
        {
            this.surname = surname;
        }
        public void setRecordBookNumber(string recordBookNumber)
        {
            this.recordBookNumber = recordBookNumber;
        }
        public string Group
        {
            get { return _group; }
            set { _group = value; }
        }
        public string Specialization
        {
            get { return _specialization; }
            set { _specialization = value; }
        }
    }
}
