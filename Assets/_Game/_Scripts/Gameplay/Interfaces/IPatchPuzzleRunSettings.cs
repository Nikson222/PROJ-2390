namespace _Game._Scripts._Infrastructure.Services
{
    public interface IPatchPuzzleRunSettings
    {
        int GridSize { get; }
        void SetGridSize(int size);
    }
}