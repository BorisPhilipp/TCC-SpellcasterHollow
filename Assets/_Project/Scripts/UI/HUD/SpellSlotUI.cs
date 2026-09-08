using UnityEngine;
using UnityEngine.UI;

// Controla o hotbar de feitiços
public class SpellSlotUI : MonoBehaviour
{
    [Header("Fonte de dados")]
    [SerializeField] private PlayerSpellCaster spellCaster;

    [Header("Highlight único (reposicionado, nunca duplicado)")]
    [SerializeField] private RectTransform highlight;

    [Header("Ícones na MESMA ordem da lista 'Available Spells' do PlayerSpellCaster")]
    [Tooltip("Ordem esperada: Fogo, Gelo, Raio, Vento, Escuridão, Cura")]
    [SerializeField] private RectTransform[] spellIcons;

    [Header("Aparência do Cooldown")]
    [Tooltip("Opacidade do ícone quando o cooldown acabou de começar (1 = totalmente pronto)")]
    [Range(0f, 1f)] public float cooldownMinAlpha = 0.35f;

    private Image[] iconImages;

    private void Awake()
    {
        // Cacheia os componentes Image uma única vez
        iconImages = new Image[spellIcons.Length];
        for (int i = 0; i < spellIcons.Length; i++)
        {
            if (spellIcons[i] != null)
            {
                iconImages[i] = spellIcons[i].GetComponent<Image>();
            }
        }
    }

    private void OnEnable()
    {
        if (spellCaster != null)
        {
            spellCaster.OnCurrentSpellIndexChanged += HandleSpellChanged;
        }
    }

    private void OnDisable()
    {
        if (spellCaster != null)
        {
            spellCaster.OnCurrentSpellIndexChanged -= HandleSpellChanged;
        }
    }

    private void Update()
    {
        if (spellCaster == null) return;

        int count = Mathf.Min(iconImages.Length, spellCaster.availableSpells.Count);
        for (int i = 0; i < count; i++)
        {
            Spell spell = spellCaster.availableSpells[i];
            Image img = iconImages[i];

            if (spell == null || img == null) continue;

            float progress = spell.GetCooldownProgress();
            Color c = img.color;
            c.a = Mathf.Lerp(1f, cooldownMinAlpha, progress);
            img.color = c;
        }
    }

    private void HandleSpellChanged(int index)
    {
        if (highlight == null) return;
        if (spellIcons == null || index < 0 || index >= spellIcons.Length) return;

        RectTransform targetIcon = spellIcons[index];
        if (targetIcon == null) return;

        highlight.position = targetIcon.position;
        highlight.sizeDelta = targetIcon.sizeDelta;

        if (!highlight.gameObject.activeSelf)
        {
            highlight.gameObject.SetActive(true);
        }
    }
}