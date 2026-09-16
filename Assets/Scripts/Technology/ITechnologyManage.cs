public interface ITechnologyManage
{
    /// <summary>
    /// 运行中 / 建造中 / 训练中
    /// </summary>
    public bool Running {  get; set; }
    /// <summary>
    /// 当前进程
    /// </summary>
    public Technology CurrentProcess { get; set; }
    public void OnTechnologyClick(Technology technology);
    public void OnFinishOnceUnit();
    public void OnHold(Technology technology);
    public void OnCancel(Technology technology);
}
