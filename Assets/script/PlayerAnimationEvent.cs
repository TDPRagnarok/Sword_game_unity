using UnityEngine;

public class PlayerAnimationEvent : MonoBehaviour
{  
    private script player;

    private void Awake()
    {
        player = GetComponentInParent<script>();
    }
    public void DisableMovementAndJump()
    {
        player.EnableMovementAndJump(false);
    }
    public void EnableMovementAndJump()
    {
        player.EnableMovementAndJump(true);
    }
    public void DamageEnemies()
    {   
        player.DamageEnemies();
    }
}