using UnityEngine;

[DisallowMultipleComponent]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _PauseMenu;
    public static bool isPaused;

    private void Start()
    {
        ResumeGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        _PauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        _PauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }
}
