using UnityEngine;

namespace _Game._Scripts._Infrastructure.MonoRefs
{
    public interface IUICanvasRoot
    {
        Canvas UICanvas { get; }
        Transform UICanvasTransform { get; }
    }
}