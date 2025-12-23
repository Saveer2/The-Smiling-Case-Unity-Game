using UnityEngine;
using System.Collections;

public class GameSceneController : MonoBehaviour
{
    public GameObject liorCharacter;
    public GameObject DialoguePanel;
    public DialogueManager dialogueManager;

    private void Start()
    {
        StartCoroutine(SceneSequence());
    }

    IEnumerator SceneSequence()
    {
        // Wait before character enters
        yield return new WaitForSeconds(2f);

        // Show Lior
        liorCharacter.SetActive(true);
        DialoguePanel.SetActive(true);

        // Start first dialogue
        dialogueManager.StartDialogue();
    }
}
