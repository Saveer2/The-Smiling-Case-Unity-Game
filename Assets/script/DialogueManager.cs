using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement; // Needed to load new scenes

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public GameObject continueButton;

    public float buttonDelay = 2f; // Delay before continue button appears
    public string nextSceneName;   // Set this in Inspector

    private int index;

    string[] names =
    {

    };

    string[] lines =
    {
        "Loir : Ig this is my first case in ABC Colony...",
        "Loir : Hmm...",
        "Loir : Let's check this Guy...",
        "Loir : Hmm...",
        "Loir : Ig it's a Mu*de*!!",
        "Loir : As there is a knife and gloves... so, it's 100% a Mu*de*...",
        "Loir : But...",
        "Loir : Why is that d*ad man smiling… even when he is d*ad!!!",
        "Loir : Nevermind...."
    };

    public void StartDialogue()
    {
        index = 0;
        continueButton.SetActive(false);
        ShowLine();
    }

    public void NextLine()
    {
        index++;

        if (index >= lines.Length)
        {
            // Dialogue finished, load next scene
            SceneManager.LoadScene("scene1.1");
            return;
        }

        ShowLine();
    }

    void ShowLine()
    {
        if (index >= lines.Length)
        {
            continueButton.SetActive(false);
            return;
        }
;
        dialogueText.text = lines[index];

        continueButton.SetActive(false);
        StartCoroutine(ShowContinueAfterDelay());
    }

    IEnumerator ShowContinueAfterDelay()
    {
        yield return new WaitForSeconds(buttonDelay);
        continueButton.SetActive(true);
    }
}
