using System;
using System.Collections.Generic;
using System.Numerics;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using CodeBase.Gameplay.PatchPuzzle.Models;
using CodeBase.Gameplay.PatchPuzzle.Services;
using _Game._Scripts._Infrastructure.Configs;
using _Game._Scripts._Infrastructure.Services;
using Zenject;

namespace CodeBase.Gameplay.PatchPuzzle.Controllers
{
    public sealed class PatchPuzzleController : IInitializable, IDisposable
    {
        private readonly IPatchPuzzleModelProvider _modelProvider;
        private readonly PatchPlacementService _placementService;
        private readonly IPatchPuzzleViewFactory _viewFactory;
        private readonly IPatchPuzzleLevelGenerator _levelGenerator;
        private readonly IPatchPuzzleRunSettings _runSettings;
        private readonly AudioService _audioService;

        private PatchPuzzleRuntimeRefs _refs;

        private readonly Dictionary<int, IPatchAnchorView> _anchorsByPatchId = new Dictionary<int, IPatchAnchorView>();

        private int _activePatchId;
        private bool _isDragging;

        private PatchPreviewResult _lastPreview;

        private bool _isShuffling;

        private bool _lastPreviewHadRect;
        private bool _lastPreviewWasValid;

        public event Action OnSolved;
        public event Action<bool> ShuffleStateChanged;

        public PatchPuzzleController(
            IPatchPuzzleModelProvider modelProvider,
            PatchPlacementService placementService,
            IPatchPuzzleViewFactory viewFactory,
            IPatchPuzzleLevelGenerator levelGenerator,
            IPatchPuzzleRunSettings runSettings,
            AudioService audioService)
        {
            _modelProvider = modelProvider;
            _placementService = placementService;
            _viewFactory = viewFactory;
            _levelGenerator = levelGenerator;
            _runSettings = runSettings;
            _audioService = audioService;
        }

        public void Initialize()
        {
            BuildNewLevelAndViews();
            Subscribe();

            FadeInViews(0.15f, null);
        }

        public void Dispose()
        {
            Unsubscribe();
            ClearRuntime();
            _viewFactory.Destroy();
        }

        public void Shuffle()
        {
            if (_isShuffling)
                return;

            _audioService.PlaySound(SoundType.PatchShuffleWhoosh);

            _isShuffling = true;
            ShuffleStateChanged?.Invoke(true);

            FadeOutViews(0.15f, () =>
            {
                Unsubscribe();
                ClearRuntime();
                _viewFactory.Destroy();

                BuildNewLevelAndViews();
                Subscribe();

                FadeInViews(0.15f, () =>
                {
                    _isShuffling = false;
                    ShuffleStateChanged?.Invoke(false);
                });
            });
        }

        private void BuildNewLevelAndViews()
        {
            int size = _runSettings.GridSize;

            PatchPuzzleGeneratedLevel level = _levelGenerator.Generate(size);
            PatchPuzzleModel model = new PatchPuzzleModel(level);
            _modelProvider.SetModel(model);

            _refs = _viewFactory.Create(_modelProvider.Model.GetAllPatches());
            BuildAnchorMap(_refs.Anchors);

            bool[,] blocked = BuildBlockedMap(_modelProvider.Model.Grid);
            _refs.GridView.Initialize(_modelProvider.Model.Grid.Width, _modelProvider.Model.Grid.Height, blocked);

            ApplyAnchorStyleAndRect();
            RefreshAllAnchorLabels();

            _refs.GridView.SetAlpha(0f);

            for (int i = 0; i < _refs.Anchors.Count; i++)
            {
                IPatchAnchorView a = _refs.Anchors[i];
                if (a != null)
                    a.SetAlpha(0f);
            }
        }

        private void ClearRuntime()
        {
            _anchorsByPatchId.Clear();
            _activePatchId = 0;
            _isDragging = false;
            _lastPreview = new PatchPreviewResult(false, new GridRect(0, 0, 0, 0), false);
            _refs = null;

            _lastPreviewHadRect = false;
            _lastPreviewWasValid = true;
        }

