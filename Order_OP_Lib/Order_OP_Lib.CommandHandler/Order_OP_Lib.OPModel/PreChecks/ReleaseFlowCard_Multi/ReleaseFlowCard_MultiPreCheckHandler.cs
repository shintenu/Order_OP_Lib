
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
    public partial class ReleaseFlowCard_MultiPreCheckHandlerShell
    {
        /// <summary>
        /// 批量发布流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse ReleaseFlowCard_MultiPreCheckHandler(ReleaseFlowCard_Multi command)
        {
            var response = new PreCheckResponse();
            var flowCards = platform.Query<IWorkOrder>().Where(o => command.Ids.Contains(o.Id)).ToList();
            if (flowCards.Count() != command.Ids.Count())
            {
                response.SetError(-1, "Ids中包含了不存在的流转卡Id！");
                return response;
            }
            return response;
        }
    }
}
