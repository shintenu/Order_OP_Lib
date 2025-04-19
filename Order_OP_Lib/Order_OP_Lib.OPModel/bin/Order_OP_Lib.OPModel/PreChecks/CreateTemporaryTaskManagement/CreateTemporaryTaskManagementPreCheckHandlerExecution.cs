
using System;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.Handler;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Class initialize
    /// </summary>
    [HandlerExecution("Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands.CreateTemporaryTaskManagementPreCheck", HandlerExecutionCategory.PreCheck)]
    public partial class CreateTemporaryTaskManagementPreCheckHandlerShell : IPreCheckHandler
    {
        private IUnifiedSdkPreCheck platform;
          
        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="unifiedSdk"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        public Response Execute(IUnifiedSdkPreCheck unifiedSdk, ICommand command)
        {
            platform = unifiedSdk; // IUnifiedSdk (no a new specific interface (useful for additional parameters API's))
            return CreateTemporaryTaskManagementPreCheckHandler((CreateTemporaryTaskManagement)command); //<- command AND response are A 'COPY' OF CreateTemporaryTaskManagement and CreateTemporaryTaskManagement.Response INSTANCES
        }

        /// <summary>
        /// Retrieve the type of the base command
        /// </summary>
        public System.Type GetBaseCommandType()
        {
            return typeof(CreateTemporaryTaskManagement);
        }
    }
}