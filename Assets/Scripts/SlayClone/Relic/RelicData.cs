using UnityEngine;

namespace SlayClone.Relic
{
    [CreateAssetMenu(menuName = "SlayClone/RelicData", fileName = "NewRelic")]
    public class RelicData : ScriptableObject
    {
        public string RelicId;
        public string RelicName;
        [TextArea(2, 4)]
        public string Description;
        public Sprite Icon;
        public RelicRarity Rarity;
    }
}
