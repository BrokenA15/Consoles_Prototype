using UnityEngine;

public class SharkTrailBloodDrop : MonoBehaviour
{
    private SharkTrailBloodPool pool;

    public void SetPool(
        SharkTrailBloodPool pool
    )
    {
        this.pool = pool;
    }

    public void Remove()
    {
        if (pool != null)
        {
            pool.ReturnBloodDrop(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
