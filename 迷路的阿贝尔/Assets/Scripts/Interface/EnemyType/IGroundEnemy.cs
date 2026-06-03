using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGroundEnemy 
{
    bool CheckIfTouchingGround();
    bool CheckIfTouchingWall();
    bool CheckLedge();
    bool CheckIfPerformCloseRangeAciton();
    bool CheckPlayerWithinHateRange();
}