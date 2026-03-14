using System.IO;
using UnityEngine;

namespace SlayClone.Data
{
    public class SaveManager
    {
        private static SaveManager _instance;
        public static SaveManager Instance => _instance ??= new SaveManager();

        private const string SaveFileName = "save.json";
        private string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public SaveData Current { get; private set; }

        private SaveManager() => Load();

        public void Load()
        {
            if (File.Exists(SavePath))
            {
                try
                {
                    string json = File.ReadAllText(SavePath);
                    Current = JsonUtility.FromJson<SaveData>(json);
                }
                catch
                {
                    Debug.LogWarning("[SaveManager] 存档解析失败，创建新存档");
                    Current = new SaveData();
                }
            }
            else
            {
                Current = new SaveData();
            }
        }

        public void Save()
        {
            string json = JsonUtility.ToJson(Current, prettyPrint: true);
            File.WriteAllText(SavePath, json);
        }

        public void StartNewRun(string characterId, int maxHp, int seed)
        {
            // 铁甲战士初始牌组：5x打击、4x防御、1x猛击
            var starterDeck = new System.Collections.Generic.List<CardSaveEntry>();
            for (int i = 0; i < 5; i++) starterDeck.Add(new CardSaveEntry { CardId = "strike" });
            for (int i = 0; i < 4; i++) starterDeck.Add(new CardSaveEntry { CardId = "defend" });
            starterDeck.Add(new CardSaveEntry { CardId = "bash" });

            Current.HasActiveRun = true;
            Current.ActiveRun = new RunData
            {
                CharacterId = characterId,
                MaxHP       = maxHp,
                CurrentHP   = maxHp,
                Seed        = seed,
                Floor       = 0,
                Gold        = 99,
                Deck        = starterDeck
            };
            Save();
        }

        public void EndRun(bool victory)
        {
            Current.HasActiveRun = false;
            Current.Global.TotalRuns++;
            if (victory) Current.Global.TotalVictories++;
            Current.ActiveRun = null;
            Save();
        }

        public void DeleteSave()
        {
            if (File.Exists(SavePath))
                File.Delete(SavePath);
            Current = new SaveData();
        }
    }
}
