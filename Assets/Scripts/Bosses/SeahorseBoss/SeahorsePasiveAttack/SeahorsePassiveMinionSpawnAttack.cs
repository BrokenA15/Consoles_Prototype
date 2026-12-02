using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "SeahorsePassiveMinionSpawnAttack",
    menuName = "Seahorse/Attacks/Passive Minion Spawn" )]
public class SeahorsePassiveMinionSpawnAttack : SeahorseAttackData
{
    [SerializeField] private float spawnInterval = 6f;
    
    private void OnValidate()
    {
        spawnInterval = Mathf.Max(0.1f, spawnInterval);
    }


    public override IEnumerator Execute(SeahorseAttackController controller)
    {
        while (controller.IsCombatActive && !controller.IsBossDead)
        {
            controller.SpawnMinionAtRandomPoints();
            float elapsedTime = 0f;
            while (elapsedTime < spawnInterval)
            {
                if (!controller.IsCombatActive || controller.IsBossDead) yield break;
                bool isPaused = PauseManager.Instance.IsPaused;
                if (!isPaused) elapsedTime += Time.deltaTime;
                yield return null;
            }
        }
    }
}
