namespace Quiz_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Questions[] questions = new Questions[]
            {
                new Questions("What is the capital of Germany",new string[]{ "Paris","Berlin","London","Madrid" },1),
                new Questions("What is 2 + 2?", new string[] { "3", "4", "5" }, 1)


            };
            Quiz quiz = new Quiz(questions);
            quiz.StartQuiz();

        }
    }
}
