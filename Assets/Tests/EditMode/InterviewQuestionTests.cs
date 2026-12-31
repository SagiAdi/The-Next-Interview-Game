using System.Collections.Generic;
using NUnit.Framework;

public class InterviewQuestionBankTests
{
    private const int QuestionsPerTopic = 10;

    private static readonly char[] Separators = { ' ', ',', '.', '?', '!' };

    [Test]
    public void Every_topic_has_ten_questions()
    {
        foreach (InterviewTopic topic in InterviewQuestionBank.Topics)
        {
            Assert.AreEqual(QuestionsPerTopic, InterviewQuestionBank.Of(topic).Count, topic.ToString());
        }
    }

    [Test]
    public void Every_question_has_a_text_and_a_tip()
    {
        foreach (InterviewQuestion question in InterviewQuestionBank.All)
        {
            Assert.IsNotEmpty(question.Text);
            Assert.IsNotEmpty(question.Tip, question.Text);
        }
    }

    [Test]
    public void The_same_question_is_never_in_the_bank_twice()
    {
        var seen = new HashSet<string>();
        foreach (InterviewQuestion question in InterviewQuestionBank.All)
        {
            Assert.IsTrue(seen.Add(question.Text), "Duplicate: " + question.Text);
        }
    }

    // The offline score depends on the key words of the question, so a question with too few or too many is unfair.
    [Test]
    public void Every_question_has_a_fair_number_of_key_words()
    {
        foreach (InterviewQuestion question in InterviewQuestionBank.All)
        {
            Assert.That(KeyWords(question.Text).Count,
                        Is.InRange(InterviewQuestionBank.MinKeyWords, InterviewQuestionBank.MaxKeyWords), question.Text);
        }
    }

    // Every question can be answered with a top score: its key words and enough words of your own.
    [Test]
    public void Every_question_can_get_a_full_score()
    {
        var own = new List<string>();
        for (char letter = 'a'; letter <= 'z'; letter++)
        {
            own.Add(new string(letter, 5));
        }

        foreach (InterviewQuestion question in InterviewQuestionBank.All)
        {
            int result = -1;
            new MockEvaluator().Review(null, question.Text, question.Text + " " + string.Join(" ", own), review => result = review.Score);
            Assert.AreEqual(100, result, question.Text);
        }
    }

    private static HashSet<string> KeyWords(string text)
    {
        var words = new HashSet<string>();
        foreach (string word in text.ToLowerInvariant().Split(Separators, System.StringSplitOptions.RemoveEmptyEntries))
        {
            if (word.Length >= 4)
            {
                words.Add(word);
            }
        }

        return words;
    }
}

public class InterviewDeckTests
{
    [Test]
    public void An_interview_has_three_questions_one_of_each_topic()
    {
        InterviewQuestion[] questions = new InterviewDeck(1).DrawInterview();

        Assert.AreEqual(3, questions.Length);
        for (int i = 0; i < questions.Length; i++)
        {
            Assert.AreEqual(InterviewQuestionBank.Topics[i], questions[i].Topic);
        }
    }

    [Test]
    public void No_question_repeats_before_the_whole_bank_was_asked()
    {
        var deck = new InterviewDeck(5);
        var seen = new HashSet<string>();
        for (int interview = 0; interview < InterviewQuestionBank.All.Count / 3; interview++)
        {
            foreach (InterviewQuestion question in deck.DrawInterview())
            {
                Assert.IsTrue(seen.Add(question.Text), "Asked twice: " + question.Text);
            }
        }

        Assert.AreEqual(InterviewQuestionBank.All.Count, seen.Count);
    }

    [Test]
    public void Two_interviews_in_a_row_never_share_a_question()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var deck = new InterviewDeck(seed);
            InterviewQuestion[] before = deck.DrawInterview();
            for (int i = 0; i < 40; i++)
            {
                InterviewQuestion[] now = deck.DrawInterview();
                for (int topic = 0; topic < now.Length; topic++)
                {
                    Assert.AreNotEqual(before[topic].Text, now[topic].Text, "seed " + seed);
                }

                before = now;
            }
        }
    }

    [Test]
    public void The_same_seed_gives_the_same_interviews_and_another_seed_does_not()
    {
        Assert.AreEqual(TenInterviews(3), TenInterviews(3));
        Assert.AreNotEqual(TenInterviews(3), TenInterviews(4));
    }

    private static string TenInterviews(int seed)
    {
        var deck = new InterviewDeck(seed);
        var texts = new List<string>();
        for (int i = 0; i < 10; i++)
        {
            foreach (InterviewQuestion question in deck.DrawInterview())
            {
                texts.Add(question.Text);
            }
        }

        return string.Join("|", texts);
    }
}
