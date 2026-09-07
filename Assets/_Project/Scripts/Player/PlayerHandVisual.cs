using UnityEngine;
using UnityEngine.UI;

// Controla o sprite da mão do jogador em primeira pessoa, reagindo aos
// eventos de cast/canalização do PlayerSpellCaster e a interações bem-
// sucedidas (via InteractionEvents). Não conhece dano, mana, cooldown
// de feitiço específico ou lógica de interação — só troca a imagem.
public class PlayerHandVisual : MonoBehaviour
{
    private enum HandState { Idle, Fired, Spray }

    [Header("Fontes de dados")]
    [SerializeField] private PlayerSpellCaster spellCaster;
    [SerializeField] private InputHandler inputHandler;

    [Header("Sprites")]
    [SerializeField] private Image handImage;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite firedSprite;
    [SerializeField] private Sprite spraySprite;

    [Header("Duração do Fired ao interagir")]
    [Tooltip("Interação não tem cooldown nem botão segurado, então usa uma duração fixa curta em vez da lógica de cast.")]
    [SerializeField] private float interactFiredDuration = 0.15f;

    private HandState currentState = HandState.Idle;
    private bool firedByInteraction = false;
    private float interactFiredTimer = 0f;

    private void OnEnable()
    {
        if (spellCaster != null)
        {
            spellCaster.OnSpellCastPerformed += HandleSpellCastPerformed;
            spellCaster.OnChannelStarted += HandleChannelStarted;
            spellCaster.OnChannelEnded += HandleChannelEnded;
        }

        InteractionEvents.OnInteractionPerformed += HandleInteractionPerformed;

        SetState(HandState.Idle);
    }

    private void OnDisable()
    {
        if (spellCaster != null)
        {
            spellCaster.OnSpellCastPerformed -= HandleSpellCastPerformed;
            spellCaster.OnChannelStarted -= HandleChannelStarted;
            spellCaster.OnChannelEnded -= HandleChannelEnded;
        }

        InteractionEvents.OnInteractionPerformed -= HandleInteractionPerformed;
    }

    private void Update()
    {
        if (currentState != HandState.Fired) return;

        if (firedByInteraction)
        {
            // Interação: duração fixa, sem relação com cooldown de feitiço.
            interactFiredTimer -= Time.deltaTime;
            if (interactFiredTimer <= 0f)
            {
                firedByInteraction = false;
                SetState(HandState.Idle);
            }
            return;
        }

        // Cast de feitiço: mesma regra de antes (botão solto ou cooldown zerado).
        bool buttonReleased = inputHandler == null || !inputHandler.IsAttackHeld;
        Spell current = spellCaster != null ? spellCaster.GetCurrentSpell() : null;
        bool cooldownDone = current == null || current.GetCooldownProgress() <= 0f;

        if (buttonReleased || cooldownDone)
        {
            SetState(HandState.Idle);
        }
    }

    private void HandleSpellCastPerformed()
    {
        firedByInteraction = false;
        SetState(HandState.Fired);
    }

    private void HandleInteractionPerformed()
    {
        firedByInteraction = true;
        interactFiredTimer = interactFiredDuration;
        SetState(HandState.Fired);
    }

    private void HandleChannelStarted()
    {
        firedByInteraction = false;
        SetState(HandState.Spray);
    }

    private void HandleChannelEnded()
    {
        SetState(HandState.Idle);
    }

    private void SetState(HandState newState)
    {
        if (currentState == newState) return;
        currentState = newState;

        if (handImage == null) return;

        switch (newState)
        {
            case HandState.Idle:
                handImage.sprite = idleSprite;
                break;
            case HandState.Fired:
                handImage.sprite = firedSprite;
                break;
            case HandState.Spray:
                handImage.sprite = spraySprite;
                break;
        }
    }
}