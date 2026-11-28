using Microsoft.EntityFrameworkCore;

namespace ConsoleApp21
{


    class Program
    {
        static void Main()
        {
            using var db = new AppDbContext();

            Console.WriteLine("===== CREATE =====");
            AddInstructor(db);
            AddCourse(db, 3, 1);
            AddCourse(db, 99, 1);
            AddStudents(db);
            EnrollStudent(db, 3, 1);
            EnrollStudent(db, 3, 1);
            EnrollStudent(db, 3, 4);
            EnrollStudent(db, 99, 1);

            Console.WriteLine("\n===== READ =====");
            FindCourse(db, 1, "ASP.NET Core");
            FindCourse(db, 99, "Not A Course");
            FilterCourses(db, 300, 900);
            PrintSubCategories(db, 1);
            PrintTopLevelCategories(db);
            PrintRoster(db, 1);

            Console.WriteLine("\n===== UPDATE =====");
            ChangePrice(db, 1, 350m);
            UpdateProgress(db, 1, 1, 100);
            UpdateProgress(db, 1, 1, 150);
            PublishCourse(db, 4);
            EnrollStudent(db, 3, 4);

            Console.WriteLine("\n===== DELETE =====");
            Unenroll(db, 2, 1);
            DeleteCategoryUnsafe(db, 1);
            DeleteCategorySafe(db, 1);
            DeleteCategorySafe(db, 5);
            DeleteCourse(db, 2);
        }

        static void AddInstructor(AppDbContext db)
        {
            var instructor = new Instructor
            {
                FullName = "Omar Fathy",
                Email = "omar@mail.com",
                Bio = "Full stack developer",
                JoinedAt = DateTime.Now
            };

            db.Instructors.Add(instructor);
            db.SaveChanges();
            Console.WriteLine($"Instructor added with Id = {instructor.Id}");
        }

        static void AddCourse(AppDbContext db, int instructorId, int categoryId)
        {
            if (!db.Instructors.Any(i => i.Id == instructorId))
            {
                Console.WriteLine($"Instructor {instructorId} does not exist");
                return;
            }

            if (!db.Categories.Any(c => c.Id == categoryId))
            {
                Console.WriteLine($"Category {categoryId} does not exist");
                return;
            }

            var course = new Course
            {
                Title = "SQL Server Essentials",
                Description = "Learn SQL Server",
                Price = 450m,
                Level = CourseLevel.Beginner,
                IsPublished = false,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            db.Courses.Add(course);
            db.SaveChanges();
            Console.WriteLine($"Course added with Id = {course.Id}");
        }

        static void AddStudents(AppDbContext db)
        {
            var students = new List<Student>
        {
            new Student { FullName = "Youssef Hany", Email = "youssef@mail.com", DateOfBirth = new DateTime(2002, 1, 15) },
            new Student { FullName = "Laila Tarek", Email = "laila@mail.com", DateOfBirth = new DateTime(2001, 4, 9) },
            new Student { FullName = "Karim Nabil", Email = "karim@mail.com", DateOfBirth = new DateTime(2000, 12, 25) }
        };

            db.Students.AddRange(students);
            db.SaveChanges();

            foreach (var s in students)
                Console.WriteLine($"Student {s.FullName} added with Id = {s.Id}");
        }

        static void EnrollStudent(AppDbContext db, int studentId, int courseId)
        {
            var student = db.Students.Find(studentId);
            if (student == null)
            {
                Console.WriteLine($"Enrollment refused: student {studentId} not found");
                return;
            }

            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Enrollment refused: course {courseId} not found");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine($"Enrollment refused: course '{course.Title}' is not published");
                return;
            }

            if (db.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId))
            {
                Console.WriteLine($"Enrollment refused: {student.FullName} is already enrolled in '{course.Title}'");
                return;
            }

