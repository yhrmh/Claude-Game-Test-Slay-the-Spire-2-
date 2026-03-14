using System;
using System.Collections.Generic;

namespace SlayClone.Data
{
    [Serializable]
    public class CardSaveEntry
    {
        public string CardId;
        public bool IsUpgraded;
    }

    [Serializable]
    public class RunData
    {
        public string CharacterId;
        public int CurrentHP;
        public int MaxHP;
        public int Gold;
        public int Floor;
        public int Seed;
        public List<CardSaveEntry> Deck = new();
        public List<string> RelicIds = new();
        public List<string> CompletedNodeIds = new();
        public string CurrentNodeId;
    }

    [Serializable]
    public class GlobalSaveData
    {
        public int TotalRuns;
        public int TotalVictories;
        public List<string> UnlockedCardIds = new();
        public List<string> UnlockedRelicIds = new();
    }

    [Serializable]
    public class SaveData
    {
        public bool HasActiveRun;
        public RunData ActiveRun;
        public GlobalSaveData Global = new();
        public string SaveVersion = "1.0";
    }
}