        private void FadeOutViews(float duration, Action onComplete)
        {
            if (_refs == null)
            {
                onComplete?.Invoke();
                return;
            }

            int pending = 1 + (_refs.Anchors != null ? _refs.Anchors.Count : 0);

            void Done()
            {
                pending--;
                if (pending <= 0)
                    onComplete?.Invoke();
            }

            _refs.GridView.AnimateFade(0f, duration, Done);

            IReadOnlyList<IPatchAnchorView> anchors = _refs.Anchors;
            if (anchors == null || anchors.Count == 0)
            {
                Done();
                return;
            }

            for (int i = 0; i < anchors.Count; i++)
            {
                IPatchAnchorView a = anchors[i];
                if (a == null)
                {
                    Done();
                    continue;
                }

                a.AnimateFade(0f, duration, Done);
            }
        }

        private void FadeInViews(float duration, Action onComplete)
        {
            if (_refs == null)
            {
                onComplete?.Invoke();
                return;
            }

            int pending = 1 + (_refs.Anchors != null ? _refs.Anchors.Count : 0);

            void Done()
            {
                pending--;
                if (pending <= 0)
                    onComplete?.Invoke();
            }

            _refs.GridView.AnimateFade(1f, duration, Done);

            IReadOnlyList<IPatchAnchorView> anchors = _refs.Anchors;
            if (anchors == null || anchors.Count == 0)
            {
                Done();
                return;
            }

            for (int i = 0; i < anchors.Count; i++)
            {
                IPatchAnchorView a = anchors[i];
                if (a == null)
                {
                    Done();
                    continue;
                }

                a.AnimateFade(1f, duration, Done);
            }
        }

        private void ApplyAnchorStyleAndRect()
        {
            Vector4 filledColor = _refs.GridView.GetFilledColor();
            IReadOnlyCollection<PatchModel> patches = _modelProvider.Model.GetAllPatches();

            foreach (PatchModel patch in patches)
            {
                if (!_anchorsByPatchId.TryGetValue(patch.PatchId, out IPatchAnchorView anchor))
                    continue;

                CellRectInfo cellInfo = _refs.GridView.GetCellRectInfo(patch.AnchorCell);

                anchor.SetColor(filledColor);
                anchor.SetSize(cellInfo.Size);
                anchor.SetWorldPosition(cellInfo.WorldCenter);
            }
        }

        private void RefreshAllAnchorLabels()
        {
            IReadOnlyCollection<PatchModel> patches = _modelProvider.Model.GetAllPatches();

            foreach (PatchModel patch in patches)
            {
                if (!_anchorsByPatchId.TryGetValue(patch.PatchId, out IPatchAnchorView anchor))
                    continue;

                int used = patch.HasPlacement ? patch.Placement.Width * patch.Placement.Height : 0;
                int remaining = patch.Area - used;
                if (remaining < 0)
                    remaining = 0;

                anchor.SetLabel(remaining.ToString());
            }
        }

        private void RefreshAnchorLabel(int patchId)
        {
            PatchModel patch = _modelProvider.Model.GetPatch(patchId);

            int used = patch.HasPlacement ? patch.Placement.Width * patch.Placement.Height : 0;
            int remaining = patch.Area - used;
            if (remaining < 0)
                remaining = 0;

            if (_anchorsByPatchId.TryGetValue(patchId, out IPatchAnchorView anchor))
                anchor.SetLabel(remaining.ToString());
        }

        private void Subscribe()
        {
            if (_refs == null)
                return;

            IReadOnlyList<IPatchAnchorView> anchors = _refs.Anchors;
            for (int i = 0; i < anchors.Count; i++)
            {
                IPatchAnchorView anchor = anchors[i];
                if (anchor == null)
                    continue;

                anchor.PointerDown += OnPointerDown;
                anchor.Drag += OnDrag;
                anchor.PointerUp += OnPointerUp;
            }
        }

        private void Unsubscribe()
        {
            if (_refs == null)
                return;

            IReadOnlyList<IPatchAnchorView> anchors = _refs.Anchors;
            for (int i = 0; i < anchors.Count; i++)
            {
                IPatchAnchorView anchor = anchors[i];
                if (anchor == null)
                    continue;

                anchor.PointerDown -= OnPointerDown;
                anchor.Drag -= OnDrag;
                anchor.PointerUp -= OnPointerUp;
            }
        }

