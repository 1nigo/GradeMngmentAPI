namespace GradeMngmentAPI.Models
{
    public class GradeLogViewModel
    {
        public string studentFullName { get; set; }
        public string subject { get; set; }

        public double weightWritten { get; set; }

        public double weightProject { get; set; }

        public double weightExam { get; set; }

        public double exGrade1 { get; set; }
        public double assignment1 { get; set; }
        public double assignment2 { get; set; }
        public double projWork { get; set; }
        public double seatwork1 { get; set; }
        public double seatwork2 { get; set; }
        public double quiz1 { get; set; }
        public double quiz2 { get; set; }

        public double overEx1 { get; set; }
        public double overAss1 { get; set; }
        public double overAss2 { get; set; }
        public double overProj { get; set; }
        public double overSeat1 { get; set; }
        public double overSeat2 { get; set; }
        public double overQuiz1 { get; set; }
        public double overQuiz2 { get; set; }
    }
}
