using System;

using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Lean;

using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events
{
    /// <summary>
    /// 
    /// </summary>
    [UnifiedEvent("Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events.OnWorkOrderVerified",true)]
    public partial class OnWorkOrderVerified_HandlerShell : IEventHandler
    {
        private IUnifiedSdkEvent platform;
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="unifiedSdk"></param>
        /// <param name="evt"></param>
        /// <param name="envelope"></param>
        /// <returns></returns>
        public void Execute(IUnifiedSdkEvent unifiedSdk, IEvent evt, EventEnvelope envelope)
        {
            platform = unifiedSdk;

            OnWorkOrderVerified_Handler((OnWorkOrderVerified)evt, envelope);
        }

        /// <summary>
        /// 
        /// </summary>
        public global::System.Type GetEventType()
        {
            return typeof(OnWorkOrderVerified);
        }
    }
}
