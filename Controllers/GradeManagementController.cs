using Microsoft.AspNetCore.Http;
using GradeMngmtAppService;
using GradeMngntModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace GradeMngmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeManagementController : ControllerBase
    {
        private readonly grdManagementBl _appservice;

        public GradeManagementController()
        {
            _appservice = new grdManagementBl();
        }

        [HttpGet]

        public ActionResult<IEnumerable<DModels>> GetAllGradeLogs()
        {
            var gradeLogs = _appservice.getGradeLogs();
            return Ok(gradeLogs);
        }

        [HttpGet("{id:guid}")]

        public ActionResult<DModels> GetGradeLogByID(Guid id)
        {
            var log = _appservice.GetLogByID(id);
            if (log == null)
            {
                return NotFound();
            }
            return Ok(log);

        }

        [HttpPost]

        public IActionResult CreateGradeLog([FromBody] Models.GradeLogViewModel gradeLog)
        {

            double weightWritten, weightProject, weightExam;

            if (gradeLog == null)
            {
                return BadRequest("Account data is required");
            }


            _appservice.grdWeights(gradeLog.weightWritten, gradeLog.weightProject, gradeLog.weightExam);
            double fGrade = _appservice.CalculateFinalGrade(gradeLog.exGrade1 / gradeLog.overEx1, gradeLog.projWork / gradeLog.overProj, gradeLog.seatwork1 / gradeLog.overSeat1, gradeLog.seatwork2 / gradeLog.overSeat2, gradeLog.assignment1 / gradeLog.overAss1, gradeLog.assignment2 / gradeLog.overAss2, gradeLog.quiz1 / gradeLog.overQuiz1, gradeLog.quiz2 / gradeLog.overQuiz2);

            var newGradeLog = new DModels
            {
                logID = Guid.NewGuid(),
                studentFullName = gradeLog.studentFullName,
                subject = gradeLog.subject,
                FinalGrade = fGrade

            };

            _appservice.logGrade(newGradeLog.studentFullName, newGradeLog.subject, newGradeLog.FinalGrade);



            return CreatedAtAction(
                nameof(GetGradeLogByID),
                new { id = newGradeLog.logID }, newGradeLog);
        }

        [HttpPatch("{id:guid}")]
        public IActionResult UpdateGradeLog(Guid id, [FromBody] Models.GradeLogViewModel gradeLog)
        {
            double weightWritten, weightProject, weightExam;

            _appservice.grdWeights(gradeLog.weightWritten, gradeLog.weightProject, gradeLog.weightExam);

            if (gradeLog == null)
            {
                return BadRequest("Grade log data is required.");
            }

            var existingLog = _appservice.GetLogByID(id);

            if (existingLog == null)
            {
                return NotFound();
            }

            var updatedLog = new DModels
            {
                logID = id,
                studentFullName = gradeLog.studentFullName,
                subject = gradeLog.subject,
                FinalGrade = _appservice.CalculateFinalGrade(gradeLog.exGrade1 / gradeLog.overEx1, gradeLog.projWork / gradeLog.overProj, gradeLog.seatwork1 / gradeLog.overSeat1, gradeLog.seatwork2 / gradeLog.overSeat2, gradeLog.assignment1 / gradeLog.overAss1, gradeLog.assignment2 / gradeLog.overAss2, gradeLog.quiz1 / gradeLog.overQuiz1, gradeLog.quiz2 / gradeLog.overQuiz2)
            };  
            

            _appservice.updateLog(id, gradeLog.studentFullName, gradeLog.subject, updatedLog.FinalGrade);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteGradeLog(Guid id)
        {
            var existingLog = _appservice.GetLogByID(id);

            if (existingLog == null)
            {
                return NotFound();
            }

            _appservice.deleteLog(id);

            return NoContent();
        }
    }
}
