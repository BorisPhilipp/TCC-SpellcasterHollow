using UnityEngine;

[CreateAssetMenu(fileName = "NewSpellData", menuName = "Spellcaster Hollow/Spell Data", order = 1)]
public class SpellData : ScriptableObject
{
    [Header("Informações dos Feitiços")]
    public string spellName = "Novo Feitiço";
    [TextArea] public string description = "Descrição do Feitiço. (provavelmente inutil, só pra saber o que faz mesmo.)";
    public Sprite icon;

    [Header("Mecânicas dos Feitiços")]
    public float damage = 10f;
    public float manaCost = 5f;
    public float cooldown = 1f;
    public GameObject visualEffectPrefab; // Prefab para o efeito visual do feitiço
    public float castRange = 20f; // Alcance máximo do feitiço
    public float effectDuration = 0f; // Duração do efeito (para DOTs, buffs, etc.)

    [Header("Projetil especifico (se der para aplicar)")]
    public GameObject projectilePrefab; // Prefab do projétil, se for um feitiço de projétil
    public float projectileSpeed = 20f;
    public float projectileLifetime = 3f;

    // Adicione mais propriedades conforme a necessidade de diferentes tipos de feitiços
}
