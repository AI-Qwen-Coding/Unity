using UnityEngine;

/// <summary>
/// Простой скрипт для эмиттера дыма из трубы.
/// Создает частицы дыма с заданными параметрами.
/// </summary>
public class SmokeEmitter : MonoBehaviour
{
    [Header("Настройки эмиттера")]
    [Tooltip("Префаб частицы дыма")]
    public GameObject smokeParticlePrefab;
    
    [Tooltip("Количество частиц в секунду")]
    [Range(0f, 100f)]
    public float emitRate = 20f;
    
    [Tooltip("Начальная скорость выброса дыма вверх")]
    [Range(0f, 10f)]
    public float initialVelocity = 2f;
    
    [Tooltip("Разброс скорости по горизонтали")]
    [Range(0f, 5f)]
    public float horizontalSpread = 0.5f;
    
    [Tooltip("Время жизни частицы")]
    [Range(1f, 10f)]
    public float particleLifetime = 4f;
    
    [Tooltip("Начальный размер частицы")]
    [Range(0.1f, 2f)]
    public float startSize = 0.5f;
    
    [Tooltip("Конечный размер частицы (для расширения дыма)")]
    [Range(0.1f, 5f)]
    public float endSize = 2f;
    
    [Header("Случайность")]
    [Tooltip("Случайный разброс времени жизни")]
    [Range(0f, 1f)]
    public float lifetimeRandomness = 0.2f;
    
    [Tooltip("Случайный разброс размера")]
    [Range(0f, 1f)]
    public float sizeRandomness = 0.3f;

    private float emitTimer = 0f;

    void Update()
    {
        emitTimer += Time.deltaTime;
        
        float emitInterval = 1f / emitRate;
        
        while (emitTimer >= emitInterval)
        {
            emitTimer -= emitInterval;
            EmitSmoke();
        }
    }

    void EmitSmoke()
    {
        if (smokeParticlePrefab == null)
        {
            Debug.LogWarning("Smoke particle prefab not assigned!");
            return;
        }

        // Создаем частицу
        GameObject newParticle = Instantiate(smokeParticlePrefab, transform.position, Quaternion.identity);
        
        // Получаем компоненты
        ParticleData data = newParticle.GetComponent<ParticleData>();
        if (data == null)
        {
            data = newParticle.AddComponent<ParticleData>();
        }
        
        // Настраиваем параметры частицы
        Vector3 velocity = Vector3.up * initialVelocity;
        velocity.x += Random.Range(-horizontalSpread, horizontalSpread);
        velocity.z += Random.Range(-horizontalSpread, horizontalSpread);
        
        float lifetime = particleLifetime * (1f + Random.Range(-lifetimeRandomness, lifetimeRandomness));
        float startSz = startSize * (1f + Random.Range(-sizeRandomness, sizeRandomness));
        float endSz = endSize * (1f + Random.Range(-sizeRandomness, sizeRandomness));
        
        data.Initialize(velocity, lifetime, startSz, endSz);
    }
}
