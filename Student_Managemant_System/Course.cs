using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Student_Managemant_System
{
    internal class Course
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public Instructor Instructor { get; private set; }

        public Course(int courseId, string title, Instructor instructor)
        {
            this.Id = courseId;
            this.Title = title;
            this.Instructor = instructor;
        }

        public void UpdateCourseInfo(string title, Instructor instructor)
        {
            if (!string.IsNullOrEmpty(title))
            {
                this.Title = title;
            }
            if (instructor != null)
            {
                this.Instructor = instructor;
            }
        }

        
            
        

        

        public string PrintDetails()
        {
            
            return $"Course ID: {this.Id}, Title: {this.Title}, Instructor: {this.Instructor.Name}";
        }
    }
}
