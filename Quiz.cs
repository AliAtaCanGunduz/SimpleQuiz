using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_Project
{
    internal class Quiz
    {
        private int _score;
        private Questions[] _questions;
        public Quiz(Questions[]questions)
        {
            this._questions = questions;
            _score = 0;
            
        }
        public void StartQuiz()
        {
            Console.WriteLine("Welcome to the Quiz!");
            int questionNumber = 1;
            foreach(Questions question in _questions)
            {
                Console.WriteLine($"\nQuestion {questionNumber++}:");
                DisplayQuestion(question);
                int userChoice = GetUserChoice();
                if (question.isCorrectAnswer(userChoice))
                {
                    Console.WriteLine("Correct!");
                    _score++;
                }
                else
                {
                    Console.WriteLine("Incorrect.");
                }
                
            }
            DisplayResults();
        }
        private void DisplayResults()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("           Results           ");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();
            Console.WriteLine($"Your final score is {_score} out of {_questions.Length}.");
            double percentage=(double)_score/_questions.Length;
            if(percentage >= 0.8)
            {
                Console.ForegroundColor=ConsoleColor.Green;
                Console.WriteLine("Excellent work!");
            }
            else if (percentage >= 0.5)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Good job!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Better luck next time.");
            }
            Console.ResetColor();
        }
        private void DisplayQuestion(Questions question)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Question");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();
            Console.WriteLine(question.QuestionText);
            for(int i = 0; i < question.Answers.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("  ");
                Console.Write(i + 1);
                Console.ResetColor();
                Console.WriteLine($". {question.Answers[i]}");
            }

        }
        private int GetUserChoice()
        {
            Console.Write("Your answer (number): ");
            string input = Console.ReadLine();
            int choice = 0;
            while(!int.TryParse(input,out choice)||choice<1||choice >4)
            {
                Console.WriteLine("Invalid choice .Please enter a number between 1 and 4: ");
                input = Console.ReadLine();




            }
            return choice - 1;


        }

    }
}
