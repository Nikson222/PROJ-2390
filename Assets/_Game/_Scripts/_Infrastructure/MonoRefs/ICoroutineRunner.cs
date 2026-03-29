using System.Collections;
using UnityEngine;

namespace _Game._Scripts._Infrastructure.MonoRefs
{
    public interface ICoroutineRunner
    {
        Coroutine StartCoroutine(IEnumerator routine);
        void StopCoroutine(Coroutine routine);
        void StopAllCoroutines();
    }
}