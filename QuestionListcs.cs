using System;
using System.Collections.Generic;

namespace QuizExam
{
    public class QuestionList
    {
        private List<Question> questions = new List<Question>();

        public void AddQuestion(Question question)
        {
            questions.Add(question);
        }

        public List<Question> GetQuestions()
        {
            return questions;
        }
    }
}
