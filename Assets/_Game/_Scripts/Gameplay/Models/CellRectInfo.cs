using System.Numerics;

namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public readonly struct CellRectInfo
    {
        public readonly Vector3 WorldCenter;
        public readonly Vector2 Size;

        public CellRectInfo(Vector3 worldCenter, Vector2 size)
        {
            WorldCenter = worldCenter;
            Size = size;
        }
    }
}