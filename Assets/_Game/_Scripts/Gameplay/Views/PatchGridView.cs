using System;
using CodeBase.Gameplay.PatchPuzzle.Interfaces;
using CodeBase.Gameplay.PatchPuzzle.Models;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using NVector2 = System.Numerics.Vector2;
using NVector3 = System.Numerics.Vector3;
using NVector4 = System.Numerics.Vector4;

namespace CodeBase.Gameplay.PatchPuzzle.Views
{
    public sealed class PatchGridView : MonoBehaviour, IPatchGridView
    {
        [SerializeField] private RectTransform _gridRect;
        [SerializeField] private GridLayoutGroup _layout;
        [SerializeField] private Transform _cellsRoot;
        [SerializeField] private Image _cellPrefab;

        [FormerlySerializedAs("_previewImage")]
        [SerializeField] private Image _previewPrefab;

        [SerializeField] private Camera _uiCamera;

        [Header("Sprites")]
        [SerializeField] private Sprite _emptySprite;
        [SerializeField] private Sprite _filledSprite;
        [SerializeField] private Sprite _filledArrowSprite;
        [SerializeField] private Sprite _blockedSprite;

        [Header("Colors (fallback + preview)")]
        [SerializeField] private Color _emptyColor = Color.gray;
        [SerializeField] private Color _blockedColor = Color.black;
        [SerializeField] private Color _filledColor = new Color(1f, 0.8f, 0.2f, 1f);

        [SerializeField] private Color _previewValidColor = new Color(1f, 0.8f, 0.2f, 0.4f);
        [SerializeField] private Color _previewInvalidColor = new Color(1f, 0.2f, 0.2f, 0.4f);

        [SerializeField] private float _collapseDuration = 0.2f;

        private int _width;
        private int _height;

        private Image[] _cells;
        private RectTransform[] _cellRects;
        private Image[] _previews;
        private RectTransform[] _previewRects;

        private bool[,] _blocked;

        private RectTransform _hitRect;

        private bool _initialized;
        private Vector2 _lastAdaptiveSize;

        private readonly Vector3[] _worldCorners = new Vector3[4];

        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            if (_gridRect == null)
                _gridRect = GetComponent<RectTransform>();

            if (_layout == null)
                _layout = GetComponentInChildren<GridLayoutGroup>(true);

            if (_cellsRoot == null)
                _cellsRoot = _layout != null ? _layout.transform : _gridRect;

            _hitRect = _layout != null ? _layout.transform as RectTransform : _gridRect;

            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();

            ResolveUICamera();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (!_initialized)
                return;

            if (_layout == null || _hitRect == null)
                return;

            Vector2 size = _hitRect.rect.size;
            if (Approximately(size, _lastAdaptiveSize))
                return;

            ApplyAdaptiveCellSize();
            ForceLayout();
        }

        public void Initialize(int width, int height, bool[,] blocked)
        {
            _width = width;
            _height = height;
            _blocked = blocked;

            if (_layout != null)
            {
                _layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                _layout.constraintCount = _width;
                _layout.startCorner = GridLayoutGroup.Corner.UpperLeft;
                _layout.startAxis = GridLayoutGroup.Axis.Horizontal;
                _layout.childAlignment = TextAnchor.UpperLeft;
            }

            ApplyAdaptiveCellSize();

            BuildCells();
            ForceLayout();

            ApplyBlockedVisuals();
            HidePreview();

            _initialized = true;
        }

        public void SetAlpha(float alpha)
        {
            if (_canvasGroup == null)
                return;

            _canvasGroup.DOKill(false);
            _canvasGroup.alpha = Mathf.Clamp01(alpha);
        }

        public void AnimateFade(float targetAlpha, float duration, Action onComplete)
        {
            if (_canvasGroup == null)
            {
                onComplete?.Invoke();
                return;
            }

            _canvasGroup.DOKill(false);

            _canvasGroup
                .DOFade(Mathf.Clamp01(targetAlpha), duration)
                .SetEase(Ease.Linear)
                .OnComplete(() => onComplete?.Invoke());
        }

