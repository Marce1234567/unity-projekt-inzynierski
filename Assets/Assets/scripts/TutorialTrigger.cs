
using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
public class TutorialTrigger : MonoBehaviour
{
    [Header("UI")]
    public GameObject tutorialPanel;
    public TMP_Text tutorialText;

    [Header("Podpowiedz")]
    [TextArea(2, 4)]
    public string message =
        "Przytrzymaj Left Ctrl + W, aby sie czolgac";

    [Header("Ustawienia")]
    public bool showOnlyOnce = true;

    [Min(0.1f)]
    public float displayDuration = 5f;

    public bool hideOnExit = false;
    public bool hideOnCrawling = true;

    private bool playerInside = false;
    private bool wasShown = false;
    private bool completed = false;

    private Coroutine hideCoroutine;

    private void Awake()
    {
        BoxCollider trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (showOnlyOnce && wasShown)
            return;

        playerInside = true;
        wasShown = true;
        completed = false;

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        if (tutorialText != null)
            tutorialText.text = message;

        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);

        hideCoroutine = StartCoroutine(HideAfterTime());
    }

    private void Update()
    {
        if (!playerInside || completed || !hideOnCrawling)
            return;

        bool crawling =
            Input.GetKey(KeyCode.LeftControl) &&
            (Input.GetKey(KeyCode.W) ||
             Input.GetKey(KeyCode.A) ||
             Input.GetKey(KeyCode.S) ||
             Input.GetKey(KeyCode.D) ||
             Input.GetKey(KeyCode.UpArrow) ||
             Input.GetKey(KeyCode.DownArrow) ||
             Input.GetKey(KeyCode.LeftArrow) ||
             Input.GetKey(KeyCode.RightArrow));

        if (crawling)
        {
            HideTutorial();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;

        if (hideOnExit)
            HideTutorial();
    }

    private IEnumerator HideAfterTime()
    {
        yield return new WaitForSeconds(displayDuration);

        hideCoroutine = null;
        HideTutorial();
    }

    private void HideTutorial()
    {
        completed = true;

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        // Nie ukrywaj podpowiedzi innego triggera
        if (tutorialText != null &&
            tutorialText.text != message)
            return;

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }
}
