using UnityEngine;
using TMPro;
using System.Collections;

public class Levelfinish : MonoBehaviour
{
    [Header("UI")]
    public GameObject levelCompletePanel;

    [Header("Coins UI")]
    public TMP_Text finishCoinsText;

    [Header("Level Progress")]
    public int currentLevelNumber = 1;

    [Header("Finish Effect")]
    public GameObject finishEffectPrefab;
    public Transform finishEffectPoint;

    [Header("Finish Sound")]
    public AudioClip finishSound;

    [Range(0f, 1f)]
    public float finishSoundVolume = 0.8f;

    [Header("Finish Settings")]
    [Min(0f)]
    public float finishPanelDelay = 1.5f;

    private AudioSource audioSource;
    private bool finished = false;

    private void Start()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.ignoreListenerPause = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        Debug.Log("Gracz dotarl do mety!");

        // Uruchomienie konfetti
        PlayFinishEffect();

        // Odblokowanie kolejnego poziomu
        UnlockNextLevel();

        // Zatrzymanie licznika czasu
        LevelTimer timer =
            FindFirstObjectByType<LevelTimer>();

        if (timer != null)
            timer.StopTimer();

        // Zatrzymanie muzyki
        BackgroundMusic music =
            FindFirstObjectByType<BackgroundMusic>();

        if (music != null)
            music.StopMusic();

        // Zatrzymanie gracza
        PlayerController controller =
            other.GetComponentInParent<PlayerController>();

        if (controller != null)
            controller.isDead = true;

        Rigidbody rb = other.attachedRigidbody;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Odtworzenie dzwieku mety
        PlayFinishSound();

        // Aktualizacja liczby monet
        UpdateFinishCoins();

        // Wyswietlenie panelu z opoznieniem
        StartCoroutine(ShowFinishPanel());
    }

    private IEnumerator ShowFinishPanel()
    {
        yield return new WaitForSecondsRealtime(
            finishPanelDelay
        );

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("Wyswietlono panel ukonczenia poziomu.");
    }

    private void PlayFinishEffect()
    {
        if (finishEffectPrefab == null)
        {
            Debug.LogWarning(
                "Nie przypisano Finish Effect Prefab!"
            );
            return;
        }

        Vector3 effectPosition = transform.position;

        if (finishEffectPoint != null)
            effectPosition = finishEffectPoint.position;

        GameObject effect = Instantiate(
            finishEffectPrefab,
            effectPosition,
            Quaternion.identity
        );

        effect.SetActive(true);

        ParticleSystem[] particles =
            effect.GetComponentsInChildren<ParticleSystem>(true);

        if (particles.Length == 0)
        {
            Debug.LogWarning(
                "Prefab nie posiada Particle System!"
            );
            return;
        }

        foreach (ParticleSystem particle in particles)
        {
            particle.gameObject.SetActive(true);

            var main = particle.main;
            main.useUnscaledTime = true;

            particle.Play(false);
        }

        Debug.Log(
            "Konfetti uruchomione! Pozycja: "
            + effectPosition
        );
    }

    private void PlayFinishSound()
    {
        if (audioSource != null && finishSound != null)
        {
            audioSource.PlayOneShot(
                finishSound,
                finishSoundVolume
            );
        }
    }

    private void UpdateFinishCoins()
    {
        if (finishCoinsText == null)
        {
            Debug.LogWarning(
                "Nie przypisano Finish Coins Text!"
            );
            return;
        }

        if (CoinManager.Instance == null)
        {
            finishCoinsText.text =
                "Zebrane monety: 0 / 0";

            Debug.LogWarning(
                "Nie znaleziono CoinManager!"
            );

            return;
        }

        int collected =
            CoinManager.Instance.GetCollectedCoins();

        int total =
            CoinManager.Instance.GetTotalCoins();

        finishCoinsText.text =
            "Zebrane monety: " +
            collected + " / " + total;
    }

    private void UnlockNextLevel()
    {
        int unlockedLevel =
            PlayerPrefs.GetInt("UnlockedLevel", 1);

        int nextLevel =
            currentLevelNumber + 1;

        if (nextLevel > unlockedLevel)
        {
            PlayerPrefs.SetInt(
                "UnlockedLevel",
                nextLevel
            );

            PlayerPrefs.Save();
        }
    }
}