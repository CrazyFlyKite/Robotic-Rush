using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class Coins : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsLabel;

    private void Start()
    {
        coinsLabel.text = PlayerPrefs.GetInt("Coins").ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            coinsLabel.text = "0";
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int coins = PlayerPrefs.GetInt("Coins") + 1;
            PlayerPrefs.SetInt("Coins", coins);
            coinsLabel.text = PlayerPrefs.GetInt("Coins").ToString();
            FindObjectOfType<AudioManager>().Play("Coin");
            Destroy(gameObject);
        }
    }
}
