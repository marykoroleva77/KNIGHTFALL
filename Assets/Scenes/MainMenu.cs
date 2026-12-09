using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // Загружает следующую сцену по индексу (сцена с меню должна быть 0, а с уровнем — 1)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        // Кнопка выхода из игры (работает в собранной игре)
        Debug.Log("Игра закрыта!");
        Application.Quit();
    }
}