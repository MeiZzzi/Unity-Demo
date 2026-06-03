using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICrawlingEnemy
{
    bool CheckIfTouchingGround();
    bool CheckLedge();
}