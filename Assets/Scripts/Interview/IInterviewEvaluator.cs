using UnityEngine;

// Reviews one interview answer: a score from 0 to 100 and a short feedback.
// onReviewed receives AnswerReview.Failed when the evaluation did not work (the interview then uses the offline evaluator).
public interface IInterviewEvaluator
{
    void Review(MonoBehaviour runner, string question, string answer, System.Action<AnswerReview> onReviewed);
}
