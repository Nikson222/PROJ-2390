using System;
using _Game._Scripts._Infrastructure.UI.Base;

namespace CodeBase.Gameplay.PatchPuzzle.Interfaces
{
    public interface IPatchPuzzleGameOverPanel : IPanel
    {
        event Action RestartClicked;
        event Action MenuClicked;
    }
}