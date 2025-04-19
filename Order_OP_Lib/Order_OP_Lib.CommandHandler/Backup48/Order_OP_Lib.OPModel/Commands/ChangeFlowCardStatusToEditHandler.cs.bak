using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Commands;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class ChangeFlowCardStatusToEditHandlerShell
    {
        /// <summary>
        /// 修改流转卡状态---New---->Edit
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private ChangeFlowCardStatusToEdit.Response ChangeFlowCardStatusToEditHandler(ChangeFlowCardStatusToEdit command)
        {
            try
            {
                var resp = platform.CallCommand<ChangeWorkOrderStatusToEdit, ChangeWorkOrderStatusToEdit.Response>(new ChangeWorkOrderStatusToEdit { WorkOrderId = command.WorkOrderId });
                if (!resp.Succeeded)
                    throw new Exception("修改流转卡状态失败：" + resp.Error.ErrorMessage);
                //响应
                return new ChangeFlowCardStatusToEdit.Response() { Id = resp.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new ChangeFlowCardStatusToEdit.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
