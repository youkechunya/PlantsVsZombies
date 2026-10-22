public interface IBuffEffect
{
    void OnAdd(BaseBuff buff);
    void OnTick(BaseBuff buff);
    void OnRemove(BaseBuff buff);
    void OnLayerIncrease(BaseBuff buff);
}
