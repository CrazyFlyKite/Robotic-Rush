using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class Gears : MonoBehaviour
{
    private TextMeshProUGUI gearsLabel;

    private void Start()
    {
        gearsLabel = GameObject.FindGameObjectWithTag("GearText").GetComponent<TextMeshProUGUI>();
        gearsLabel.text = PlayerPrefs.GetInt("Gears").ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            gearsLabel.text = "0";
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            int coins = PlayerPrefs.GetInt("Gears") + 1;
            PlayerPrefs.SetInt("Gears", coins);
            gearsLabel.text = PlayerPrefs.GetInt("Gears").ToString();
            FindObjectOfType<AudioManager>().Play("Coin");
            Destroy(gameObject);
        }
    }
}
