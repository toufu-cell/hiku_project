using UnityEngine;
using HikuProject.Map;

namespace HikuProject.Gadget
{
    public class AudioDecoy : MonoBehaviour
    {
        [Header("Decoy Properties")]
        public float attractionRadius = 5f;
        public float duration = 10f;
        public Vector3Int gridPosition;
        
        private float remainingTime;
        private bool isActive = true;
        
        [Header("Visual")]
        private SpriteRenderer spriteRenderer;
        public Color activeColor = Color.cyan;
        public Color fadingColor = Color.gray;
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
        }
        
        public void Initialize(Vector3Int position, float decoyDuration)
        {
            gridPosition = position;
            duration = decoyDuration;
            remainingTime = duration;
            isActive = true;
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activeColor;
            }
            
            CreateVisualEffect();
        }
        
        private void Update()
        {
            if (!isActive) return;
            
            remainingTime -= Time.deltaTime;
            
            if (remainingTime <= 0)
            {
                Expire();
            }
            else if (remainingTime <= duration * 0.3f)
            {
                float alpha = remainingTime / (duration * 0.3f);
                if (spriteRenderer != null)
                {
                    Color currentColor = Color.Lerp(fadingColor, activeColor, alpha);
                    currentColor.a = alpha;
                    spriteRenderer.color = currentColor;
                }
            }
        }
        
        private void Expire()
        {
            isActive = false;
            
            if (GadgetManager.Instance != null)
            {
                GadgetManager.Instance.OnGadgetExpired(this);
            }
            
            Destroy(gameObject);
        }
        
        public bool IsActive()
        {
            return isActive && remainingTime > 0;
        }
        
        public float GetRemainingTime()
        {
            return remainingTime;
        }
        
        public float GetAttractionRadius()
        {
            return attractionRadius;
        }
        
        private void CreateVisualEffect()
        {
            GameObject pulseEffect = new GameObject("PulseEffect");
            pulseEffect.transform.SetParent(transform);
            pulseEffect.transform.localPosition = Vector3.zero;
            
            SpriteRenderer pulseRenderer = pulseEffect.AddComponent<SpriteRenderer>();
            pulseRenderer.sprite = CreateCircleSprite();
            pulseRenderer.color = new Color(activeColor.r, activeColor.g, activeColor.b, 0.3f);
            pulseRenderer.sortingOrder = -1;
            
            pulseEffect.transform.localScale = Vector3.one * (attractionRadius * 2f);
        }
        
        private Sprite CreateCircleSprite()
        {
            Texture2D texture = new Texture2D(64, 64);
            Vector2 center = new Vector2(32, 32);
            float radius = 30;
            
            for (int x = 0; x < 64; x++)
            {
                for (int y = 0; y < 64; y++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    if (distance <= radius)
                    {
                        float alpha = 1f - (distance / radius);
                        texture.SetPixel(x, y, new Color(1, 1, 1, alpha * 0.5f));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }
            
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64);
        }
        
        private void OnDrawGizmos()
        {
            if (isActive)
            {
                Gizmos.color = new Color(0, 1, 1, 0.3f);
                Gizmos.DrawWireSphere(transform.position, attractionRadius);
            }
        }
    }
}