            db.Enrollments.Add(new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledAt = DateTime.Now,
                Progress = 0,
                Status = EnrollmentStatus.Active
            });
            db.SaveChanges();
            Console.WriteLine($"{student.FullName} enrolled in '{course.Title}'");
        }

        static void FindCourse(AppDbContext db, int id, string title)
        {
            var byId = db.Courses.Find(id);
            if (byId == null)
                Console.WriteLine($"Course with Id {id} not found");
            else
                Console.WriteLine($"Found by Id: {byId.Title}");

            var byTitle = db.Courses.FirstOrDefault(c => c.Title == title);
            if (byTitle == null)
                Console.WriteLine($"Course with title '{title}' not found");
            else
                Console.WriteLine($"Found by title: {byTitle.Title} (Id = {byTitle.Id})");
        }

        static void FilterCourses(AppDbContext db, decimal min, decimal max)
        {
            var courses = db.Courses
                .Where(c => c.Price >= min && c.Price <= max)
                .OrderByDescending(c => c.Price)
                .Select(c => new { c.Title, c.Level, c.Price })
                .ToList();

            Console.WriteLine($"Courses priced between {min} and {max}:");
            foreach (var c in courses)
                Console.WriteLine($"{c.Title} | {c.Level} | {c.Price}");
        }

        static void PrintSubCategories(AppDbContext db, int categoryId)
        {
            var subs = db.Categories.Where(c => c.ParentCategoryId == categoryId).ToList();

            Console.WriteLine($"Sub-categories of category {categoryId}:");
            foreach (var c in subs)
                Console.WriteLine($"- {c.Name}");
        }

        static void PrintTopLevelCategories(AppDbContext db)
        {
            var tops = db.Categories.Where(c => c.ParentCategoryId == null).ToList();

            Console.WriteLine("Top-level categories:");
            foreach (var c in tops)
                Console.WriteLine($"- {c.Name}");
        }

        static void PrintRoster(AppDbContext db, int courseId)
        {
            var studentIds = db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            Console.WriteLine($"Course {courseId} has {studentIds.Count} students:");

            var students = db.Students.Where(s => studentIds.Contains(s.Id)).ToList();
            foreach (var s in students)
                Console.WriteLine($"- {s.FullName}");
        }

        static void ChangePrice(AppDbContext db, int courseId, decimal newPrice)
        {
            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found");
                return;
            }

            course.Price = newPrice;
            db.SaveChanges();
            Console.WriteLine($"Price of '{course.Title}' changed to {newPrice}");
        }

        static void UpdateProgress(AppDbContext db, int studentId, int courseId, int progress)
        {
            if (progress < 0 || progress > 100)
            {
                Console.WriteLine("Progress must be between 0 and 100");
                return;
            }

            var enrollment = db.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found");
                return;
            }

            enrollment.Progress = progress;
            if (progress == 100)
                enrollment.Status = EnrollmentStatus.Completed;

            db.SaveChanges();
            Console.WriteLine($"Progress updated to {progress}, status = {enrollment.Status}");
        }

        static void PublishCourse(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found");
                return;
            }

            course.IsPublished = true;
            course.PublishedAt = DateTime.Now;
            db.SaveChanges();
            Console.WriteLine($"Course '{course.Title}' is now published");
        }

        static void Unenroll(AppDbContext db, int studentId, int courseId)
        {
            var enrollment = db.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found");
                return;
            }

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();
            Console.WriteLine("Student unenrolled");
        }

        static void DeleteCategoryUnsafe(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);
            if (category == null)
            {
                Console.WriteLine($"Category {categoryId} not found");
                return;
            }

            try
            {
                db.Categories.Remove(category);
                db.SaveChanges();
                Console.WriteLine("Category deleted");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Delete failed: " + ex.Message);
                if (ex.InnerException != null)
                    Console.WriteLine("Details: " + ex.InnerException.Message);
                db.ChangeTracker.Clear();
            }
        }

        static void DeleteCategorySafe(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);
            if (category == null)
            {
                Console.WriteLine($"Category {categoryId} not found");
                return;
            }

            if (db.Categories.Any(c => c.ParentCategoryId == categoryId))
            {
                Console.WriteLine($"Cannot delete '{category.Name}' because it still has sub-categories");
                return;
            }

            if (db.Courses.Any(c => c.CategoryId == categoryId))
            {
                Console.WriteLine($"Cannot delete '{category.Name}' because it still has courses");
                return;
            }

            db.Categories.Remove(category);
            db.SaveChanges();
            Console.WriteLine($"Category '{category.Name}' deleted");
        }

        static void DeleteCourse(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found");
                return;
            }

            int before = db.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments before delete: {before}");

            db.Courses.Remove(course);
            db.SaveChanges();

            int after = db.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments after delete: {after}");

        }
    }
}

    

