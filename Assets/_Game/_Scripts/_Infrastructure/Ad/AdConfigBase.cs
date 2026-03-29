using UnityEngine;

namespace _Game._Scripts._Infrastructure.Ad
{
    public abstract class AdConfigBase : ScriptableObject, IAdConfig
    {
        public abstract AdProviderType ProviderType { get; }
    }
}