using TMPro;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Componente para exibir números de dano flutuantes.
/// Implementa IPoolable para poder ser reaproveitado pelo VFXPoolManager
/// (números de dano aparecem com muita frequência em combate, então poolar
/// evita picos de Instantiate/Destroy).
/// </summary>
[RequireComponent(typeof(TextMeshPro))]
public class DamageNumber : MonoBehaviour, IPoolable
{
    [Header("Animação")]
    public float lifetime = 1f;
    public float floatSpeed = 2f;
    public float fadeSpeed = 1f;
    public Vector3 randomOffset = new Vector3(0.5f, 0.5f, 0.5f);

    private TextMeshPro textMesh;
    private float timer = 0f;
    private Vector3 moveDirection;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
        RollRandomDirection();
    }

    private void RollRandomDirection()
    {
        moveDirection = Vector3.up + new Vector3(
            Random.Range(-randomOffset.x, randomOffset.x),
            Random.Range(0, randomOffset.y),
            Random.Range(-randomOffset.z, randomOffset.z)
        );

        moveDirection.Normalize();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // Move para cima
        transform.position += moveDirection * floatSpeed * Time.deltaTime;

        // Fade out
        if (timer > lifetime * 0.5f)
        {
            Color color = textMesh.color;
            color.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = color;
        }

        // Sempre olha para a câmera
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0);
        }

        // Destrói/despawna após o tempo
        if (timer >= lifetime)
        {
            Despawn();
        }
    }

    /// <summary>
    /// Define o valor de dano e cor
    /// </summary>
    public void SetDamage(float damage, Color color)
    {
        if (textMesh == null)
            textMesh = GetComponent<TextMeshPro>();

        textMesh.text = Mathf.RoundToInt(damage).ToString();
        textMesh.color = color;

        // Tamanho baseado no dano (críticos maiores)
        float scale = Mathf.Lerp(1f, 1.5f, damage / 100f);
        transform.localScale = Vector3.one * scale;
    }

    /// <summary>
    /// Define como dano crítico (maior e animação diferente)
    /// </summary>
    public void SetCritical(float damage, Color color)
    {
        SetDamage(damage, color);
        transform.localScale *= 1.5f;
        textMesh.fontStyle = FontStyles.Bold;
    }

    private void Despawn()
    {
        if (VFXPoolManager.Instance != null)
        {
            VFXPoolManager.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnSpawn()
    {
        timer = 0f;
        RollRandomDirection();
        transform.localScale = Vector3.one;
        if (textMesh != null)
        {
            textMesh.fontStyle = FontStyles.Normal;
        }
    }

    public void OnDespawn()
    {
        timer = 0f;
    }
}