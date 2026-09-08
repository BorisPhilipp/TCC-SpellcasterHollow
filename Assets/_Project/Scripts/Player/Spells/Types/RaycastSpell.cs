using UnityEngine;

// Feitiço de raycast instantâneo - atinge o alvo imediatamente
// Exemplo: Raio Laser, Raio Relâmpago, Raio de Luz
public class RaycastSpell : Spell
{
    [Header("Configurações de Raycast")]
    public float maxRange = 100f;
    public LayerMask hitLayers;
    public bool penetratesEnemies = false;
    public int maxPenetrations = 3;
    
    [Header("Efeitos Visuais")]
    public LineRenderer beamPrefab; // prefab do raio visual
    public float beamDuration = 0.1f;
    public float beamWidth = 0.1f;
    public Gradient beamColor;
    
    [Header("Efeitos Especiais")]
    public bool chainLightning = false; // raio salta entre inimigos
    public int maxChainTargets = 3;
    public float chainRange = 10f;
    public float chainDamageMultiplier = 0.7f; // dano reduz a cada salto
    
    [Header("Efeitos Visuais - Particle System (opcional)")]
    public ParticleSystem beamParticlePrefab;
    
    public override void Cast()
    {
        if (!CanCast()) return;
        
        StartCooldown();
        PlayCastEffect();
        
        if (chainLightning)
        {
            CastChainLightning();
        }
        else if (penetratesEnemies)
        {
            CastPenetratingRay();
        }
        else
        {
            CastSingleRay();
        }
    }
    
    // Dispara um único raio
    private void CastSingleRay()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, maxRange, hitLayers))
        {
            // Efeito visual do raio
            DrawBeam(playerCamera.transform.position, hit.point);
            
            // Aplica dano
            EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(baseDamage, damageType);
            }
            
            // Efeito de impacto
            PlayHitEffect(hit.point, Quaternion.LookRotation(hit.normal));
        }
        else
        {
            // Raio não atingiu nada
            Vector3 endPoint = playerCamera.transform.position + playerCamera.transform.forward * maxRange;
            DrawBeam(playerCamera.transform.position, endPoint);
        }
    }
    
    // Dispara um raio que penetra múltiplos inimigos
    private void CastPenetratingRay()
    {
        Vector3 startPoint = playerCamera.transform.position;
        Vector3 direction = playerCamera.transform.forward;
        float remainingRange = maxRange;
        int penetrationCount = 0;
        
        Vector3 lastPoint = startPoint;
        
        while (remainingRange > 0 && penetrationCount < maxPenetrations)
        {
            Ray ray = new Ray(lastPoint, direction);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, remainingRange, hitLayers))
            {
                // Aplica dano
                EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(baseDamage, damageType);
                    penetrationCount++;
                    
                    // Efeito de impacto
                    PlayHitEffect(hit.point, Quaternion.LookRotation(hit.normal));
                }
                else
                {
                    // Atingiu algo que não é inimigo, para o raio
                    DrawBeam(startPoint, hit.point);
                    return;
                }
                
                lastPoint = hit.point + direction * 0.1f; // continua um pouco além
                remainingRange -= hit.distance;
            }
            else
            {
                // Não atingiu mais nada
                break;
            }
        }
        
        // Desenha o raio completo
        Vector3 endPoint = lastPoint + direction * remainingRange;
        DrawBeam(startPoint, endPoint);
    }
    
    // Raio que salta entre inimigos próximos (Chain Lightning)
    private void CastChainLightning()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, maxRange, hitLayers))
        {
            EnemyHealth firstEnemy = hit.collider.GetComponent<EnemyHealth>();
            if (firstEnemy != null)
            {
                Vector3 lastHitPoint = playerCamera.transform.position;
                Transform lastTarget = hit.transform;
                float currentDamage = baseDamage;
                
                for (int i = 0; i < maxChainTargets; i++)
                {
                    // Aplica dano ao alvo atual
                    EnemyHealth currentEnemy = lastTarget.GetComponent<EnemyHealth>();
                    if (currentEnemy != null)
                    {
                        currentEnemy.TakeDamage(currentDamage, damageType);
                        PlayHitEffect(lastTarget.position, Quaternion.identity);
                    }
                    
                    // Desenha raio até o alvo atual
                    DrawBeam(lastHitPoint, lastTarget.position);
                    
                    // Procura próximo alvo
                    Transform nextTarget = FindNearestEnemy(lastTarget.position, lastTarget, chainRange);
                    
                    if (nextTarget == null)
                        break;
                    
                    lastHitPoint = lastTarget.position;
                    lastTarget = nextTarget;
                    currentDamage *= chainDamageMultiplier; // reduz dano
                }
            }
        }
    }
    
    // Encontra o inimigo mais próximo, excluindo o alvo anterior
    private Transform FindNearestEnemy(Vector3 position, Transform exclude, float range)
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(position, range, hitLayers);
        Transform nearest = null;
        float nearestDistance = Mathf.Infinity;
        
        foreach (Collider col in nearbyColliders)
        {
            if (col.transform == exclude || !col.CompareTag("Enemy"))
                continue;
            
            float distance = Vector3.Distance(position, col.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = col.transform;
            }
        }
        
        return nearest;
    }
    
    // Desenha o efeito visual do raio
    private void DrawBeam(Vector3 start, Vector3 end)
    {
        if (beamParticlePrefab != null)
        {
            SpawnParticleBeam(start, end);
        }
        else if (beamPrefab != null)
        {
            LineRenderer beam = Instantiate(beamPrefab);
            beam.positionCount = 2;
            beam.SetPosition(0, start);
            beam.SetPosition(1, end);
            beam.startWidth = beamWidth;
            beam.endWidth = beamWidth;

            if (beamColor != null)
            {
                beam.colorGradient = beamColor;
            }

            Destroy(beam.gameObject, beamDuration);
        }
        else
        {
            Debug.DrawLine(start, end, Color.red, beamDuration);
        }
    }
    
    private void SpawnParticleBeam(Vector3 start, Vector3 end)
    {
        Vector3 direction = (end - start).normalized;
        float distance = Vector3.Distance(start, end);

        ParticleSystem beam = Instantiate(beamParticlePrefab, start, Quaternion.LookRotation(direction));

        var main = beam.main;
        float lifetime = main.startLifetime.constant;
        if (lifetime <= 0f) lifetime = beamDuration;

        main.startSpeed = distance / lifetime; // velocidade calculada para cobrir a distância exata

        beam.Play();

        Destroy(beam.gameObject, lifetime + 0.5f); // margem extra pra não cortar o fade do shader
    }
    
}