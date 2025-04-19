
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
    public partial class CreateFlowCardsForReWorkPreCheckHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse CreateFlowCardsForReWorkPreCheckHandler(CreateFlowCardsForReWork command)
        {
            var response = new PreCheckResponse();
            var ReWoOp = platform.Query<IWorkOrderOperation>().Where(o => o.NId == command.ReWoOpNId).FirstOrDefault();
            
            if(ReWoOp.Status.StatusNId != "Error")
            {
                response.SetError(-1, "当前工序非异常中止状态，无法创建返修单！");
                return response;
            }

            return response;
        }
    }
}
