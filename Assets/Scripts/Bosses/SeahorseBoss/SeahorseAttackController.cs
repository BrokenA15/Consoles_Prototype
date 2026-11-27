using UnityEngine;

public class SeahorseAttackController : MonoBehaviour
{
    [SerializeField] private SeahorseManager bossManager;
    private bool _combatActive;

    public bool IsCombatActive => _combatActive;

    public void StartAttacking()
    {
        if (_combatActive) return;
        _combatActive = true;
    }

    public void StopAttacking()
    {
        _combatActive = false;
    }
}
