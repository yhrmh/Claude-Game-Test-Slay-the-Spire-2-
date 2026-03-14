using System.Collections;
using TMPro;
using UnityEngine;

namespace SlayClone.UI
{
    public class DamageNumber : MonoBehaviour
    {
        public TextMeshProUGUI Text;

        public void Play(int amount, Color color)
        {
            if (Text) { Text.text = amount.ToString(); Text.color = color; }
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            var rt      = (RectTransform)transform;
            var start   = rt.anchoredPosition;
            float t     = 0f;
            const float duration = 1.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float p = t / duration;
                rt.anchoredPosition = start + Vector2.up * (120f * p);
                if (Text) { var c = Text.color; c.a = 1f - p; Text.color = c; }
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
