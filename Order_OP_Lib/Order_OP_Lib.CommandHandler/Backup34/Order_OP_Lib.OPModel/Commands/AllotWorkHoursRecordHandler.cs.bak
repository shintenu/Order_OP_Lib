using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotWorkHoursRecordHandlerShell 
    {
        /// <summary>
        /// 分配工时
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private AllotWorkHoursRecord.Response AllotWorkHoursRecordHandler(AllotWorkHoursRecord command)
        {
            try
            {
                //查询工时记录表
                var workHourRecord = platform.GetEntity<IWorkHoursRecord>(command.Id);
                workHourRecord.WorkHours = command.WorkHour;
                platform.Submit(workHourRecord);
                //响应
                return new AllotWorkHoursRecord.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new AllotWorkHoursRecord.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
