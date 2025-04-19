using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Commands;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AbortFlowCardHandlerShell
    {
        /// <summary>
        /// 中止流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private AbortFlowCard.Response AbortFlowCardHandler(AbortFlowCard command)
        {
            try
            {

                //更新
                CommandHelper.AfterDeleteOrAbortFlowCard(platform, command.WorkOrderIdentifiers.WorkOrderId);

                //中止
                var resp = platform.CallCommand<AbortWorkOrder, AbortWorkOrder.Response>(new AbortWorkOrder { WorkOrderIdentifiers = new WorkOrderIdentifiersParameterType { WorkOrderId = command.WorkOrderIdentifiers.WorkOrderId, WorkOrderNId = command.WorkOrderIdentifiers.WorkOrderNId } });
                if (!resp.Succeeded)
                    throw new Exception("禁用流转卡失败：" + resp.Error.ErrorMessage);


                //响应
                return new AbortFlowCard.Response() { WorkOrderIdentifiers = new WorkOrderIdentifiersParameterType { WorkOrderId = resp.WorkOrderIdentifiers.WorkOrderId, WorkOrderNId = resp.WorkOrderIdentifiers.WorkOrderNId } };
            }
            catch (Exception ex)
            {
                //响应
                return new AbortFlowCard.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