        public bool TryScreenToCell(NVector2 screenPosition, out GridPosition cell)
        {
            cell = new GridPosition(0, 0);

            if (_hitRect == null || _layout == null)
                return false;

            Vector2 screen = new Vector2(screenPosition.X, screenPosition.Y);

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_hitRect, screen, _uiCamera, out Vector2 local))
                return false;

            Rect rect = _hitRect.rect;

            if (!rect.Contains(local))
                return false;

            float xFromLeft = local.x - rect.xMin;
            float yFromTop = rect.yMax - local.y;

            xFromLeft -= _layout.padding.left;
            yFromTop -= _layout.padding.top;

            float stepX = _layout.cellSize.x + _layout.spacing.x;
            float stepY = _layout.cellSize.y + _layout.spacing.y;

            if (stepX <= 0f || stepY <= 0f)
                return false;

            float nx = (xFromLeft - (_layout.cellSize.x * 0.5f)) / stepX;
            float ny = (yFromTop - (_layout.cellSize.y * 0.5f)) / stepY;

            int cx = Mathf.RoundToInt(nx);
            int cy = Mathf.RoundToInt(ny);

            cx = Clamp(cx, 0, _width - 1);
            cy = Clamp(cy, 0, _height - 1);

            cell = new GridPosition(cx, cy);
            return true;
        }

        public void ShowPreview(GridRect rect, bool isValid, GridPosition anchorCell)
        {
            if (_previews == null || _previews.Length == 0)
                return;

            if (!rect.IsValid)
            {
                HidePreview();
                return;
            }

            Color color = isValid ? _previewValidColor : _previewInvalidColor;
            if (color.a >= 1f)
                color.a = 0.5f;

            for (int i = 0; i < _previews.Length; i++)
            {
                Image preview = _previews[i];
                if (preview == null)
                    continue;

                RectTransform pr = _previewRects[i];
                if (pr != null)
                    ResetPreviewRect(pr);

                preview.gameObject.SetActive(false);
            }

            for (int y = rect.YMin; y <= rect.YMax; y++)
            {
                for (int x = rect.XMin; x <= rect.XMax; x++)
                {
                    if (!IsInside(x, y))
                        continue;

                    if (_blocked != null && _blocked[x, y])
                        continue;

                    if (x == anchorCell.X && y == anchorCell.Y)
                        continue;

                    int index = ToIndex(x, y);
                    if (index < 0 || index >= _previews.Length)
                        continue;

                    Image preview = _previews[index];
                    if (preview == null)
                        continue;

                    RectTransform pr = _previewRects[index];
                    if (pr != null)
                        ResetPreviewRect(pr);

                    preview.color = color;
                    preview.gameObject.SetActive(true);
                }
            }
        }

        public void HidePreview()
        {
            if (_previews == null)
                return;

            for (int i = 0; i < _previews.Length; i++)
            {
                Image preview = _previews[i];
                if (preview == null)
                    continue;

                RectTransform pr = _previewRects[i];
                if (pr != null)
                    ResetPreviewRect(pr);

                preview.gameObject.SetActive(false);
            }
        }

        public void ClearPlacement(GridRect rect)
        {
            if (!rect.IsValid)
                return;

            for (int y = rect.YMin; y <= rect.YMax; y++)
            {
                for (int x = rect.XMin; x <= rect.XMax; x++)
                {
                    if (!IsInside(x, y))
                        continue;

                    if (_blocked != null && _blocked[x, y])
                        continue;

                    int index = ToIndex(x, y);
                    if (index < 0 || index >= _cells.Length)
                        continue;

                    ApplyCellVisual(index, CellVisual.Empty);
                }
            }
        }

        public void ApplyPlacement(GridRect rect, GridPosition anchorCell)
        {
            if (!rect.IsValid)
                return;

            for (int y = rect.YMin; y <= rect.YMax; y++)
            {
                for (int x = rect.XMin; x <= rect.XMax; x++)
                {
                    if (!IsInside(x, y))
                        continue;

                    if (_blocked != null && _blocked[x, y])
                        continue;

                    int index = ToIndex(x, y);
                    if (index < 0 || index >= _cells.Length)
                        continue;

                    bool isAnchorCell = x == anchorCell.X && y == anchorCell.Y;
                    ApplyCellVisual(index, isAnchorCell ? CellVisual.FilledArrow : CellVisual.Filled);
                }
            }
        }

        public void AnimatePreviewCollapse(NVector2 screenTarget, Action onComplete)
        {
            if (_previews == null || _previews.Length == 0 || _cellRects == null)
            {
                onComplete?.Invoke();
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            Canvas rootCanvas = canvas != null ? canvas.rootCanvas : null;
            RectTransform parent = rootCanvas != null
                ? rootCanvas.transform as RectTransform
                : transform.root as RectTransform;
            if (parent == null)
            {
                onComplete?.Invoke();
                return;
            }

            ForceLayout();

            GameObject containerGo = new GameObject("PreviewCollapse", typeof(RectTransform));
            RectTransform container = containerGo.GetComponent<RectTransform>();
            container.SetParent(parent, false);

            LayoutElement le = containerGo.AddComponent<LayoutElement>();
            le.ignoreLayout = true;

            container.anchorMin = Vector2.zero;
            container.anchorMax = Vector2.one;
            container.pivot = new Vector2(0.5f, 0.5f);
            container.anchoredPosition = Vector2.zero;
            container.sizeDelta = Vector2.zero;
            container.localScale = Vector3.one;
            container.localRotation = Quaternion.identity;
            container.SetAsFirstSibling();

            Vector2 screenT = new Vector2(screenTarget.X, screenTarget.Y);

            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(container, screenT, _uiCamera, out Vector3 targetWorld))
            {
                Destroy(containerGo);
                onComplete?.Invoke();
                return;
            }

            int activeCount = 0;
            Sequence seq = DOTween.Sequence();

            for (int i = 0; i < _previews.Length; i++)
            {
                Image preview = _previews[i];
                if (preview == null || !preview.gameObject.activeSelf)
                    continue;

                RectTransform cellRt = _cellRects[i];
                if (cellRt == null)
                    continue;

                RectTransform previewRt = preview.rectTransform;
                Vector3 startWorld = previewRt != null ? GetWorldCenter(previewRt) : GetWorldCenter(cellRt);

                GameObject go = new GameObject($"PreviewClone_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.SetActive(false);

                RectTransform rt = go.GetComponent<RectTransform>();
                rt.SetParent(container, false);
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);

                rt.position = startWorld;
                rt.localRotation = Quaternion.identity;
                rt.localScale = Vector3.one;

                Vector2 size = cellRt.rect.size;
                rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
                rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);

                Image img = go.GetComponent<Image>();
                img.raycastTarget = false;
                img.sprite = preview.sprite;
                img.color = preview.color;
                img.material = preview.material;
                img.type = preview.type;
                img.preserveAspect = preview.preserveAspect;
                img.pixelsPerUnitMultiplier = preview.pixelsPerUnitMultiplier;

                go.SetActive(true);

                seq.Join(rt.DOMove(targetWorld, _collapseDuration));
                seq.Join(rt.DOScale(Vector3.zero, _collapseDuration).SetEase(Ease.InBack));

                activeCount++;
            }

            HidePreview();

            if (activeCount == 0)
            {
                Destroy(containerGo);
                onComplete?.Invoke();
                return;
            }

            seq.OnComplete(() =>
            {
                if (containerGo != null)
                    Destroy(containerGo);

                onComplete?.Invoke();
            });
        }

        public void AnimatePreviewCollapseToWorld(NVector3 worldTarget, Action onComplete)
        {
            Vector3 world = new Vector3(worldTarget.X, worldTarget.Y, worldTarget.Z);
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(_uiCamera, world);
            AnimatePreviewCollapse(new NVector2(screen.x, screen.y), onComplete);
        }

        public void AnimateCellsCollapse(GridRect rect, GridPosition anchorCell, NVector3 worldTarget, Action onComplete)
        {
            if (!rect.IsValid || _cellRects == null || _cellPrefab == null)
            {
                onComplete?.Invoke();
                return;
            }

            Canvas.ForceUpdateCanvases();

            Vector3 target = new Vector3(worldTarget.X, worldTarget.Y, worldTarget.Z);

            RectTransform parent = _gridRect != null ? _gridRect : transform as RectTransform;
            if (parent == null)
            {
                onComplete?.Invoke();
                return;
            }

            GameObject containerGo = new GameObject("CellsCollapse", typeof(RectTransform));
            RectTransform container = containerGo.GetComponent<RectTransform>();
            container.SetParent(parent, false);
            container.anchorMin = Vector2.zero;
            container.anchorMax = Vector2.one;
            container.pivot = new Vector2(0.5f, 0.5f);
            container.anchoredPosition = Vector2.zero;
            container.sizeDelta = Vector2.zero;
            container.SetAsLastSibling();

            int activeCount = 0;
            Sequence seq = DOTween.Sequence();

            for (int y = rect.YMin; y <= rect.YMax; y++)
            {
                for (int x = rect.XMin; x <= rect.XMax; x++)
                {
                    if (!IsInside(x, y))
                        continue;

                    if (_blocked != null && _blocked[x, y])
                        continue;

                    int index = ToIndex(x, y);
                    if (index < 0 || index >= _cellRects.Length)
                        continue;

                    RectTransform cellRt = _cellRects[index];
                    if (cellRt == null)
                        continue;

                    bool isAnchor = x == anchorCell.X && y == anchorCell.Y;
                    Sprite sprite = isAnchor
                        ? (_filledArrowSprite != null ? _filledArrowSprite : _filledSprite)
                        : _filledSprite;

                    if (sprite == null)
                        continue;

                    GameObject go = new GameObject($"CellClone_{x}_{y}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    go.SetActive(false);

                    RectTransform rt = go.GetComponent<RectTransform>();
                    rt.SetParent(container, false);

                    Image img = go.GetComponent<Image>();
                    img.raycastTarget = false;
                    img.sprite = sprite;
                    img.color = Color.white;
                    img.type = Image.Type.Sliced;

                    Vector3 startWorld = cellRt.TransformPoint(cellRt.rect.center);
                    rt.position = startWorld;
                    rt.rotation = Quaternion.identity;
                    rt.localScale = Vector3.one;

                    rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellRt.rect.size.x);
                    rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellRt.rect.size.y);

                    go.SetActive(true);

                    seq.Join(rt.DOMove(target, _collapseDuration));
                    seq.Join(rt.DOScale(Vector3.zero, _collapseDuration).SetEase(Ease.InBack));

                    activeCount++;
                }
            }

            if (activeCount == 0)
            {
                Destroy(containerGo);
                onComplete?.Invoke();
                return;
            }

            seq.OnComplete(() =>
            {
                if (containerGo != null)
                    Destroy(containerGo);

                onComplete?.Invoke();
            });
        }

        public CellRectInfo GetCellRectInfo(GridPosition cell)
        {
            if (_cellRects == null || _cellRects.Length == 0)
                return new CellRectInfo(NVector3.Zero, NVector2.Zero);

            if (!IsInside(cell.X, cell.Y))
                return new CellRectInfo(NVector3.Zero, NVector2.Zero);

            RectTransform rt = _cellRects[ToIndex(cell.X, cell.Y)];
            if (rt == null)
                return new CellRectInfo(NVector3.Zero, NVector2.Zero);

            Vector3 worldCenter = rt.TransformPoint(rt.rect.center);
            Vector2 localSize = rt.rect.size;

            return new CellRectInfo(
                new NVector3(worldCenter.x, worldCenter.y, worldCenter.z),
                new NVector2(localSize.x, localSize.y));
        }

        public NVector4 GetFilledColor()
        {
            return new NVector4(_filledColor.r, _filledColor.g, _filledColor.b, _filledColor.a);
        }

        private void ApplyAdaptiveCellSize()
        {
            if (_layout == null || _hitRect == null)
                return;

            if (_width <= 0 || _height <= 0)
                return;

            Vector2 size = _hitRect.rect.size;
            _lastAdaptiveSize = size;

            float availableW = size.x - _layout.padding.left - _layout.padding.right - (_layout.spacing.x * (_width - 1));
            float availableH = size.y - _layout.padding.top - _layout.padding.bottom - (_layout.spacing.y * (_height - 1));

            if (availableW < 1f)
                availableW = 1f;

            if (availableH < 1f)
                availableH = 1f;

            float cellW = availableW / _width;
            float cellH = availableH / _height;

            if (cellW < 1f)
                cellW = 1f;

            if (cellH < 1f)
                cellH = 1f;

            _layout.cellSize = new Vector2(cellW, cellH);
        }

        private void ResolveUICamera()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                if (_uiCamera == null)
                    _uiCamera = Camera.main;

                return;
            }

            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                _uiCamera = null;
                return;
            }

            if (canvas.worldCamera != null)
            {
                _uiCamera = canvas.worldCamera;
                return;
            }

            if (_uiCamera == null)
                _uiCamera = Camera.main;
        }

        private void BuildCells()
        {
            if (_cellsRoot == null || _cellPrefab == null)
                return;

            int total = _width * _height;

            ClearChildren(_cellsRoot);

            _cells = new Image[total];
            _cellRects = new RectTransform[total];
            _previews = new Image[total];
            _previewRects = new RectTransform[total];

            for (int i = 0; i < total; i++)
            {
                Image cell = Instantiate(_cellPrefab, _cellsRoot);
                cell.gameObject.SetActive(true);
                cell.raycastTarget = false;

                RectTransform cellRt = cell.rectTransform;

                _cells[i] = cell;
                _cellRects[i] = cellRt;

                ApplyCellVisual(i, CellVisual.Empty);

                if (_previewPrefab != null)
                {
                    Image preview = Instantiate(_previewPrefab, cellRt);
                    preview.gameObject.SetActive(false);
                    preview.raycastTarget = false;
                    preview.color = new Color(1f, 1f, 1f, 0f);
                    preview.transform.SetAsLastSibling();

                    RectTransform pr = preview.rectTransform;
                    pr.anchorMin = Vector2.zero;
                    pr.anchorMax = Vector2.one;
                    pr.pivot = new Vector2(0.5f, 0.5f);
                    pr.anchoredPosition = Vector2.zero;
                    pr.sizeDelta = Vector2.zero;
                    pr.localScale = Vector3.one;

                    _previews[i] = preview;
                    _previewRects[i] = pr;
                }
            }
        }

        private void ForceLayout()
        {
            Canvas.ForceUpdateCanvases();

            if (_cellsRoot is RectTransform cellsRt)
                LayoutRebuilder.ForceRebuildLayoutImmediate(cellsRt);

            if (_gridRect != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_gridRect);

            if (_hitRect != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_hitRect);

            Canvas.ForceUpdateCanvases();
        }

        private void ApplyBlockedVisuals()
        {
            if (_blocked == null || _cells == null)
                return;

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    if (!_blocked[x, y])
                        continue;

                    int index = ToIndex(x, y);
                    if (index < 0 || index >= _cells.Length)
                        continue;

                    ApplyCellVisual(index, CellVisual.Blocked);
                }
            }
        }

        private enum CellVisual
        {
            Empty,
            Filled,
            FilledArrow,
            Blocked,
        }

        private void ApplyCellVisual(int index, CellVisual visual)
        {
            if (_cells == null || index < 0 || index >= _cells.Length)
                return;

            Image cell = _cells[index];
            if (cell == null)
                return;

            Sprite sprite = null;
            Color fallback = Color.white;

            switch (visual)
            {
                case CellVisual.Empty:
                    sprite = _emptySprite;
                    fallback = _emptyColor;
                    break;

                case CellVisual.Filled:
                    sprite = _filledSprite;
                    fallback = _filledColor;
                    break;

                case CellVisual.FilledArrow:
                    sprite = _filledArrowSprite != null ? _filledArrowSprite : _filledSprite;
                    fallback = _filledColor;
                    break;

                case CellVisual.Blocked:
                    sprite = _blockedSprite;
                    fallback = _blockedColor;
                    break;
            }

            if (sprite != null)
            {
                cell.sprite = sprite;
                cell.color = Color.white;
                cell.type = Image.Type.Sliced;
            }
            else
            {
                cell.sprite = null;
                cell.color = fallback;
            }
        }

        private static void ResetPreviewRect(RectTransform pr)
        {
            pr.DOKill(false);
            pr.localRotation = Quaternion.identity;
            pr.localScale = Vector3.one;
            pr.anchoredPosition = Vector2.zero;
            pr.localPosition = Vector3.zero;
        }

        private Vector3 GetWorldCenter(RectTransform rt)
        {
            rt.GetWorldCorners(_worldCorners);
            return (_worldCorners[0] + _worldCorners[2]) * 0.5f;
        }

        private bool IsInside(int x, int y)
        {
            return x >= 0 && y >= 0 && x < _width && y < _height;
        }

        private int ToIndex(int x, int y)
        {
            return y * _width + x;
        }

        private static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        private static bool Approximately(Vector2 a, Vector2 b)
        {
            return Mathf.Abs(a.x - b.x) < 0.01f && Mathf.Abs(a.y - b.y) < 0.01f;
        }

        private static void ClearChildren(Transform root)
        {
            int count = root.childCount;
            for (int i = count - 1; i >= 0; i--)
            {
                Transform child = root.GetChild(i);
                if (child != null)
                    Destroy(child.gameObject);
            }
        }
    }
}
