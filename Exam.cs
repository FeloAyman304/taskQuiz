using System;
using System.Collections.Generic;

namespace QuizExam
{
    public class Exam
    {
        private QuestionList questionList = new QuestionList();

        public void Start()
        {
            Console.Write("How Many Questions? ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Question number {i + 1}:");
                Console.WriteLine(" 1 :True/False ");
                Console.WriteLine("2: Choose One");
                Console.WriteLine("3: Multiple Choice");

                int type = Convert.ToInt32(Console.ReadLine());

                Console.Write("Mark? ");
                int marks = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Question: ");
                string text = Console.ReadLine();

                if (type == 1)
                {
                    Console.Write("Enter Correct Answer (True/False): ");
                    string answer = Console.ReadLine();
                    questionList.AddQuestion(new TrueOrFalse(text, marks, answer));
                }
                else if (type == 2)
                {
                    Console.Write("How many choices? ");
                    int optionCount = Convert.ToInt32(Console.ReadLine());

                    string[] options = new string[optionCount];
                    for (int j = 0; j < optionCount; j++)
                    {
                        Console.Write($"Choice {j + 1}: ");
                        options[j] = Console.ReadLine();
                    }

                    Console.Write("Enter Correct Answer: ");
                    string answer = Console.ReadLine();

                    questionList.AddQuestion(new ChooseOneQuestion(text, marks, options, answer));
                }
                else if (type == 3)
                {
                    Console.Write("How many choices? ");
                    int optionCount = Convert.ToInt32(Console.ReadLine());

                    string[] options = new string[optionCount];
                    for (int j = 0; j < optionCount; j++)
                    {
                        Console.Write($"Choice {j + 1}: ");
                        options[j] = Console.ReadLine();
                    }

                    Console.Write("How many correct answers? ");
                    int correctCount = Convert.ToInt32(Console.ReadLine());

                    var correctAnswers = new List<string>();
                    for (int j = 0; j < correctCount; j++)
                    {
                        Console.Write($"Enter Correct Answer {j + 1}: ");
                        correctAnswers.Add(Console.ReadLine());
                    }

                    questionList.AddQuestion(new MultipleChoiceQuestion(text, marks, options, correctAnswers));
                }
                else
                {
                    Console.WriteLine("Invalid question type.");
                }
            }

            Console.WriteLine("\n--- Exam Started ---");
            int totalScore = 0;

            for (int i = 0; i < questionList.GetQuestions().Count; i++)
            {
                Question question = questionList.GetQuestions()[i];
                question.Display();
                Console.Write("Your answer: ");
                string userAnswer = Console.ReadLine();

                if (question.CheckAnswer(userAnswer))
                {
                    Console.WriteLine("Correct!\n");
                    totalScore += question.Marks;
                }
                else
                {
                    Console.WriteLine($"Wrong! Correct answer(s): {string.Join(", ", question.CorrectAnswers)}\n");
                }
            }

            Console.WriteLine($"Your total score: {totalScore}");
        }
    }
}
