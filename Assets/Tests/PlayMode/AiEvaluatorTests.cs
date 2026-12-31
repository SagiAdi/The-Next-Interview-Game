using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// The AI interviewer against a small fake server on this computer: the real network code, without a key and without internet.
public class AiEvaluatorTests
{
    private const string Key = "test-key-test-key-test-key";
    private const string GoodReply =
        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"{\\\"feedback\\\":\\\"Good example.\\\",\\\"score\\\":81}\"}]}}]}";

    private FakeServer server;
    private Runner runner;

    [SetUp]
    public void SetUp()
    {
        LogAssert.ignoreFailingMessages = true;
        server = new FakeServer();
        runner = new GameObject("Runner").AddComponent<Runner>();
    }

    [TearDown]
    public void TearDown()
    {
        LogAssert.ignoreFailingMessages = false;
        server.Dispose();
        UnityEngine.Object.Destroy(runner.gameObject);
    }

    [UnityTest]
    public IEnumerator A_good_reply_gives_a_score_and_a_feedback()
    {
        server.Replies.Enqueue((200, GoodReply));
        AnswerReview? review = null;
        NewEvaluator().Review(runner, "Why this job?", "כי אני אוהב לבנות משחקים", r => review = r);
        yield return WaitFor(() => review.HasValue);

        Assert.AreEqual(81, review.Value.Score);
        Assert.AreEqual("Good example.", review.Value.Feedback);
        Assert.IsTrue(review.Value.FromAi);
        Assert.AreEqual("/v1beta/models/" + AiSettings.DefaultModel + ":generateContent", server.LastPath);
        Assert.AreEqual(Key, server.LastKey);
        StringAssert.Contains("כי אני אוהב לבנות משחקים", server.LastBody);
    }

    [UnityTest]
    public IEnumerator A_busy_server_gets_a_second_chance()
    {
        server.Replies.Enqueue((503, "{}"));
        server.Replies.Enqueue((200, GoodReply));
        AnswerReview? review = null;
        NewEvaluator().Review(runner, "Why this job?", "I like games", r => review = r);
        yield return WaitFor(() => review.HasValue);

        Assert.AreEqual(81, review.Value.Score);
        Assert.AreEqual(2, server.Requests);
    }

    [UnityTest]
    public IEnumerator A_wrong_key_fails_at_once()
    {
        server.Replies.Enqueue((403, "{}"));
        AnswerReview? review = null;
        NewEvaluator().Review(runner, "Why this job?", "I like games", r => review = r);
        yield return WaitFor(() => review.HasValue);

        Assert.IsTrue(review.Value.IsFailed);
        Assert.AreEqual(1, server.Requests);
    }

    [UnityTest]
    public IEnumerator The_check_tells_if_the_key_works()
    {
        server.Replies.Enqueue((200, "{}"));
        server.Replies.Enqueue((400, "{}"));
        string first = null;
        string second = null;
        yield return runner.StartCoroutine(NewEvaluator().Check(problem => first = problem));
        yield return runner.StartCoroutine(NewEvaluator().Check(problem => second = problem));

        Assert.AreEqual("", first);
        StringAssert.Contains("key", second);
    }

    private AiEvaluator NewEvaluator()
    {
        return new AiEvaluator(new AiSettings(Key, AiSettings.DefaultModel), server.Url);
    }

    private static IEnumerator WaitFor(Func<bool> done)
    {
        float limit = Time.realtimeSinceStartup + 20f;
        while (!done() && Time.realtimeSinceStartup < limit)
        {
            yield return null;
        }

        Assert.IsTrue(done(), "No reply.");
    }

    private class Runner : MonoBehaviour
    {
    }

    // Answers every request with the next reply of the queue, and remembers the last request.
    private sealed class FakeServer : IDisposable
    {
        private readonly HttpListener listener = new HttpListener();

        public FakeServer()
        {
            var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            Url = "http://localhost:" + ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();

            listener.Prefixes.Add(Url + "/");
            listener.Start();
            new Thread(Serve) { IsBackground = true }.Start();
        }

        public Queue<(int Code, string Body)> Replies { get; } = new Queue<(int Code, string Body)>();

        public string Url { get; }

        public int Requests { get; private set; }

        public string LastPath { get; private set; }

        public string LastKey { get; private set; }

        public string LastBody { get; private set; }

        public void Dispose()
        {
            listener.Close();
        }

        private void Serve()
        {
            try
            {
                while (true)
                {
                    HttpListenerContext context = listener.GetContext();
                    LastPath = context.Request.Url.AbsolutePath;
                    LastKey = context.Request.Headers["x-goog-api-key"];
                    using (var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8))
                    {
                        LastBody = reader.ReadToEnd();
                    }

                    Requests++;
                    (int code, string body) = Replies.Dequeue();
                    byte[] bytes = Encoding.UTF8.GetBytes(body);
                    context.Response.StatusCode = code;
                    context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                    context.Response.Close();
                }
            }
            catch (Exception)
            {
                // The listener was closed at the end of the test.
            }
        }
    }
}
