using System.Collections;

public interface IRequestQueue
{
  void Enqueue(IEnumerator parRequest);
  void CancelCurrent();
  void Clear();
}