using UnityEngine;

public class CrabAttackController : MonoBehaviour
{
    [SerializeField] private Animator ClawRight;
    [SerializeField] private Animator ClawLeft;
    [SerializeField] private Animator ClawPivotRight;
    [SerializeField] private Animator ClawPivotLeft;

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    public void ClawAttackLeft()
    {
        ClawLeft.SetTrigger("ClawLAttack");
    }

    public void ClawAttackRight()
    {
        ClawLeft.SetTrigger("ClawRAttack");
    }

    public void ClawCloseLeft()
    {
        ClawLeft.SetTrigger("CloseLAttack");
    }
    public void ClawCloseRight()
    {
        ClawLeft.SetTrigger("ClapLAttack");
    }
}
