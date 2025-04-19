using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using System.Threading.Tasks;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotWorkHoursRecord_MultiHandlerShell
    {
        /// <summary>
        /// 分配工时--批量
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private AllotWorkHoursRecord_Multi.Response AllotWorkHoursRecord_MultiHandler(AllotWorkHoursRecord_Multi command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var tasks = new List<Task<AllotWorkHoursRecord.Response>>();

                var ids_workhour = command.WorkHourParameterTypes.Select(o => o.Id).ToList();

                var workhours = platform.Query<IWorkHoursRecord>().Where(o => ids_workhour.Contains(o.Id)).ToList();

                foreach (var workhour in workhours)
                {
                    workhour.WorkHours = command.WorkHourParameterTypes.Where(o => o.Id == workhour.Id).FirstOrDefault().WorkHour;
                    workhour.IsReview = true;
                }

                platform.BulkImport(workhours,new BulkImportOptions());
                
                //foreach (var paramter in command.WorkHourParameterTypes)
                //{
                //    var task = platform.SendCommand<AllotWorkHoursRecord, AllotWorkHoursRecord.Response>(new AllotWorkHoursRecord() { Id = paramter.Id, WorkHour = paramter.WorkHour });
                //    tasks.Add(task);
                //}

                //Task.WaitAll(tasks.ToArray());
                //var task_failed = tasks.Where(o => o.Result.Succeeded == false).FirstOrDefault();
                //if (task_failed != null)
                //    throw new Exception("分配工时失败：" + task_failed.Result.Error.ErrorMessage);

                //查询异常工时
                var ids = command.WorkHourParameterTypes.Select(o => o.Id);
                var workHoursRecord = platform.Query<IWorkHoursRecord>().Where(o => ids.Contains(o.Id)).ToList();

                var record = workHoursRecord.FirstOrDefault();
                var workHoursRecord_all = platform.Query<IWorkHoursRecord>().Where(o => o.FlowCard_Id == record.FlowCard_Id).ToList();

                var workHours_sum = workHoursRecord_all.Sum(o => o.WorkHours);
                //根据工单Id查询工单信息（工单工时）---更新流转卡工时
                var flowCard = platform.Query<IFlowCardFct>().Where(o => o.WorkOrder_Id == record.FlowCard_Id).FirstOrDefault();
                if (flowCard != null)
                {
                    flowCard.WorkHours = workHours_sum;
                    platform.Submit(flowCard);
                }

                ////异常工时修改流转卡工时
                //var workHoursRecord_base = workHoursRecord.Count(o => o.WorkExceptionId != Guid.Empty || o.WorkExceptionId != null);
                //if (workHoursRecord_base == 0)
                //{
                //    var record = workHoursRecord.FirstOrDefault();
                //    //统计异常工时
                //    var workExceptionHours = workHoursRecord.Sum(o => o.WorkHours);
                //    //统计修改工时
                //    var hours = command.WorkHourParameterTypes.Sum(o => o.WorkHour);
                //    //根据工单Id查询工单信息（工单工时）---更新流转卡工时
                //    var flowCard = platform.Query<IFlowCardFct>().Where(o => o.WorkOrder_Id == record.FlowCard_Id).FirstOrDefault();
                //    if (flowCard != null) {
                //        flowCard.WorkHours = flowCard.WorkHours - workExceptionHours + hours;
                //        platform.Submit(flowCard);
                //    }
                //}

                //响应
                return new AllotWorkHoursRecord_Multi.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new AllotWorkHoursRecord_Multi.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
