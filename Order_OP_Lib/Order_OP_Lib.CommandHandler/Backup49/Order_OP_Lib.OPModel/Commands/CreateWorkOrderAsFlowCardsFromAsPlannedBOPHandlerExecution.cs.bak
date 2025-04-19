using System;

using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Class initialize
    /// </summary>
    public partial class CreateWorkOrderAsFlowCardsFromAsPlannedBOPHandlerShell : ICommandHandler
    {
        private IUnifiedSdk platform;
        
        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="unifiedSdk"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        public Response Execute(IUnifiedSdk unifiedSdk, ICommand command)
        {
            platform = unifiedSdk;

            return CreateWorkOrderAsFlowCardsFromAsPlannedBOPHandler((CreateWorkOrderAsFlowCardsFromAsPlannedBOP)command);
        }

        /// <summary>
        /// Retrieve the type of the command
        /// </summary>
        public global::System.Type GetCommandType()
        {
            return typeof(CreateWorkOrderAsFlowCardsFromAsPlannedBOP);
        }
    }
}
