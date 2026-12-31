using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

// The AI interviewer: sends the question and the answer to the Gemini API, and gets a score and a short feedback.
// It works only on a computer that has a key file (see AiSettings). Never put the key inside the game:
// anyone can take it out of a web page or an apk.
public class AiEvaluator : IInterviewEvaluator
{
    public const string GeminiServer = "https://generativelanguage.googleapis.com";

    private const int TimeoutSeconds = 12;
    private const int Attempts = 2; // a busy server gets a second chance, a player should not wait for more
    private const float RetrySeconds = 1f;
    private const long TooManyRequests = 429;
    private const long ServerErrors = 500;

    private readonly AiSettings settings;
    private readonly string modelUrl;

    public AiEvaluator(AiSettings settings, string server = GeminiServer)
    {
        this.settings = settings;
        modelUrl = server + "/v1beta/models/" + settings.Model;
    }

    public void Review(MonoBehaviour runner, string question, string answer, System.Action<AnswerReview> onReviewed)
    {
        runner.StartCoroutine(Send(GeminiMessages.BuildRequest(question, answer), onReviewed));
    }

    // Asks the server about the model, without using it. This checks the internet, the key and the name of the model.
    // The answer is an empty text when everything works, and a short reason when it does not.
    public IEnumerator Check(System.Action<string> onChecked)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(modelUrl))
        {
            Prepare(request);
            yield return request.SendWebRequest();
            onChecked(request.result == UnityWebRequest.Result.Success ? "" : Reason(request));
        }
    }

    private IEnumerator Send(string body, System.Action<AnswerReview> onReviewed)
    {
        AnswerReview review = AnswerReview.Failed;
        for (int attempt = 1; attempt <= Attempts; attempt++)
        {
            bool busy;
            using (var request = new UnityWebRequest(modelUrl + ":generateContent", UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                Prepare(request);
                yield return request.SendWebRequest();

                busy = request.responseCode == TooManyRequests || request.responseCode >= ServerErrors;
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning("The AI interviewer did not answer: " + Reason(request));
                }
                else if (!GeminiMessages.TryRead(request.downloadHandler.text, out review))
                {
                    Debug.LogWarning("The AI interviewer sent a reply without a review.");
                }
            }

            if (!busy)
            {
                break;
            }

            if (attempt < Attempts)
            {
                yield return new WaitForSecondsRealtime(RetrySeconds);
            }
        }

        onReviewed(review);
    }

    private void Prepare(UnityWebRequest request)
    {
        request.SetRequestHeader("x-goog-api-key", settings.Key);
        request.timeout = TimeoutSeconds;
    }

    private static string Reason(UnityWebRequest request)
    {
        switch (request.responseCode)
        {
            case 0: return "no internet connection";
            case 400:
            case 401:
            case 403: return "the key does not work (" + request.responseCode + ")";
            case 404: return "there is no such model (404)";
            case TooManyRequests: return "too many requests, wait a minute (429)";
            default: return "server error (" + request.responseCode + ")";
        }
    }
}
