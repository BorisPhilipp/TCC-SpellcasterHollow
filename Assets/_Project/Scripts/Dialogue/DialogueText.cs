using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue Text", menuName = "Dialogue/Criar novo Dialogo")]
public class DialogueText : ScriptableObject
{
    public string speakerName;
    
    [TextArea(3, 10)]
    public string[] paragraphs;
}
