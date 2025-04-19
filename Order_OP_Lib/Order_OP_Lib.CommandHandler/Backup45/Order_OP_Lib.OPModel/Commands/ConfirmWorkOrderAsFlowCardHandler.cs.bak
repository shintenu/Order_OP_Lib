using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events;
using Siemens.SimaticIT.SDK.Diagnostics.Common;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class ConfirmWorkOrderAsFlowCardHandlerShell 
    {
        /// <summary>
        /// 流转卡完工确认
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private ConfirmWorkOrderAsFlowCard.Response ConfirmWorkOrderAsFlowCardHandler(ConfirmWorkOrderAsFlowCard command)
        {
            try
            {
                //完工确认修改流转卡状态
                var workOrders = platform.Query<IWorkOrder>().Include("Facets").Where(o => command.Ids.Contains(o.Id)).ToList();
                workOrders = workOrders.Select(o=> { o.Status.StatusNId = "Verified"; return o; }).ToList();
                platform.BulkImport(workOrders, new BulkImportOptions());
                
                //触发事件
                foreach (var wo in workOrders)
                {
                    platform.FireEvent(new OnWorkOrderVerified() { Id = wo.Id }, new EventEnvelope() { UserField1 = wo.NId });
                    platform.Tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Warning, "生产完工确认...触发OnWorkOrderVerifiedd事件【" + wo.NId + "】");
                }

                //响应
                return new ConfirmWorkOrderAsFlowCard.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new ConfirmWorkOrderAsFlowCard.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
