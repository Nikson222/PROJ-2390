using System;

namespace CodeBase.Gameplay.PatchPuzzle.Models
{
    public sealed class GridModel
    {
        private readonly int _width;
        private readonly int _height;

        private readonly bool[,] _blocked;
        private readonly int[,] _occupiedByPatchId;

        public int Width => _width;
        public int Height => _height;

        public GridModel(int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));

            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            _width = width;
            _height = height;

            _blocked = new bool[_width, _height];
            _occupiedByPatchId = new int[_width, _height];
        }

        public void SetBlocked(int x, int y, bool value)
        {
            if (!IsInside(x, y))
                return;

            _blocked[x, y] = value;
        }

        public bool IsInside(int x, int y)
        {
            return x >= 0 && y >= 0 && x < _width && y < _height;
        }

        public bool IsBlocked(int x, int y)
        {
            if (!IsInside(x, y))
                return true;

            return _blocked[x, y];
        }

        public int GetOccupiedByPatchId(int x, int y)
        {
            if (!IsInside(x, y))
                return -1;

            return _occupiedByPatchId[x, y];
        }

        public bool CanPlace(GridRect rect, int patchId)
        {
            if (!rect.IsValid)
                return false;

            for (int y = rect.YMin; y <= rect.YMax; y++)
            {
                for (int x = rect.XMin; x <= rect.XMax; x++)
                {
                    if (!IsInside(x, y))
                        return false;

                    if (_blocked[x, y])
                        return false;

                    int occupied = _occupiedByPatchId[x, y];
                    if (occupied != 0 && occupied != patchId)
                        return false;
                }
            }

            return true;
        }

        public void ClearPatch(int patchId)
        {
            if (patchId <= 0)
                return;

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    if (_occupiedByPatchId[x, y] == patchId)
                        _occupiedByPatchId[x, y] = 0;
                }
            }
        }

        public void Place(GridRect rect, int patchId)
        {
            ClearPatch(patchId);

            for (int y = rect.YMin; y <= rect.YMax; y++)
            {
                for (int x = rect.XMin; x <= rect.XMax; x++)
                {
                    _occupiedByPatchId[x, y] = patchId;
                }
            }
        }

        public bool IsFullyCovered()
        {
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    if (_blocked[x, y])
                        continue;

                    if (_occupiedByPatchId[x, y] == 0)
                        return false;
                }
            }

            return true;
        }
    }
}
