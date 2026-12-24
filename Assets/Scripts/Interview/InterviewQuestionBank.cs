using System.Collections.Generic;

// What an interview question is about. Every interview asks one question of each topic, like a real interview.
public enum InterviewTopic
{
    AboutYou,
    Motivation,
    Situation,
}

// One interview question, with a short advice about how to answer it in a real interview.
public readonly struct InterviewQuestion
{
    public InterviewQuestion(InterviewTopic topic, string text, string tip)
    {
        Topic = topic;
        Text = text;
        Tip = tip;
    }

    public InterviewTopic Topic { get; }

    public string Text { get; }

    public string Tip { get; }
}

// The interview questions of the game: 30 common questions of real job interviews, 10 for each topic.
// The offline evaluator looks for the key words of the question (words of 4 letters or more), so every question has
// between MinKeyWords and MaxKeyWords of them. This keeps all the questions about equally hard.
public static class InterviewQuestionBank
{
    public const int MinKeyWords = 5;
    public const int MaxKeyWords = 8;

    // The order of the topics in an interview.
    public static readonly IReadOnlyList<InterviewTopic> Topics = new[]
    {
        InterviewTopic.AboutYou, InterviewTopic.Motivation, InterviewTopic.Situation,
    };

    private static readonly InterviewQuestion[] Questions =
    {
        new InterviewQuestion(InterviewTopic.AboutYou, "Tell me about a project you are proud of and what you built.",
            "Say what the goal was, what your own part was, and what came out of it."),
        new InterviewQuestion(InterviewTopic.AboutYou, "Tell me about yourself and what brought you to this field.",
            "Keep it short: who you are, what you did until now, and why you are here."),
        new InterviewQuestion(InterviewTopic.AboutYou, "What is your greatest strength, and how did it help you at work or in your studies?",
            "Choose one strength and prove it with one true example."),
        new InterviewQuestion(InterviewTopic.AboutYou, "What is your biggest weakness, and what are you doing to improve it?",
            "Name a real weakness, and spend most of the answer on what you do about it."),
        new InterviewQuestion(InterviewTopic.AboutYou, "Tell me about an achievement that was important to you and how you reached it.",
            "Describe the steps, and add a number that shows the result."),
        new InterviewQuestion(InterviewTopic.AboutYou, "Which technical skill did you learn recently, and how did you learn it?",
            "Show that you can learn alone: the source, the practice, and what you made with it."),
        new InterviewQuestion(InterviewTopic.AboutYou, "How would your friends or colleagues describe you in a few words?",
            "Give two or three words, and one short story behind them."),
        new InterviewQuestion(InterviewTopic.AboutYou, "What do you do when you need to learn something completely new?",
            "Describe your method step by step, with a recent example."),
        new InterviewQuestion(InterviewTopic.AboutYou, "Tell me about a mistake you made and what you learned from it.",
            "Take responsibility, do not blame others, and say what you do differently today."),
        new InterviewQuestion(InterviewTopic.AboutYou, "Which course or experience prepared you best for this role?",
            "Connect what you learned to something that the job asks for."),

        new InterviewQuestion(InterviewTopic.Motivation, "Why do you want this job, and what do you know about the company?",
            "Read about the company before the interview, and mention one thing that you really like."),
        new InterviewQuestion(InterviewTopic.Motivation, "Where do you see yourself in five years, and how does this job help you get there?",
            "Show ambition that fits the company, not a plan to leave it."),
        new InterviewQuestion(InterviewTopic.Motivation, "Why should we hire you for this position and not another candidate?",
            "Match two of your skills to what the job needs. Do not talk badly about others."),
        new InterviewQuestion(InterviewTopic.Motivation, "What kind of work environment helps you do your best?",
            "Be honest, and explain why it makes your work better."),
        new InterviewQuestion(InterviewTopic.Motivation, "What are you looking for in your next job, and why is it important to you?",
            "Talk about what you want to do and learn, not only about conditions."),
        new InterviewQuestion(InterviewTopic.Motivation, "What would you achieve in your first three months here?",
            "First learn the product and the people, then name one small thing you will finish."),
        new InterviewQuestion(InterviewTopic.Motivation, "What do you like most about this profession, and what do you like less?",
            "Be positive, and show how you deal with the part that you like less."),
        new InterviewQuestion(InterviewTopic.Motivation, "What motivates you to keep working when a task is boring?",
            "Everyone has boring tasks. Say how you finish them well anyway."),
        new InterviewQuestion(InterviewTopic.Motivation, "What are your salary expectations, and how did you decide on them?",
            "Check the market before the interview, and give a range with a reason."),
        new InterviewQuestion(InterviewTopic.Motivation, "Which questions would you like to ask us about the team and the company?",
            "Always prepare two questions. Ask about the work itself, for example how the team tests its product."),

        new InterviewQuestion(InterviewTopic.Situation, "Describe how you handle a difficult problem inside a team.",
            "Tell one true story: the situation, your task, what you did, and the result."),
        new InterviewQuestion(InterviewTopic.Situation, "Tell me about a conflict with a teammate and how you solved it.",
            "Respect the other side, and focus on how you talked and what you agreed on."),
        new InterviewQuestion(InterviewTopic.Situation, "How do you plan your time when you have several deadlines together?",
            "Explain how you decide what comes first, and whom you update."),
        new InterviewQuestion(InterviewTopic.Situation, "Describe a time when you worked under pressure and what helped you.",
            "Say what caused the pressure, what you did, and how it ended."),
        new InterviewQuestion(InterviewTopic.Situation, "How do you react when you receive criticism about your work?",
            "Show that you listen, ask questions, and change something. Give an example."),
        new InterviewQuestion(InterviewTopic.Situation, "What would you do if a project was about to miss its deadline?",
            "Tell people early, cut what is less important, and suggest a new plan."),
        new InterviewQuestion(InterviewTopic.Situation, "Describe a decision you made without having all the information.",
            "Say what you knew, what you assumed, and how you checked yourself later."),
        new InterviewQuestion(InterviewTopic.Situation, "How do you explain a technical idea to a person without a technical background?",
            "Use a simple comparison from daily life, and check that you were understood."),
        new InterviewQuestion(InterviewTopic.Situation, "Tell me about a time you helped another teammate succeed.",
            "Say what the teammate needed, what you did, and what changed."),
        new InterviewQuestion(InterviewTopic.Situation, "What do you do when you disagree with a decision of your manager?",
            "Explain your view with facts, in private, and then support the final decision."),
    };

    public static IReadOnlyList<InterviewQuestion> All => Questions;

    // A new list with all the questions of one topic.
    public static List<InterviewQuestion> Of(InterviewTopic topic)
    {
        var found = new List<InterviewQuestion>();
        foreach (InterviewQuestion question in Questions)
        {
            if (question.Topic == topic)
            {
                found.Add(question);
            }
        }

        return found;
    }
}
