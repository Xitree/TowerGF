using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

namespace UnityGameFramework.Runtime
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Game Framework/Time")]
    /// <summary>
    /// 定时任务模块
    /// </summary>
    public sealed partial class TimeComponent : GameFrameworkComponent
    {

        /// <summary>  
        /// 定时任务列表  
        /// </summary>  
        private List<TimeTask> taskList = new List<TimeTask>();

        /// <summary>  
        /// 添加定时任务  
        /// </summary>  
        /// <param name="timeDelay">延时执行时间间隔</param>  
        /// <param name="repeat">是否可以重复执行</param>  
        /// <param name="timeTaskCallback">执行回调</param>  
        public void AddTask(float timeDelay, bool repeat, TimeTaskDelegate timeTaskCallback)
        {
            AddTask(new TimeTask(timeDelay, repeat, timeTaskCallback));
        }

        public void AddTask(float timeDelay, bool repeat, int repeatCount, TimeTaskDelegate timeTaskCallback)
        {
            AddTask(new TimeTask(timeDelay, repeat, repeatCount, timeTaskCallback));
        }

        public void AddTask(TimeTask taskToAdd)
        {
            if (taskList.Contains(taskToAdd) || taskToAdd == null) return;
            taskList.Add(taskToAdd);
        }

        /// <summary>  
        /// 移除定时任务  
        /// </summary>  
        /// <param name="taskToRemove"></param>  
        /// <returns></returns>  
        public bool RemoveTask(TimeTaskDelegate taskToRemove)
        {
            if (taskList.Count == 0 || taskToRemove == null) return false;
            for (var i = 0; i < taskList.Count; i++)
            {
                TimeTask item = taskList[i];
                if (item.timeTaskCallBack == taskToRemove)
                    return taskList.Remove(item);
            }

            return false;
        }

        void Update()
        {
            Tick();
        }

        /// <summary>  
        /// 执行定时任务  
        /// </summary>  
        private void Tick()
        {
            if (taskList == null) return;
            for (var i = 0; i < taskList.Count;)
            {
                TimeTask task = taskList[i];
                task.timeDelay -= Time.deltaTime;
                if (task.timeDelay <= 0)
                {
                    if (task.repeat && task.repeatCount != -1)
                    {
                        task.repeatCount--;
                        if (task.repeatCount < 0)
                        {
                            taskList.Remove(task);
                            continue;
                        }
                    }

                    if (task.timeTaskCallBack != null)
                    {
                        task.timeTaskCallBack();
                    }

                    if (!task.repeat)
                    {
                        taskList.Remove(task);
                        continue;
                    }

                    task.timeDelay = task.timeDelayOnly;
                }

                i++;
            }
        }

    }
}