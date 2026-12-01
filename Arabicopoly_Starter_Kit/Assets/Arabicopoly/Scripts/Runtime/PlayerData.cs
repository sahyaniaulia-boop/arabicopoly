using System;

namespace Arabicopoly
{
    [Serializable]
    public class PlayerData
    {
        public string playerName;
        public int coins = 500;
        public int xp = 0;
        public int boardPosition = 0;
        public int correctAnswers = 0;
        public int wrongAnswers = 0;

        public PlayerData(string name)
        {
            playerName = name;
        }
    }

    [Serializable]
    public class LocalSaveData
    {
        public int saveVersion = 1;
        public int grade = 7;
        public int activePlayerIndex = 0;
        public PlayerData[] players;
    }
}
