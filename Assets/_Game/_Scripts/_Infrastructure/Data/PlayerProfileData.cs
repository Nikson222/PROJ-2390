using System;
using _Game._Scripts._Infrastructure.SaveLoad;

namespace _Game._Scripts._Infrastructure.Data
{
    [Serializable]
    public class PlayerProfileData : SaveData
    {
        public readonly int Currency;
        public readonly int MaxScore;
        
        public PlayerProfileData(int currency, int maxScore)
        {
            Currency = currency;
            MaxScore = maxScore;
        }
    }
}