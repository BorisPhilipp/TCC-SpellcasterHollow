using UnityEngine;
using System.Collections.Generic;

public class SpellCaster : MonoBehaviour
{
    [Header("Spell Casting Settings")]
    public Transform spellSpawnPoint; // Ponto de onde os feitiços serão lançados (o gameObject que ta no Player)
    public float maxMana = 100f;
    public float manaRegenRate = 5f; // Mana por segundo

    private float currentMana;
    private Dictionary<SpellData, float> spellCooldowns = new Dictionary<SpellData, float>();

    void Start()
    {
        currentMana = maxMana;
    }

    void Update()
    {
        // Regenarar mana
        if (currentMana < maxMana)
        {
            currentMana += manaRegenRate * Time.deltaTime;
            currentMana = Mathf.Min(currentMana, maxMana);
        }

        // Atualiza o cooldown
        List<SpellData> spellsToUpdate = new List<SpellData>(spellCooldowns.Keys);
        foreach (SpellData spell in spellsToUpdate)
        {
            if (spellCooldowns[spell] > 0)
            {
                spellCooldowns[spell] -= Time.deltaTime;
            }
        }
    }

    public bool CastSpell(SpellData spell)
    {
        if (spell == null)
        {
            Debug.LogWarning("Tentativa de usar um feitiço vazio (null).");
            return false;
        }

        if (currentMana < spell.manaCost)
        {
            Debug.Log("Não possui mana o suficiente para usar " + spell.spellName);
            return false;
        }

        if (spellCooldowns.ContainsKey(spell) && spellCooldowns[spell] > 0)
        {
            Debug.Log(spell.spellName + " está em cooldown lil bro.");
            return false;
        }

        // Tira mana
        currentMana -= spell.manaCost;

        // Atribui o cooldown
        spellCooldowns[spell] = spell.cooldown;

        // Instanciar o VFX
        if (spell.visualEffectPrefab != null)
        {
            Instantiate(spell.visualEffectPrefab, spellSpawnPoint.position, spellSpawnPoint.rotation);
        }

        // Gerencia os diferentes tipos de feitiços
        if (spell.projectilePrefab != null)
        {
            // Feitiço que é um projétil
            GameObject projectileGO = Instantiate(spell.projectilePrefab, spellSpawnPoint.position, spellSpawnPoint.rotation);
            Projectile projectile = projectileGO.GetComponent<Projectile>();
            if (projectile != null)
            {
                projectile.Initialize(spell.damage, spell.projectileSpeed, spell.projectileLifetime);
            }
            else
            {
                Debug.LogWarning("Falta Prefab do Projétil no Projectile script.");
            }
        }
        else
        {   
            // criar feitiço de hit instantaneo, area de efeito.
            // For now, we'll just log a message. Further implementation needed here.
            Debug.Log("Casting instant spell: " + spell.spellName + ". Implement specific logic here.");
            // Example: Raycast for instant hit
            // RaycastHit hit;
            // if (Physics.Raycast(spellSpawnPoint.position, spellSpawnPoint.forward, out hit, spell.castRange))
            // {
            //     // Apply damage to hit.collider.gameObject
            // }
        }

        Debug.Log("Cast " + spell.spellName + ". Remaining Mana: " + currentMana);
        return true;
    }

    public float GetCurrentMana() { return currentMana; }
    public float GetMaxMana() { return maxMana; }
    public float GetSpellCooldown(SpellData spell)
    {
        if (spellCooldowns.ContainsKey(spell))
        {
            return spellCooldowns[spell];
        }
        return 0f;
    }
}
