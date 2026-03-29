using System;
using System.Collections.Generic;
using _Game._Scripts._Infrastructure.MyEditorCustoms;
using _Game._Scripts._Infrastructure.UI.Base;
using UnityEngine;

namespace _Game._Scripts._Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "UIPanelConfig", menuName = "UI/UIPanelConfig")]
    public class UIPanelConfig : ScriptableObject
    {
        [Serializable]
        public class PanelEntry
        {
            public PanelType PanelType;
            public PanelRootRef PanelPrefab;
            [Scene] public string SceneName;
            public bool IsInitiallyOpen;
        }

        public List<PanelEntry> PanelEntries = new List<PanelEntry>();
    }
}
