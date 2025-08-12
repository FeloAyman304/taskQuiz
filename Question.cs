using System;
using System.Collections.Generic;

namespace QuizExam
{
    public abstract class Question
    {
        public string Text { get; set; }
        public int Marks { get; set; }
        public List<string> CorrectAnswers { get; set; }

        public Question(string text, int marks, List<string> correctAnswers)
        {
            Text = text;
            Marks = marks;
            CorrectAnswers = correctAnswers;
        }

        public abstract void Display();


        public bool CheckAnswer(string answer)
        {
            answer = answer;

            string[] correct = new string[CorrectAnswers.Count];
            for (int i = 0; i < CorrectAnswers.Count; i++)
                correct[i] = CorrectAnswers[i];

            List<string> userAnswers = new List<string>();
            string currentWord = "";

            for (int i = 0; i <= answer.Length; i++)
            {
                if (i == answer.Length || answer[i] == ',')
                {
                    if (currentWord != "")
                        userAnswers.Add(currentWord);
                    currentWord = "";
                }
                else
                {
                    currentWord += answer[i];
                }
            }

            if (userAnswers.Count != correct.Length)
                return false;

            bool[] used = new bool[correct.Length];
            for (int i = 0; i < userAnswers.Count; i++)
            {
                bool found = false;
                for (int j = 0; j < correct.Length; j++)
                {
                    if (!used[j] && userAnswers[i] == correct[j])
                    {
                        used[j] = true;
                        found = true;
                        break;
                    }
                }
                if (!found)
                    return false;
            }

            return true;
        }


    }

    public class TrueOrFalse : Question
    {
        public TrueOrFalse(string text, int marks, string correctAnswer)
            : base(text, marks, new List<string> { correctAnswer }) { }

        public override void Display()
        {
            Console.WriteLine($"{Text} (True/False)");
        }
    }

    public class ChooseOneQuestion : Question
    {
        public string[] Options { get; set; }

        public ChooseOneQuestion(string text, int marks, string[] options, string correctAnswer)
            : base(text, marks, new List<string> { correctAnswer })
        {
            Options = options;
        }

        public override void Display()
        {
            Console.WriteLine(Text);
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }
    }

    public class MultipleChoiceQuestion : Question
    {
        public string[] Options { get; set; }

        public MultipleChoiceQuestion(string text, int marks, string[] options, List<string> correctAnswers)
            : base(text, marks, correctAnswers)
        {
            Options = options;
        }

        public override void Display()
        {
            Console.WriteLine($"{Text} (Choose {CorrectAnswers.Count} answers)");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }
    }
}
