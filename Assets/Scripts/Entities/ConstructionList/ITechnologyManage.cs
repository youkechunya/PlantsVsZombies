public interface ITechnologyManage
{
    /// <summary>
    /// 运行中 / 建造中 / 训练中
    /// </summary>
    public bool Running {  get; set; }
    public void OnTechnologyClick(Technology technology);
    public void OnFinishOnceUnit();
    public void OnHold();
    public void OnCancel();
}
