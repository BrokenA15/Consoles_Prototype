using UnityEngine;

public class BossTEST : MonoBehaviour
{
    private BossMovement bossMovement;

    private void Awake()
    {
        bossMovement = GetComponent<BossMovement>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            bossMovement.MoveToNewPosition();
        }

        if (Input.GetKeyDown(KeyCode.N))
        {
            bossMovement.MoveToNewPosition(true);
        }
    }
}
