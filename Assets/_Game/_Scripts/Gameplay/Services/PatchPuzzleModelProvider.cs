using System;
using CodeBase.Gameplay.PatchPuzzle.Models;

namespace CodeBase.Gameplay.PatchPuzzle.Services
{
    public sealed class PatchPuzzleModelProvider : IPatchPuzzleModelProvider
    {
        private PatchPuzzleModel _model;

        public PatchPuzzleModel Model
        {
            get
            {
                if (_model == null)
                    throw new InvalidOperationException("PatchPuzzleModelProvider: Model is not set.");
                return _model;
            }
        }

        public void SetModel(PatchPuzzleModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            _model = model;
        }
    }
}