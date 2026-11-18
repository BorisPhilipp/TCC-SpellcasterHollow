using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI NPCNameText;
    [SerializeField] private TextMeshProUGUI NPCDialogueText;

    // NOVO
    [Header("Distância")]
    [Tooltip("Se o jogador se afastar mais do que isso do item interagido, o diálogo fecha.")]
    [SerializeField] private float maxDistance = 4f;

    private Queue<string> paragraphs = new Queue<string>();

    private string p;

    // NOVO
    private Transform interactionSource;
    private Transform player;

    // NOVO: segundo parâmetro opcional, o objeto que abriu o diálogo
    public void DisplayNextParagraph(DialogueText dialogueText, Transform source = null)
    {
        // NOVO: guarda de onde veio a interação
        if (source != null)
        {
            interactionSource = source;
        }

        // Se tiver falas na fila, avança para a próxima.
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

    // só roda enquanto o painel está ativo
    private void Update()
    {
        if (interactionSource == null) return;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj == null) return;
            player = playerObj.transform;
        }

        float sqrDistance = (player.position - interactionSource.position).sqrMagnitude;
        if (sqrDistance > maxDistance * maxDistance)
        {
            EndConversation();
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
        interactionSource = null; // NOVO

        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }
}