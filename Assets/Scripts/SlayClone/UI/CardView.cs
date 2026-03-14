using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SlayClone.UI
{
    public class CardView : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("UI 引用")]
        public Image Background;
        public Image Artwork;
        public TextMeshProUGUI NameText;
        public TextMeshProUGUI CostText;
        public TextMeshProUGUI DescText;
        public Image RarityBorder;

        public CardInstance CardInstance { get; private set; }

        private RectTransform _rt;
        private Canvas _canvas;

        private Vector3 _basePosLocal;
        private float _baseRotZ;

        private Vector3 _targetPos;
        private float _targetRotZ;
        private Vector3 _targetScale;

        private bool _isSelected;

        private const float HoverLift   = 80f;
        private const float HoverScale  = 1.15f;
        private const float AnimSpeed   = 14f;

        private void Awake()
        {
            _rt          = GetComponent<RectTransform>();
            _canvas      = GetComponent<Canvas>();
            _targetScale = Vector3.one;
        }

        private void Update()
        {
            _rt.localPosition   = Vector3.Lerp(_rt.localPosition, _targetPos, Time.deltaTime * AnimSpeed);
            _rt.localScale      = Vector3.Lerp(_rt.localScale, _targetScale, Time.deltaTime * AnimSpeed);
            var rot             = _rt.localEulerAngles;
            rot.z               = Mathf.LerpAngle(rot.z, _targetRotZ, Time.deltaTime * AnimSpeed);
            _rt.localEulerAngles = rot;
        }

        public void Setup(CardInstance card)
        {
            CardInstance = card;
            RefreshUI();
        }

        public void SetBasePose(Vector3 localPos, float rotZ)
        {
            _basePosLocal = localPos;
            _baseRotZ     = rotZ;
            if (!_isSelected) ReturnToBase();
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            if (selected)
            {
                _targetPos   = _basePosLocal + Vector3.up * HoverLift * 1.5f;
                _targetScale = Vector3.one * HoverScale;
                _targetRotZ  = 0f;
                if (Background) Background.color = new Color(1f, 1f, 0.55f);
                transform.SetAsLastSibling();
            }
            else
            {
                if (Background) Background.color = Color.white;
                ReturnToBase();
            }
        }

        public void ReturnToBase()
        {
            _targetPos   = _basePosLocal;
            _targetScale = Vector3.one;
            _targetRotZ  = _baseRotZ;
            if (_canvas) _canvas.sortingOrder = 0;
        }

        public void PlayOutAnimation()
        {
            _targetPos   = _basePosLocal + Vector3.up * 350f;
            _targetScale = Vector3.zero;
            _targetRotZ  = 0f;
            StartCoroutine(SelfDestruct(0.35f));
        }

        private IEnumerator SelfDestruct(float delay)
        {
            yield return new WaitForSeconds(delay);
            Destroy(gameObject);
        }

        public void OnPointerEnter(PointerEventData _)
        {
            if (_isSelected) return;
            _targetPos   = _basePosLocal + Vector3.up * HoverLift;
            _targetScale = Vector3.one * HoverScale;
            _targetRotZ  = 0f;
            if (_canvas) _canvas.sortingOrder = 10;
            transform.SetAsLastSibling();
        }

        public void OnPointerExit(PointerEventData _)
        {
            if (_isSelected) return;
            ReturnToBase();
        }

        public void OnPointerClick(PointerEventData _)
        {
            HandCardView.Instance?.OnCardClicked(this);
        }

        private void RefreshUI()
        {
            if (CardInstance == null) return;
            var d = CardInstance.Data;
            if (NameText)    NameText.text  = d.CardName;
            if (CostText)    CostText.text  = CardInstance.ActualCost.ToString();
            if (DescText)    DescText.text  = BuildDesc(d);
            if (Artwork && d.Artwork) Artwork.sprite = d.Artwork;
            if (RarityBorder) RarityBorder.color = RarityColor(d.Rarity);
        }

        private static string BuildDesc(CardData d)
        {
            if (!string.IsNullOrEmpty(d.Description)) return d.Description;
            var sb = new System.Text.StringBuilder();
            foreach (var e in d.Effects)
            {
                sb.AppendLine(e.EffectType switch
                {
                    CardEffectType.Damage    => e.Times > 1 ? $"造成 {e.Value}×{e.Times} 伤害" : $"造成 {e.Value} 点伤害",
                    CardEffectType.Block     => $"获得 {e.Value} 点格挡",
                    CardEffectType.ApplyBuff => $"施加 {e.BuffStacks} 层 {e.BuffId}",
                    CardEffectType.DrawCards => $"抽 {e.Value} 张牌",
                    CardEffectType.GainEnergy=> $"获得 {e.Value} 点能量",
                    _                        => string.Empty
                });
            }
            if (d.IsExhaust)  sb.AppendLine("消耗");
            if (d.IsEthereal) sb.AppendLine("虚空");
            return sb.ToString().Trim();
        }

        private static Color RarityColor(CardRarity r) => r switch
        {
            CardRarity.Common   => new Color(0.75f, 0.75f, 0.75f),
            CardRarity.Uncommon => new Color(0.35f, 0.55f, 1f),
            CardRarity.Rare     => new Color(1f, 0.78f, 0.1f),
            CardRarity.Special  => new Color(0.75f, 0.3f, 1f),
            _                   => Color.white
        };
    }
}
