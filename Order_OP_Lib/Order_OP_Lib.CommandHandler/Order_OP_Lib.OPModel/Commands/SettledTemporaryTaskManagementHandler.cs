using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class SettledTemporaryTaskManagementHandlerShell 
    {
        /// <summary>
        /// 结算临时任务
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private SettledTemporaryTaskManagement.Response SettledTemporaryTaskManagementHandler(SettledTemporaryTaskManagement command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;
                var temporaryTaskManagement = platform.GetEntity<ITemporaryTaskManagement>(command.Id);
                temporaryTaskManagement.Status = Types.TemporaryTaskManagementStatusEnum.Settled;
                //var operation = platform.Query<IWorkOrderOperation>().Where(o => o.WorkOrder_Id == temporaryTaskManagement.FlowCard_Id).FirstOrDefault();
                //创建工时记录表
                var record = platform.Create<IWorkHoursRecord>();
                record.TemporaryTaskManagement_Id = temporaryTaskManagement.Id;
                record.FlowCard_Id = temporaryTaskManagement.FlowCard_Id;
                record.FlowCardOperator = CurrentUser.Name;
                record.WorkHours = temporaryTaskManagement.WorkHour;
                //根据流转卡查询WorkOrderOperation
                //var operations = platform.Query<IWorkOrderOperation>().Where(o => o.WorkOrder.Id == record.FlowCard_Id);
                //var operation = operations.Where(o => o.Status.StatusNId == "Complete").OrderByDescending(o => o.Sequence).FirstOrDefault();
                //if (operation != null) 
                //    record.WorkOrderOperation_Id = operation.Id;
                var time = DateTime.Now;
                if (time.Month == 12 && time.Day >= 25)
                {
                    record.Year = time.Year + 1;
                    record.Month = 1;
                }
                else
                {
                    record.Year = time.Year;
                    record.Month = time.Day >= 25 ? time.Month + 1 : time.Month;
                }
                platform.Submit(temporaryTaskManagement);
                platform.Submit(record);
                //响应
                return new SettledTemporaryTaskManagement.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new SettledTemporaryTaskManagement.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
