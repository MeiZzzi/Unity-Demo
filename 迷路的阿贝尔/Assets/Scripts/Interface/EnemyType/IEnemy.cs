using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEnemy 
{
    void Flip();
    void SetVelocityX(float velocity);
    void SetVelocityY(float velocity);
}