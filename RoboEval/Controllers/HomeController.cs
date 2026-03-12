using RoboEval.Data;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace RoboEval.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "RoboEval";

            return View();
        }

        private List<CourseDto> GetAllCoursesStillNeededForMajor(int studentId)
        {
            var dbContext = new DbContext("RoboEvalEntities");

            var majorId = dbContext.Set<Student>()
                .Include(x => x.Transcript.Majors)
                .FirstOrDefault(x => x.StudentId == studentId)
                .Transcript.Majors.FirstOrDefault().MajorId;

            var majorRequirements = dbContext.Set<Course>()
                .Where(x => x.Majors.Any(y => y.MajorId == majorId))
                .ToList();

            var transcriptId = dbContext.Set<Student>()
                .FirstOrDefault(x => x.StudentId == studentId)
                .TranscriptId;

            var coursesTaken = dbContext.Set<CoursesTaken>()
                .Where(x => x.TranscriptId == transcriptId)
                .Select(x => x.CourseId)
                .ToList();

            return majorRequirements
                .Where(x => !coursesTaken.Contains(x.CourseId))
                .Select(x => new CourseDto { CourseId = x.CourseId, Name = x.Name })
                .ToList();
        }
    }
}
