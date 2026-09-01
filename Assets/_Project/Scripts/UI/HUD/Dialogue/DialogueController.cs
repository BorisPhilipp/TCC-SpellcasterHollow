using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class DialogueController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI NPCNameText;
    [SerializeField] private TextMeshProUGUI NPCDialogueText;
    
    private Queue<string> paragraphs = new Queue<string>();

    private string p;

    public void DisplayNextParagraph(DialogueText dialogueText)
    {
        // Se tiver falars na fila, ela avança para o proximo.
        if (paragraphs.Count > 0)
        {
            p = paragraphs.Dequeue();
            NPCDialogueText.text = p;

            if (paragraphs.Count == 0)
            {
                dialogueText.hasBeenCompleted = true;
            }
            return;
        }

        // Fila vazia + painel ainda aberto: o jogador leu a última fala e está pedindo para fechar
        if (gameObject.activeSelf)
        {
            EndConversation();
            return;
        }

        // Fila vazia + painel fechado: o jogador está tentando iniciar uma conversa nova
        if (dialogueText.hasBeenCompleted)
        {
            if (dialogueText.showRepeatDialogue)
            {
                ShowRepeatDialogue(dialogueText);
            }
            // Se showRepeatDialogue for falso, não abre o painel
            return;
        }

        StartConversation(dialogueText);

        p = paragraphs.Dequeue();
        NPCDialogueText.text = p;

        if (paragraphs.Count == 0)
        {
            dialogueText.hasBeenCompleted = true;
        }
    }

    private void StartConversation(DialogueText dialogueText)
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        NPCNameText.text = dialogueText.speakerName;

        for (int i = 0; i < dialogueText.paragraphs.Length; i++)
        {
            paragraphs.Enqueue(dialogueText.paragraphs[i]);
        }
    }
    
    /// SE o jogador já concluiu o dialogo, aparecerá o dialogo de repetição.
    private void ShowRepeatDialogue(DialogueText dialogueText)
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        NPCNameText.text = dialogueText.speakerName;
        NPCDialogueText.text = dialogueText.repeatDialogue;
    }

    private void EndConversation()
    {
        paragraphs.Clear();

        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }
}