using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.SDK.Diagnostics.Tracing;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class DeleteWorkOrderAsFlowCardHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private DeleteWorkOrderAsFlowCard.Response DeleteWorkOrderAsFlowCardHandler(DeleteWorkOrderAsFlowCard command)
        {
            ITracer tracer = platform.Tracer;
            try
            {
                var wo = platform.GetEntity<IWorkOrder>(command.Id);
                platform.Delete(wo);

                //œÏ”¶
                return new DeleteWorkOrderAsFlowCard.Response() { };
            }
            catch (Exception ex)
            {
                //œÏ”¶
                return new DeleteWorkOrderAsFlowCard.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
