
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotWorkHoursRecordPreCheckHandlerShell
    {
        /// <summary>
        /// 分配工时验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse AllotWorkHoursRecordPreCheckHandler(AllotWorkHoursRecord command)
        {
            var response = new PreCheckResponse();
            //查询工时记录表
            var workHourRecord = platform.GetEntity<IWorkHoursRecord>(command.Id);
            if (workHourRecord == null)
            {
                response.SetError(-1, $"工时记录 <{command.Id}> 不存在！");
                return response;
            }
            ////根据流转卡查询工时记录表
            //var records = platform.Query<IWorkHoursRecord>().Where(o => o.FlowCard_Id == workHourRecord.FlowCard_Id);
            ////计算总工时
            //var workHours = records.Sum(o => o.WorkHours);
            //workHours = workHours - workHourRecord.WorkHours + command.WorkHour;
            ////根据工单Id查询工单信息（工单工时）
            //var flowCard = platform.Query<IFlowCardFct>().Where(o => o.WorkOrder_Id == workHourRecord.FlowCard_Id).FirstOrDefault();
            //if (flowCard != null)
            //{
            //    if (workHours > flowCard.WorkHours)
            //    {
            //        response.SetError(-1, $"修改后工时总计:<" + workHours + ">，高于流转卡累计工时:<" + flowCard.WorkHours + ">");
            //        return response;
            //    }
            //}
            return response;
        }
    }
}
