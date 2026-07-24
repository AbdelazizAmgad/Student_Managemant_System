using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Managemant_System
{
    internal class Student
    {
        // بحيث ان محدش يقدر يعدل على البيانات من بره الكلاس
        public int Id { get; private set; }// Make the Id property read-only from outside the class
        public string Name { get; private set; }
        public int Age { get; private set; }
        public List<Course> Course { get; private set; }
        public Student(int id, string name, int age)
        {
            this.Id = id;
            this.Name = name;
            this.Age = age;
            this.Course = new List<Course>();// Initialize the Course list to an empty list
        }

       public bool EnrollInCourse(Course course)
        {
            if (course == null)
            {
                return false;
            }
            if (this.Course.Contains(course))// Check if the student is already enrolled in the course
            {
                return false;
            }
            this.Course.Add(course);
            return true;
        }
        public void UpdateStudentInfo(string name, int age)
        {
            this.Name = name;
            this.Age = age;
        }

        public string PrintDetails()
        {
            string courseDetails = "";
            for (int i = 0; i < this.Course.Count; i++)// Loop through the courses and add their titles to the courseDetails string
            {
                courseDetails += $"\n  - {this.Course[i].Title}";
            }
            return $"Student ID: {this.Id}, Name: {this.Name}, Age: {this.Age}, Courses: {courseDetails}";
        }

        
        
    }

    
}
