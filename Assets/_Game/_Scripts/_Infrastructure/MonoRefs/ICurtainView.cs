using System;

namespace _Game._Scripts._Infrastructure.MonoRefs
{
    public interface ICurtainView
    {
        void Open(Action onLoaded = null, float fakeDelay = 1f);
        void Close(Action onLoaded = null);
    }
}