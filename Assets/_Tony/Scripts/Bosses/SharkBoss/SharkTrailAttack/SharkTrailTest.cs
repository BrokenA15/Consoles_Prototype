using UnityEngine;

public class SharkTrailTest : MonoBehaviour
{
    [SerializeField] private SharkTrailPattern pattern;
    [SerializeField] private SharkTrailFollower fish;

    private void Start()
    {
        if (pattern == null ||
            fish == null)
        {
            return;
        }

        fish.FollowPattern(pattern);
    }
}
