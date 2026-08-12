using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue Text", menuName = "Dialogue/Criar novo Dialogo")]
public class DialogueText : ScriptableObject
{
    public string speakerName;

    [TextArea(3, 10)]
    public string[] paragraphs;

    [Header("Repetição de Diálogo")]
    [Tooltip("Se marcado, ao tentar conversar novamente depois que o diálogo já terminou, será exibido o texto de 'repeatDialogue'. Se desmarcado, nada será exibido (o painel de diálogo nem abre).")]
    public bool showRepeatDialogue = true;

    [Tooltip("Texto exibido quando o jogador tenta conversar novamente com esse personagem após o diálogo original já ter sido concluído. Ex: '...'")]
    [TextArea(2, 4)]
    public string repeatDialogue = "...";


    [System.NonSerialized] public bool hasBeenCompleted = false;
}