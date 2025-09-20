using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class Menu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsLabel;
    [SerializeField] private TextMeshProUGUI gearsLabel;

    private void Start()
    {
        Time.timeScale = 1f;
        coinsLabel.text = PlayerPrefs.GetInt("Coins").ToString();
        coinsLabel.text = PlayerPrefs.GetInt("Gears").ToString();
    }
}
