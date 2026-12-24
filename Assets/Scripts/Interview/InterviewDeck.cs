using System;
using System.Collections.Generic;

// Chooses the questions of every interview: one of each topic, in a random order inside the topic.
// A question does not come back before all the other questions of its topic were asked, so the player gets different
// questions in every interview. It is a plain class and takes a seed, so it can be tested and repeated exactly.
public class InterviewDeck
{
    private readonly Random random;
    private readonly Dictionary<InterviewTopic, Queue<InterviewQuestion>> bags = new Dictionary<InterviewTopic, Queue<InterviewQuestion>>();
    private readonly Dictionary<InterviewTopic, string> lastAsked = new Dictionary<InterviewTopic, string>();

    public InterviewDeck(int seed)
    {
        random = new Random(seed);
    }

    // The questions of the next interview.
    public InterviewQuestion[] DrawInterview()
    {
        IReadOnlyList<InterviewTopic> topics = InterviewQuestionBank.Topics;
        var questions = new InterviewQuestion[topics.Count];
        for (int i = 0; i < topics.Count; i++)
        {
            questions[i] = Draw(topics[i]);
        }

        return questions;
    }

    private InterviewQuestion Draw(InterviewTopic topic)
    {
        if (!bags.TryGetValue(topic, out Queue<InterviewQuestion> bag) || bag.Count == 0)
        {
            bag = Refill(topic);
            bags[topic] = bag;
        }

        InterviewQuestion question = bag.Dequeue();
        lastAsked[topic] = question.Text;
        return question;
    }

    private Queue<InterviewQuestion> Refill(InterviewTopic topic)
    {
        List<InterviewQuestion> questions = InterviewQuestionBank.Of(topic);
        for (int i = questions.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (questions[i], questions[j]) = (questions[j], questions[i]);
        }

        // The last question of the old bag must not be the first one of the new bag.
        if (questions.Count > 1 && lastAsked.TryGetValue(topic, out string last) && questions[0].Text == last)
        {
            int other = random.Next(1, questions.Count);
            (questions[0], questions[other]) = (questions[other], questions[0]);
        }

        return new Queue<InterviewQuestion>(questions);
    }
}
