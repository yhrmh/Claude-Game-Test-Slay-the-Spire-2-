using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlayClone.Data
{
    [Serializable]
    public class EventChoice
    {
        public string Text;
        public EventEffectType Effect;
        public int Value;
    }

    [CreateAssetMenu(menuName = "SlayClone/Event Data", fileName = "NewEvent")]
    public class EventData : ScriptableObject
    {
        public string Title;
        [TextArea(3, 6)]
        public string Description;
        public List<EventChoice> Choices = new();
    }
}
