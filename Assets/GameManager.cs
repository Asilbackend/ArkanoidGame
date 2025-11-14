using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int coins = 0;
    public TMP_Text coinText;       // Coin soni
    public TMP_Text plusOneText;    // +1 animatsiya

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateCoinText();
        if (plusOneText != null)
            plusOneText.gameObject.SetActive(false);
    }

    public void AddCoin(int amount)
    {
        coins += amount;
        UpdateCoinText();
        StartCoroutine(ShowPlusOne());
    }

    void UpdateCoinText()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coins;
    }

    IEnumerator ShowPlusOne()
    {
        if (plusOneText == null) {
            yield break;
        }

        // Textni ko‘rsatish va boshlang‘ich holat
        plusOneText.gameObject.SetActive(true);
        plusOneText.color = new Color(1f, 1f, 0f, 1f);   // sariq, opaq
        plusOneText.transform.localScale = Vector3.one;
        Vector3 startPos = plusOneText.transform.localPosition;

        float duration = 0.7f; // animatsiya davomiyligi
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Tepaga ko‘tarilish (10–50 birlik)
            plusOneText.transform.localPosition = startPos + new Vector3(0, t * 50f, 0);

            // Fade out
            Color c = plusOneText.color;
            c.a = Mathf.Lerp(1f, 0f, t);
            plusOneText.color = c;

            // Scale biroz kattalashish
            plusOneText.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.2f, t);

            yield return null;
        }

        // Animatsiya tugadi → textni yashirish
        plusOneText.gameObject.SetActive(false);
        plusOneText.transform.localPosition = startPos;
        plusOneText.transform.localScale = Vector3.one;
    }



}
