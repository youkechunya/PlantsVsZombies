using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireControlDome : BasePlant
{
    protected float powerRange = 3f;

    protected int inRangeCollsCount = 0;
    protected Collider2D[] inRangeColls = new Collider2D[32];

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        inRangeCollsCount = Physics2D.OverlapCircleNonAlloc(transform.position, powerRange, inRangeColls, Util.plantLayer);
        for(int i = 0; i < inRangeCollsCount; i++)
        {
            inRangeColls[i].GetComponent<BuffManager>().AddBuff(BuffType.FireControlDome, this);
        }
    }

}
