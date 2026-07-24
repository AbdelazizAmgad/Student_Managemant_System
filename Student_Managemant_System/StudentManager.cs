using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Managemant_System
{
    internal class StudentManager
    {
        public List<Student> Students { get; private set; }// Make the Students property read-only from outside the class
        public List<Course> Courses { get; private set; }
        public List<Instructor> Instructors { get; private set; }
        public StudentManager()
        {
            this.Students = new List<Student>();
            this.Courses = new List<Course>();
            this.Instructors = new List<Instructor>();
        }

        public bool AddStudent(Student student)
        {
            if (student == null) return false;

            for (int i = 0; i < this.Students.Count; i++)// Loop through the list of students to check if the student already exists
            {
                if (this.Students[i].Id == student.Id)
                    return false;
            }

            this.Students.Add(student);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (instructor == null) return false;

            for(int i = 0; i < this.Instructors.Count; i++)// Loop through the list of instructors to check if the instructor already exists
            {
                if (this.Instructors[i].Id == instructor.Id)
                    return false;
            }

            this.Instructors.Add(instructor);
            return true;
        }
        public bool AddCourse(Course course)// Method to add a course to the ((list)) of courses
        {
            if (course == null) return false;

            for (int i = 0; i < this.Courses.Count; i++)// Loop through the list of courses to check if the course already exists
            {
                if (this.Courses[i].Id == course.Id)
                    return false;
            }

            this.Courses.Add(course);
            return true;
        }

        public Student FindStudent(int id)// Methof to find a student by ID من نفس نوع كلاس الطالب علشان ارجع نفس الكلاس
        {
            for (int i = 0; i < this.Students.Count; i++)
            {
                if (this.Students[i].Id == id)
                    return this.Students[i];
            }
            return null;
        }

        public Student FindStudent(string name)// Method to find a student by name
        {
            for (int i = 0; i < this.Students.Count; i++)
            {
                if (this.Students[i].Name.ToLower() == name.ToLower())
                    return this.Students[i];
            }
            return null;
        }

        public Course FindCourse(int id)// Method to find a course by ID
        {
            for (int i = 0; i < this.Courses.Count; i++)
            {
                if (this.Courses[i].Id == id)
                    return this.Courses[i];
            }
            return null;
        }

        public Course FindCourse(string title)// Method to find a course by title
        {
            for (int i = 0; i < this.Courses.Count; i++)
            {
                if (this.Courses[i].Title.ToLower() == title.ToLower())
                    return this.Courses[i];
            }
            return null;
        }

        public Instructor FindInstructor(int id)// Method to find an instructor by ID
        {
            for (int i = 0; i < this.Instructors.Count; i++)
            {
                if (this.Instructors[i].Id == id)
                    return this.Instructors[i];
            }
            return null;
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)// Method to enroll a student in a course
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);
            if (student == null || course == null)
                return false;
            return student.EnrollInCourse(course);
        }

        public bool DeleteStudent(int id)
        {
            Student student = FindStudent(id);
            if (student == null)
                return false;
            this.Students.Remove(student);
            return true;
        }

        public bool UpdateStudent(int id, string name, int age)// Method to update a student's information
        {
            Student student = FindStudent(id);
            if (student == null)
                return false;
            student.UpdateStudentInfo(name, age);// Call the UpdateStudentInfo method of the Student class to update the student's information
            return true;
        }


        public bool IsStudentEnrolledInCourse(int studentId, int courseId)//(Bouns) Method to check if a student is enrolled in a course
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);
            if (student == null || course == null)
                return false;
            return student.Course.Contains(course);// Check if the student's list of courses contains the course (instead of looping through the list of courses)
        }

        public string GetInstructorName(string courseTitle)// Method to get the name of the instructor for a course by course title
        {
            Course course = FindCourse(courseTitle);
            if (course == null)
                return null;
            return course.Instructor.Name;
        }
    }
}
