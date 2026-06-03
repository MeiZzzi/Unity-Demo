using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class BaseEnemy : Entity, IDamageable, IEnemy
{
    private D_BaseEnemy baseEnemyData;
    protected D_BaseEnemy BaseEnemyData { set => baseEnemyData = value; }
    
    public Slider hpSlider;
    public float CurrentHealth { get; private set; }

    protected Vector2 movementDirection;
    public override void Start()
    {
        base.Start();

        FacingDirection = (int)baseEnemyData.facingDirection;
        CurrentHealth = baseEnemyData.maxHealth;
        hpSlider.maxValue = baseEnemyData.maxHealth;
        hpSlider.value = CurrentHealth;
    }

    public void Damage(float amount)
    {
        CurrentHealth -= amount;
        hpSlider.value = CurrentHealth;
        if (CurrentHealth <= 0)
        {
            OnDead?.Invoke();
        }
        else
        {
            OnGetHurt?.Invoke();
        }
    }
    public override void Flip()
    {
        FacingDirection *= -1;
        Anim.transform.Rotate(0, 180, 0);
    }
    public virtual void SetVelocityX(float velocity)
    {
        movementDirection.Set(velocity, RB.velocity.y);
        RB.velocity = movementDirection;
    }

    public virtual void SetVelocityY(float velocity)
    {
        movementDirection.Set(RB.velocity.x, velocity);
        RB.velocity = movementDirection;
    }

    public virtual void HideSlider()
    {
        hpSlider.transform.parent.gameObject.SetActive(false);
    }
}