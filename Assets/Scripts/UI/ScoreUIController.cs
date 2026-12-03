using UnityEngine;
using UnityEngine.UI;

public class ScoreUIController : MonoBehaviour
{
    [SerializeField] private Text ScoreText;
    public float Score;

    private void Start()
    {
        Score = 0;
        ChangeScore();
    }

    private void OnEnable()
    {
        DamageableTarget.OnDeath += ChangeScore;
    }

    private void ChangeScore(float score = 0)
    {
        Score += score;
        ScoreText.text = Score.ToString();
    }

    private void OnDisable()
    {
        DamageableTarget.OnDeath -= ChangeScore;
    }
}
