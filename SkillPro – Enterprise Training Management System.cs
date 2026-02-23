using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


// ========================= MODELS =========================

namespace SkillProTrainingSystem
{
    #region Models

    public class Employee
    {
        private static int counter = 1000;

        public string RegistrationId { get; private set; }
        public string Name { get; set; }
        public int EmployeeId { get; set; }
        public string Department { get; set; }
        public int YearsOfExperience { get; set; }

        public List<Course> EnrolledCourses { get; set; } = new();
        public Queue<string> TaskQueue { get; set; } = new();
        public Stack<string> CompletedTasks { get; set; } = new();

        public Employee(string name, int empId, string dept, int exp)
        {
            RegistrationId = "REG" + (++counter);
            Name = name;
            EmployeeId = empId;
            Department = dept;
            YearsOfExperience = exp;
        }
    }

    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Level { get; set; }
        public int DurationHours { get; set; }

        public Course(int id, string title, string level, int duration)
        {
            Id = id;
            Title = title;
            Level = level;
            DurationHours = duration;
        }
    }

    public class Feedback
    {
        public string CourseTitle { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; }
    }

    #endregion

    
    // ======================= REPOSITORY =======================
  

    #region Repository

    public interface IRepository<T>
    {
        void Add(T item);
        List<T> GetAll();
        T Find(Func<T, bool> predicate);
    }

    public class InMemoryRepository<T> : IRepository<T>
    {
        private List<T> items = new();

        public void Add(T item) => items.Add(item);
        public List<T> GetAll() => items;
        public T Find(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
    }

    #endregion

    
    // ======================= SERVICES =========================
    

    #region Services

    // Delegate & Event
    public delegate void CourseCompletedHandler(string message);

    public class NotificationService
    {
        public event CourseCompletedHandler OnCourseCompleted;
        public event CourseCompletedHandler OnCertificateIssued;

        public void RaiseCourseCompleted(string msg)
            => OnCourseCompleted?.Invoke(msg);

        public void RaiseCertificateIssued(string msg)
            => OnCertificateIssued?.Invoke(msg);
    }

    public class EnrollmentService
    {
        private Dictionary<int, Course> _catalog;

        public EnrollmentService(Dictionary<int, Course> catalog)
        {
            _catalog = catalog;
        }

        // Overload 1
        public void Enroll(Employee emp, int courseId)
        {
            if (_catalog.ContainsKey(courseId))
                Enroll(emp, _catalog[courseId]);
            else
                Console.WriteLine("Invalid Course ID");
        }

        // Overload 2
        public void Enroll(Employee emp, Course course)
        {
            emp.EnrolledCourses.Add(course);
            Console.WriteLine($"Enrolled in: {course.Title}");
        }
    }

    public class FeedbackService
    {
        private Dictionary<string, List<int>> feedbackStore = new();

        public void SubmitFeedback(string courseTitle, int rating)
        {
            if (!feedbackStore.ContainsKey(courseTitle))
                feedbackStore[courseTitle] = new List<int>();

            feedbackStore[courseTitle].Add(rating);
        }

        public async Task GenerateFeedbackReportAsync()
        {
            await Task.Delay(1000);

            Console.WriteLine("\n=== Feedback Summary ===");

            foreach (var course in feedbackStore)
            {
                double avg = course.Value.Average();
                Console.WriteLine($"{course.Key} - Avg Rating: {avg:F2}");
            }

            var topCourse = feedbackStore
                .OrderByDescending(c => c.Value.Average())
                .FirstOrDefault();

            if (topCourse.Key != null)
                Console.WriteLine($"\nTop-Rated Course: {topCourse.Key} (Avg: {topCourse.Value.Average():F2})");
        }
    }

    public class TaskManagerService
    {
        private NotificationService _notify;

        public TaskManagerService(NotificationService notify)
        {
            _notify = notify;
        }

        public void AssignTasks(Employee emp)
        {
            emp.TaskQueue.Enqueue("Complete Quiz");
            emp.TaskQueue.Enqueue("Submit Project");
            emp.TaskQueue.Enqueue("Attend Review Call");
        }

        public void CompleteAllTasks(Employee emp)
        {
            while (emp.TaskQueue.Count > 0)
            {
                string task = emp.TaskQueue.Dequeue();
                emp.CompletedTasks.Push(task);
                Console.WriteLine($"Completed: {task}");
            }

            if (emp.CompletedTasks.Count >= 3)
                _notify.RaiseCertificateIssued("Certificate Issued!");
        }
    }

    #endregion

    
    // ========================= PROGRAM ========================
    

    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Welcome to SkillPro Training System\n");

            // Course Catalog
            var courseCatalog = new Dictionary<int, Course>
            {
                {1, new Course(1, "C# Basics", "Beginner", 8)},
                {2, new Course(2, "Azure Fundamentals", "Intermediate", 6)},
                {3, new Course(3, "Advanced .NET", "Advanced", 10)}
            };

            // Services
            var enrollmentService = new EnrollmentService(courseCatalog);
            var feedbackService = new FeedbackService();
            var notificationService = new NotificationService();
            var taskManager = new TaskManagerService(notificationService);

            // Subscribe to Events
            notificationService.OnCourseCompleted += msg =>
                Console.WriteLine($"[Notification] {msg}");

            notificationService.OnCertificateIssued += msg =>
                Console.WriteLine($"\n✅ {msg}");

            // Employee Registration
            try
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Employee ID: ");
                int empId = int.Parse(Console.ReadLine());

                Console.Write("Enter Department: ");
                string dept = Console.ReadLine();

                Console.Write("Years of Experience: ");
                int exp = int.Parse(Console.ReadLine());

                var employee = new Employee(name, empId, dept, exp);

                Console.WriteLine($"\nRegistered Successfully! ID: {employee.RegistrationId}");

                // Enrollment
                Console.WriteLine("\nAvailable Courses:");
                foreach (var c in courseCatalog.Values)
                    Console.WriteLine($"{c.Id}. {c.Title} ({c.DurationHours} hrs)");

                enrollmentService.Enroll(employee, 1);
                enrollmentService.Enroll(employee, 2);

                notificationService.RaiseCourseCompleted("Courses Completed Successfully!");

                // Feedback
                feedbackService.SubmitFeedback("C# Basics", 5);
                feedbackService.SubmitFeedback("Azure Fundamentals", 4);

                // Tasks
                taskManager.AssignTasks(employee);
                Console.WriteLine("\nTasks Assigned.");
                taskManager.CompleteAllTasks(employee);

                // Async Report
                await feedbackService.GenerateFeedbackReportAsync();
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input. Please enter correct data types.");
            }
        }
    }
}