        private void OnPointerDown(int patchId, Vector2 screenPosition)
        {
            if (_isShuffling)
                return;

            _activePatchId = patchId;
            _isDragging = true;

            _lastPreviewHadRect = false;
            _lastPreviewWasValid = true;

            UpdatePreview(screenPosition);
        }

        private void OnDrag(int patchId, Vector2 screenPosition)
        {
            if (_isShuffling)
                return;

            if (!_isDragging)
                return;

            if (_activePatchId != patchId)
                return;

            UpdatePreview(screenPosition);
        }

        private void OnPointerUp(int patchId, Vector2 screenPosition)
        {
            if (_isShuffling)
                return;

            if (!_isDragging)
                return;

            if (_activePatchId != patchId)
                return;

            _isDragging = false;

            if (!_lastPreview.HasRect || !_lastPreview.Rect.IsValid)
            {
                _refs.GridView.HidePreview();

                PatchModel patch = _modelProvider.Model.GetPatch(_activePatchId);
                if (patch.HasPlacement && patch.Placement.IsValid)
                    RefreshAnchorLabel(_activePatchId);
                else if (_anchorsByPatchId.TryGetValue(_activePatchId, out IPatchAnchorView a))
                    a.SetLabel(patch.Area.ToString());

                _lastPreview = new PatchPreviewResult(false, new GridRect(0, 0, 0, 0), false);
                _activePatchId = 0;
                return;
            }

            int previewArea = _lastPreview.Rect.Width * _lastPreview.Rect.Height;

            if (previewArea <= 1)
            {
                PatchModel patch = _modelProvider.Model.GetPatch(_activePatchId);

                if (patch.HasPlacement && patch.Placement.IsValid)
                {
                    GridRect prevRect = patch.Placement;

                    Vector2 target = GetAnchorScreenPosition(_activePatchId);
                    _refs.GridView.AnimatePreviewCollapse(target, () =>
                    {
                        _refs.GridView.HidePreview();
                        _refs.GridView.ClearPlacement(prevRect);
                    });

                    _modelProvider.Model.Grid.ClearPatch(_activePatchId);
                    patch.SetPlacement(new GridRect(0, 0, 0, 0));

                    if (_anchorsByPatchId.TryGetValue(_activePatchId, out IPatchAnchorView anchor))
                        anchor.SetLabel(patch.Area.ToString());

                    _lastPreview = new PatchPreviewResult(false, new GridRect(0, 0, 0, 0), false);
                    _activePatchId = 0;
                    return;
                }

                _refs.GridView.HidePreview();
                if (_anchorsByPatchId.TryGetValue(_activePatchId, out IPatchAnchorView a2))
                    a2.SetLabel(patch.Area.ToString());

                _lastPreview = new PatchPreviewResult(false, new GridRect(0, 0, 0, 0), false);
                _activePatchId = 0;
                return;
            }

            if (_lastPreview.IsValid)
            {
                PatchCommitResult commit = _placementService.Commit(_activePatchId, _lastPreview.Rect);
                _refs.GridView.HidePreview();

                if (commit.Success)
                {
                    _audioService.PlaySound(SoundType.PatchPlaceSuccess);

                    if (commit.HadPrevious && commit.PreviousRect.IsValid)
                        _refs.GridView.ClearPlacement(commit.PreviousRect);

                    GridPosition anchorCell = _modelProvider.Model.GetPatch(_activePatchId).AnchorCell;
                    _refs.GridView.ApplyPlacement(commit.NewRect, anchorCell);
                    RefreshAnchorLabel(_activePatchId);

                    if (_placementService.IsSolved())
                        OnSolved?.Invoke();
                }

                _activePatchId = 0;
                return;
            }

            PatchModel invalidPatch = _modelProvider.Model.GetPatch(_activePatchId);
            if (invalidPatch.HasPlacement && invalidPatch.Placement.IsValid)
                RefreshAnchorLabel(_activePatchId);
            else if (_anchorsByPatchId.TryGetValue(_activePatchId, out IPatchAnchorView invAnchor))
                invAnchor.SetLabel(invalidPatch.Area.ToString());

            _audioService.PlaySound(SoundType.PatchWhooshInvalid);

            int collapsePatchId = _activePatchId;
            if (_anchorsByPatchId.TryGetValue(collapsePatchId, out IPatchAnchorView collapseAnchor))
                _refs.GridView.AnimatePreviewCollapseToWorld(collapseAnchor.WorldPosition, () => _refs.GridView.HidePreview());
            else
                _refs.GridView.AnimatePreviewCollapse(GetAnchorScreenPosition(collapsePatchId), () => _refs.GridView.HidePreview());

            _lastPreview = new PatchPreviewResult(false, new GridRect(0, 0, 0, 0), false);
            _activePatchId = 0;
        }

