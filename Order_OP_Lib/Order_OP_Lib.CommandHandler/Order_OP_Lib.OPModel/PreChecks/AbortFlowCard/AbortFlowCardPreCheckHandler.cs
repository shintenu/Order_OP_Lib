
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
    public partial class AbortFlowCardPreCheckHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse AbortFlowCardPreCheckHandler(AbortFlowCard command)
        {
            var response = new PreCheckResponse();
            var flowCard = platform.GetEntity<IWorkOrder>(command.WorkOrderIdentifiers.WorkOrderId);
            if (flowCard == null)
            {
                response.SetError(-1, "流转卡" + command.WorkOrderIdentifiers.WorkOrderId + "不存在");
                return response;
            }
            return response;
        }
    }
}
