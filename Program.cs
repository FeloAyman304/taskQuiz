using QuizExam;

namespace taskQuiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exam exam = new Exam();
            exam.Start();

            Console.WriteLine("Enter to Exit...");
        }
    }
}
