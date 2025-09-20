using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject player;

    private void Start()
    {
        PauseMenu.isPaused = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("PlayerPrefs cleared!");
        }
    }

    private void FixedUpdate()
    {
        if (player == null && SceneManager.GetActiveScene().buildIndex != 0)
            StartCoroutine(PlayerDied());
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Application quited!");
    }

    public void GoToScene(int index)
    {
        SceneManager.LoadScene(index);
    }

    private IEnumerator PlayerDied()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
