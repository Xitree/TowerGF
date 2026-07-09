using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void TimeTaskDelegate();

/// <summary>
/// 定时任务类
/// </summary>
public class TimeTask
{
    /// <summary>  
    /// 延迟时间  
    /// </summary>  
    private float _timeDelay;
    /// <summary>  
    /// 延迟时间  
    /// </summary>  
    private float _timeDelayOnly;
    /// <summary>  
    /// 是否需要重复执行  
    /// </summary>  
    private bool _repeat;
    /// <summary>
    /// 重复次数
    /// </summary>
    private int _repeatCount = -1;
    /// <summary>  
    /// 回调函数  
    /// </summary>  
    private TimeTaskDelegate _timeTaskCallBack;

    public float timeDelay
    {
        get { return _timeDelay; }
        set { _timeDelay = value; }
    }
    public float timeDelayOnly
    {
        get { return _timeDelayOnly; }
    }
    public bool repeat
    {
        get { return _repeat; }
        set { _repeat = value; }
    }
    public TimeTaskDelegate timeTaskCallBack
    {
        get { return _timeTaskCallBack; }
    }

    public int repeatCount { 
        get => _repeatCount; 
        set => _repeatCount = value; }

    //构造函数  
    public TimeTask(float timeDelay, bool repeat, int repeatCount, TimeTaskDelegate timeTaskCallBack)
    {
        _timeDelay = timeDelay;
        _timeDelayOnly = timeDelay;
        _repeat = repeat;
        _repeatCount = repeatCount;
        _timeTaskCallBack = timeTaskCallBack;
    }

    public TimeTask(float timeDelay, bool repeat, TimeTaskDelegate timeTaskCallBack) : this(timeDelay, repeat, -1, timeTaskCallBack) { }

    public TimeTask(float timeDelay, TimeTaskDelegate timeTaskCallBack) : this(timeDelay, false, 0, timeTaskCallBack) { }
}