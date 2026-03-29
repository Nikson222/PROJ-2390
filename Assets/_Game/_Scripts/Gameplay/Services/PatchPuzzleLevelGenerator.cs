using System;
using System.Collections.Generic;
using CodeBase.Gameplay.PatchPuzzle.Configs;
using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Services
{
    public sealed class PatchPuzzleLevelGenerator : IPatchPuzzleLevelGenerator
    {
        private readonly PatchPuzzleGenerationConfig _config;

        public PatchPuzzleLevelGenerator(PatchPuzzleGenerationConfig config)
        {
            _config = config;
        }

        public PatchPuzzleGeneratedLevel Generate(int size, int? seed = null)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size));

            int width = size;
            int height = size;

            int realSeed = seed.HasValue ? seed.Value : Environment.TickCount;
            Random rng = new Random(realSeed);

            int splitIterations = _config != null ? _config.GetSplitIterations(size) : 24;
            float blockedChance = _config != null ? _config.GetBlockedRectChance(size) : 0.18f;
            int minPatchCount = _config != null ? _config.MinPatchCount : 3;

            List<RectI> rects = new List<RectI>();
            rects.Add(new RectI(0, 0, width, height));

            for (int i = 0; i < splitIterations; i++)
            {
                if (rects.Count == 0)
                    break;

                int index = rng.Next(0, rects.Count);
                RectI r = rects[index];

                if (r.Width == 1 && r.Height == 1)
                    continue;

                bool canSplitVert = r.Width >= 2;
                bool canSplitHor = r.Height >= 2;

                if (!canSplitVert && !canSplitHor)
                    continue;

                bool splitVert;
                if (canSplitVert && canSplitHor)
                    splitVert = rng.Next(0, 2) == 0;
                else
                    splitVert = canSplitVert;

                if (splitVert)
                {
                    int cut = rng.Next(1, r.Width);
                    RectI a = new RectI(r.X, r.Y, cut, r.Height);
                    RectI b = new RectI(r.X + cut, r.Y, r.Width - cut, r.Height);

                    rects[index] = a;
                    rects.Add(b);
                }
                else
                {
                    int cut = rng.Next(1, r.Height);
                    RectI a = new RectI(r.X, r.Y, r.Width, cut);
                    RectI b = new RectI(r.X, r.Y + cut, r.Width, r.Height - cut);

                    rects[index] = a;
                    rects.Add(b);
                }
            }

            List<GridPosition> blockedCells = new List<GridPosition>();
            List<PatchPuzzleGeneratedLevel.PatchData> patches = new List<PatchPuzzleGeneratedLevel.PatchData>();

            List<RectI> candidatePatches = new List<RectI>();
            List<RectI> blockedRects = new List<RectI>();

            for (int i = 0; i < rects.Count; i++)
            {
                RectI r = rects[i];
                int area = r.Width * r.Height;

                if (area <= 1)
                {
                    blockedRects.Add(r);
                    continue;
                }

                bool willBlock = NextChance(rng, blockedChance);
                if (willBlock)
                    blockedRects.Add(r);
                else
                    candidatePatches.Add(r);
            }

            if (candidatePatches.Count < minPatchCount)
            {
                int needed = minPatchCount - candidatePatches.Count;

                for (int i = blockedRects.Count - 1; i >= 0 && needed > 0; i--)
                {
                    RectI r = blockedRects[i];
                    int area = r.Width * r.Height;
                    if (area <= 1)
                        continue;

                    blockedRects.RemoveAt(i);
                    candidatePatches.Add(r);
                    needed--;
                }
            }

            if (candidatePatches.Count == 0)
            {
                candidatePatches.Add(new RectI(0, 0, width, height));
                blockedRects.Clear();
            }

            for (int i = 0; i < blockedRects.Count; i++)
            {
                RectI r = blockedRects[i];

                for (int y = r.Y; y < r.Y + r.Height; y++)
                {
                    for (int x = r.X; x < r.X + r.Width; x++)
                    {
                        blockedCells.Add(new GridPosition(x, y));
                    }
                }
            }

            int patchId = 1;

            for (int i = 0; i < candidatePatches.Count; i++)
            {
                RectI r = candidatePatches[i];
                int area = r.Width * r.Height;

                GridPosition anchor = PickCornerAnchor(r, rng);

                patches.Add(new PatchPuzzleGeneratedLevel.PatchData(patchId, area, anchor));
                patchId++;
            }

            return new PatchPuzzleGeneratedLevel(width, height, blockedCells, patches);
        }

        private static bool NextChance(Random rng, float probability)
        {
            if (probability <= 0f)
                return false;

            if (probability >= 1f)
                return true;

            double v = rng.NextDouble();
            return v < probability;
        }

        private static GridPosition PickCornerAnchor(RectI rect, Random rng)
        {
            int xMin = rect.X;
            int yMin = rect.Y;
            int xMax = rect.X + rect.Width - 1;
            int yMax = rect.Y + rect.Height - 1;

            int corner = rng.Next(0, 4);

            if (corner == 0)
                return new GridPosition(xMin, yMin);

            if (corner == 1)
                return new GridPosition(xMax, yMin);

            if (corner == 2)
                return new GridPosition(xMin, yMax);

            return new GridPosition(xMax, yMax);
        }

        private readonly struct RectI
        {
            public readonly int X;
            public readonly int Y;
            public readonly int Width;
            public readonly int Height;

            public RectI(int x, int y, int width, int height)
            {
                X = x;
                Y = y;
                Width = width;
                Height = height;
            }
        }
    }
}
