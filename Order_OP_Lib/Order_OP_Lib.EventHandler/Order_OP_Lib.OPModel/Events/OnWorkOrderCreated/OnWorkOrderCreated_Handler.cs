using System;

using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;

using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events;
using Siemens.SimaticIT.SDK.Diagnostics.Common;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events
{
    /// <summary>
    /// 
    /// </summary>
    [Handler(HandlerCategory.Event)]
    public partial class OnWorkOrderCreated_HandlerShell 
    {
        /// <summary>
        /// This is the Event handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="evt"></param>
        /// <param name="envelope"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private void OnWorkOrderCreated_Handler (OnWorkOrderCreated evt, EventEnvelope envelope)
        {
            var tracer = platform.Tracer;
            try
            {
                tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Informational, "触发OnWorkOrderCreated事件！！！");
            }
            catch (Exception ex)
            {
                tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Error, "触发OnWorkOrderCreated事件异常！！！【 " + ex.Message + ex.StackTrace + "】");
            }
        }
    }
}
