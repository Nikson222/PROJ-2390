using _Game._Scripts._Infrastructure;
using _Game._Scripts._Infrastructure.Services;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ScoreDisplayer : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private RectTransform _bonusPopupPosition;

    private int _lastScore;

    private ScoreCounter _scoreCounter;
    private PopupTextService _popupTextService;

    [Inject]
    private void Construct(ScoreCounter scoreCounter, PopupTextService popupTextService)
    {
        _scoreCounter = scoreCounter;
        _popupTextService = popupTextService;
    }

    private void OnEnable()
    {
        if (_scoreCounter != null)
            _scoreCounter.OnScoreChanged += OnScoreChanged;

        Refresh();
    }

    private void OnDisable()
    {
        if (_scoreCounter != null)
            _scoreCounter.OnScoreChanged -= OnScoreChanged;
    }

    private void Refresh()
    {
        if (_scoreCounter == null)
            return;

        OnScoreChanged(_scoreCounter.Score, false);
    }

    private void OnScoreChanged(int score, bool isBonus)
    {
        if (_text != null)
            _text.text = score.ToString();

        if (isBonus)
            ShowBonusPopup(score - _lastScore);

        _lastScore = score;
    }

    private void ShowBonusPopup(int delta)
    {
        if (_popupTextService == null || _bonusPopupPosition == null)
            return;

        string message = "+" + delta.ToString();
        _popupTextService.ShowPopupAs(message, _bonusPopupPosition, Color.white, 0.3f, 0.3f);
    }
}