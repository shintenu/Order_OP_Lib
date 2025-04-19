
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class ConfirmWorkOrderAsFlowCardPreCheckHandlerShell
    {
        /// <summary>
        /// 流转卡完工确认验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse ConfirmWorkOrderAsFlowCardPreCheckHandler(ConfirmWorkOrderAsFlowCard command)
        {
            var response = new PreCheckResponse();
            var workOrders = platform.Query<IWorkOrder>().Where(o => command.Ids.Contains(o.Id)).ToList();
            if (workOrders.Count() != command.Ids.Count())
            {
                response.SetError(-1, "包含了不存在的流转卡！");
                return response;
            }
            var complete_Count = workOrders.Count(o => o.Status.StatusNId != "Complete");
            if (complete_Count > 0) 
            {
                response.SetError(-1, "包含了未完工的流转卡！");
                return response;
            }
            return response;
        }
    }
}
