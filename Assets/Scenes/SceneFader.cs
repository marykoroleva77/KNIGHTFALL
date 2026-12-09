using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public Image fadeImage; // Ссылка на черный экран
    public float fadeSpeed = 1.5f; // Скорость затухания

    void Start()
    {
        // При запуске сцены делаем экран прозрачным (светлеет)
        StartCoroutine(FadeIn());
    }

    public void FadeAndLoadScene(string sceneName)
    {
        // Эта функция будет вызываться кнопкой
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeIn()
    {
        // Плавно меняем прозрачность с черного (1) к прозрачному (0)
        float alpha = 1f;
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * fadeSpeed;
            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        // Плавно делаем экран черным (от 0 к 1)
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * fadeSpeed;
            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }

        // Загружаем новую сцену (название сцены передается из кнопки)
        SceneManager.LoadScene(sceneName);
    }
}