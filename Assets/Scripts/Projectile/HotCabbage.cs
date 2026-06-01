using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HotCabbage : Cabbage
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.HotLayers++;
        base.HitEvent(beHitObject);
    }
}
