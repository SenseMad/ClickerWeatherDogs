using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RequestQueue : MonoBehaviour, IRequestQueue
{
  private Queue<IEnumerator> queue = new Queue<IEnumerator>();
  private Coroutine current;

  public void Enqueue(IEnumerator parRequest)
  {
    queue.Enqueue(parRequest);

    if (current == null)
      ProcessNext();
  }

  public void CancelCurrent()
  {
    if (current != null)
    {
      StopCoroutine(current);
      current = null;
    }
  }

  public void Clear()
  {
    queue.Clear();
  }

  private void ProcessNext()
  {
    if (queue.Count == 0)
    {
      current = null;
      return;
    }

    current = StartCoroutine(ProcessCoroutine(queue.Dequeue()));
  }

  private IEnumerator ProcessCoroutine(IEnumerator parRequest)
  {
    yield return StartCoroutine(parRequest);

    ProcessNext();
  }
}