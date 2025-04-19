using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateWorkOrderAsFlowCardsFromAsPlannedBOPHandlerShell 
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateWorkOrderAsFlowCardsFromAsPlannedBOP.Response CreateWorkOrderAsFlowCardsFromAsPlannedBOPHandler(CreateWorkOrderAsFlowCardsFromAsPlannedBOP command)
        {
            // Put your code here
            // return new CreateWorkOrderAsFlowCardsFromAsPlannedBOP.Response() { ... };

            throw new NotImplementedException();
        }
    }
}
