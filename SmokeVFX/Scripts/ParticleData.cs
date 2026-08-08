using UnityEngine;

/// <summary>
/// Компонент для управления поведением отдельной частицы дыма.
/// Обрабатывает движение, масштабирование и затухание.
/// </summary>
public class ParticleData : MonoBehaviour
{
    private Vector3 velocity;
    private float lifetime;
    private float maxLifetime;
    private float startSize;
    private float endSize;
    
    private Renderer particleRenderer;
    private MaterialPropertyBlock propertyBlock;
    
    // Параметры цвета для затухания
    private Color startColor = new Color(0.6f, 0.6f, 0.6f, 0.8f);
    private Color endColor = new Color(0.2f, 0.2f, 0.2f, 0f);

    void Awake()
    {
        particleRenderer = GetComponent<Renderer>();
        if (particleRenderer == null)
        {
            // Если рендерера нет, уничтожаем объект
            Destroy(gameObject);
            return;
        }
        
        propertyBlock = new MaterialPropertyBlock();
    }

    /// <summary>
    /// Инициализация частицы с заданными параметрами
    /// </summary>
    public void Initialize(Vector3 initVelocity, float lifeTime, float startSz, float endSz)
    {
        velocity = initVelocity;
        maxLifetime = lifeTime;
        lifetime = 0f;
        startSize = startSz;
        endSize = endSz;
        
        // Сбрасываем трансформацию
        transform.localScale = Vector3.one * startSize;
        
        // Применяем начальный цвет
        UpdateColor(0f);
    }

    void Update()
    {
        if (maxLifetime <= 0f) return;
        
        lifetime += Time.deltaTime;
        
        if (lifetime >= maxLifetime)
        {
            Destroy(gameObject);
            return;
        }
        
        // Обновляем позицию
        transform.position += velocity * Time.deltaTime;
        
        // Добавляем небольшое случайное движение (турбулентность)
        velocity.x += Random.Range(-0.1f, 0.1f);
        velocity.z += Random.Range(-0.1f, 0.1f);
        velocity.y *= 0.99f; // Небольшое замедление
        
        // Обновляем размер (интерполяция от startSize до endSize)
        float t = lifetime / maxLifetime;
        float currentSize = Mathf.Lerp(startSize, endSize, t);
        transform.localScale = Vector3.one * currentSize;
        
        // Обновляем цвет (затухание)
        UpdateColor(t);
        
        // Вращение для более естественного вида
        transform.Rotate(Vector3.up, 30f * Time.deltaTime);
    }
    
    void UpdateColor(float t)
    {
        Color currentColor = Color.Lerp(startColor, endColor, t);
        propertyBlock.SetColor("_Color", currentColor);
        particleRenderer.SetPropertyBlock(propertyBlock);
    }
}