        private void UpdatePreview(Vector2 screenPosition)
        {
            if (!_refs.GridView.TryScreenToCell(screenPosition, out GridPosition cell))
            {
                _lastPreview = new PatchPreviewResult(false, new GridRect(0, 0, 0, 0), false);
                _refs.GridView.HidePreview();

                _lastPreviewHadRect = false;
                return;
            }

            PatchPreviewResult preview = _placementService.Preview(_activePatchId, cell);
            _lastPreview = preview;

            GridPosition anchorCell = _modelProvider.Model.GetPatch(_activePatchId).AnchorCell;
            _refs.GridView.ShowPreview(preview.Rect, preview.IsValid, anchorCell);

            bool hasRect = preview.HasRect && preview.Rect.IsValid;

            if (hasRect)
            {
                if (_lastPreviewHadRect)
                {
                    if (_lastPreviewWasValid && !preview.IsValid)
                        _audioService.PlaySound(SoundType.PatchInvalidPreview);
                }
                else
                {
                    if (!preview.IsValid)
                        _audioService.PlaySound(SoundType.PatchInvalidPreview);
                }

                _lastPreviewWasValid = preview.IsValid;
                _lastPreviewHadRect = true;
            }
            else
            {
                _lastPreviewHadRect = false;
                _lastPreviewWasValid = true;
            }

            if (!hasRect)
                return;

            int selectedArea = preview.Rect.Width * preview.Rect.Height;
            if (selectedArea <= 0)
                selectedArea = 1;

            SetAnchorLabelForSelection(_activePatchId, selectedArea);
        }

        private void SetAnchorLabelForSelection(int patchId, int selectedArea)
        {
            if (patchId <= 0)
                return;

            PatchModel patch = _modelProvider.Model.GetPatch(patchId);

            int spent = selectedArea <= 1 ? 0 : selectedArea;

            int textValue = patch.Area - spent;
            if (textValue < 0)
                textValue = 0;

            if (_anchorsByPatchId.TryGetValue(patchId, out IPatchAnchorView anchor))
                anchor.SetLabel(textValue.ToString());
        }

        private void BuildAnchorMap(IReadOnlyList<IPatchAnchorView> anchors)
        {
            _anchorsByPatchId.Clear();

            for (int i = 0; i < anchors.Count; i++)
            {
                IPatchAnchorView anchor = anchors[i];
                if (anchor == null)
                    continue;

                int id = anchor.PatchId;
                if (id <= 0)
                    continue;

                if (_anchorsByPatchId.ContainsKey(id))
                    throw new ArgumentException("Duplicate anchor patch id: " + id);

                _anchorsByPatchId.Add(id, anchor);
            }
        }

        private Vector2 GetAnchorScreenPosition(int patchId)
        {
            if (_anchorsByPatchId.TryGetValue(patchId, out IPatchAnchorView anchor))
                return anchor.ScreenPosition;

            return Vector2.Zero;
        }

        private static bool[,] BuildBlockedMap(GridModel grid)
        {
            int width = grid.Width;
            int height = grid.Height;

            bool[,] map = new bool[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    map[x, y] = grid.IsBlocked(x, y);
                }
            }

            return map;
        }
    }
}
