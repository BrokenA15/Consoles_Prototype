using System.Collections;

public abstract class SharkAttack
{
    protected SharkAttackController controller;

    protected SharkAttack(SharkAttackController controller)
    {
        this.controller = controller;
    }

    public abstract IEnumerator Execute();
}