using UnityEngine;

/// <summary>
/// Guarda a configuração de "spritesheet" pixel art para um ParticleSystem
/// e permite aplicar automaticamente (via botão no Inspector, veja
/// PixelSpriteParticleSetupEditor) os ajustes corretos para o efeito não
/// ficar borrado: filtragem "Point" na textura, Texture Sheet Animation
/// configurado pela grade de colunas x linhas, e renderização em Billboard
/// sempre de frente pra câmera.
///
/// Fluxo de uso:
/// 1. Crie um GameObject vazio com um ParticleSystem (ex: "Sparks_Fire").
/// 2. Adicione este componente e arraste sua spritesheet (ex: 4x4 quadros
///    de faísca) no campo "Sprite Sheet", ajuste Colunas/Linhas.
/// 3. Clique em "Aplicar Configuração Pixel Art" no Inspector.
/// 4. Repita para fumaça, brasas, etc., e agrupe tudo num prefab com
///    SpellImpactVFX na raiz.
/// </summary>
[RequireComponent(typeof(ParticleSystem))]
[RequireComponent(typeof(ParticleSystemRenderer))]
public class PixelSpriteParticleSetup : MonoBehaviour
{
    [Header("Spritesheet")]
    [Tooltip("Textura com os quadros da animação organizados em grade (ex: faíscas, fumaça)")]
    public Texture2D spriteSheet;
    [Min(1)] public int colunas = 4;
    [Min(1)] public int linhas = 4;

    [Header("Animação")]
    [Tooltip("Quantos ciclos da folha inteira de sprites tocam durante a vida da partícula")]
    [Min(0.01f)] public float ciclos = 1f;
    [Tooltip("Se true, cada partícula nasce em um quadro aleatório (bom para faíscas/brasas variadas). Se false, todas começam no quadro 0 e tocam em sequência (bom para fumaça com animação clara).")]
    public bool quadroInicialAleatorio = true;

    [Header("Visual Pixel Art")]
    [Tooltip("Tamanho da partícula em unidades do mundo — combine com os 'Pixels Per Unit' usados no resto do jogo")]
    public float tamanhoParticula = 0.5f;
    [Tooltip("Deixe vazio para usar 'Sprites/Default'. Em projetos URP, use um shader tipo 'Universal Render Pipeline/2D/Sprite-Unlit-Default'")]
    public Shader shaderParticula;
}