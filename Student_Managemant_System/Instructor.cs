using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Managemant_System
{
    internal class Instructor
    {
        public int Id { get; private set; }// Make the Id property read-only from outside the class
        public string Name { get; private set; }
        public string Specialization { get; private set; }
        public Instructor(int id, string name, string specialization)
        {
            this.Id = id;
            this.Name = name;
            this.Specialization = specialization;
        }

        public void UpdateInfo(string name, string specialization)
        {
            if (!string.IsNullOrEmpty(name))// Check if the name is not null or empty before updating
            {
                this.Name = name;
            }
            if (!string.IsNullOrEmpty(specialization))
            {
                this.Specialization = specialization;
            }
        }

        public string PrintDetails()
        {
            return $"Instructor ID: {this.Id}, Name: {this.Name}, Specialization: {this.Specialization}";
        }
    }
}
