using System;
using System.Numerics;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchAnchorView
    {
        int PatchId { get; }
        Vector3 WorldPosition { get; }
        Vector2 ScreenPosition { get; }

        event Action<int, Vector2> PointerDown;
        event Action<int, Vector2> Drag;
        event Action<int, Vector2> PointerUp;

        void Setup(int patchId, string labelText);
        void SetLabel(string labelText);

        void SetWorldPosition(Vector3 worldPosition);
        void SetSize(Vector2 size);
        void SetColor(Vector4 rgba);

        void SetAlpha(float alpha);
        void AnimateFade(float targetAlpha, float duration, Action onComplete);
    }
}