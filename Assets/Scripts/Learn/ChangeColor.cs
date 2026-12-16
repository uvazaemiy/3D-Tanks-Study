using UnityEngine;
using System.Collections;

public class ChangeColor : MonoBehaviour
{
    // Новий колір, на який потрібно змінити
    [SerializeField] private Color _newColor;
    [SerializeField] private float _time; // Час переходу
    private Renderer _objRenderer; // Renderer об'єкта
    [SerializeField] private Color _currentColor;
    
    private Color startColor;
    private IEnumerator FadeToColorRoutine;

    private void Start()
    {
        // Отримання компонента Renderer з об'єкта
        _objRenderer = GetComponent<Renderer>();
        
        startColor = _objRenderer.material.color; // Отримання початкового кольору
        
        FadeToColorRoutine = FadeToColor(_newColor, _time);
        
        // Запуск корутини для зміни кольору
        StartCoroutine(FadeToColorRoutine);
    }

    private IEnumerator FadeToColor(Color targetColor, float duration)
    {
        float elapsedTime = 0f; // Таймер для відстеження часу, що пройшов

        // Цикл для плавного переходу до нового кольору
        while (elapsedTime < duration)
        {
            // Лерповий перехід від стартового кольору до цільового кольору
            _objRenderer.material.color = Color.Lerp(startColor, targetColor, elapsedTime / duration);

            elapsedTime += Time.deltaTime; // Збільшення часу, що пройшов

            yield return null; // Очікування наступного кадру
        }
        
        elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            // Лерповий перехід від цільового кольору до стартового
            _objRenderer.material.color = Color.Lerp(targetColor, startColor, elapsedTime / duration);

            elapsedTime += Time.deltaTime; // Збільшення часу, що пройшов

            yield return null; // Очікування наступного кадру
        }

        FadeToColorRoutine = FadeToColor(_newColor, _time);
        StartCoroutine(FadeToColorRoutine);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            StopCoroutine(FadeToColorRoutine);
        
        if (Input.GetKeyDown(KeyCode.V))
            StartCoroutine(FadeToColorRoutine);
        
        _currentColor = _objRenderer.material.color;
    }
}