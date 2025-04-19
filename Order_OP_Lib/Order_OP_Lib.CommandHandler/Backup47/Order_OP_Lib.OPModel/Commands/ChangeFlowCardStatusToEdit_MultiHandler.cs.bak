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
    public partial class ChangeFlowCardStatusToEdit_MultiHandlerShell
    {
        /// <summary>
        /// 批量修改流转卡状态New----->Edit
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private ChangeFlowCardStatusToEdit_Multi.Response ChangeFlowCardStatusToEdit_MultiHandler(ChangeFlowCardStatusToEdit_Multi command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var respList = new List<ChangeFlowCardStatusToEdit.Response>();

                foreach (var id in command.WorkOrderIds)
                {
                    var resp = platform.CallCommand<ChangeFlowCardStatusToEdit, ChangeFlowCardStatusToEdit.Response>(new ChangeFlowCardStatusToEdit() { WorkOrderId = id });
                    respList.Add(resp);
                }
                var resp_failed = respList.Where(o => o.Succeeded == false).FirstOrDefault();

                if (resp_failed != null)
                    throw new Exception("批量修改流转卡状态失败：" + resp_failed.Error.ErrorMessage);


                //响应
                return new ChangeFlowCardStatusToEdit_Multi.Response() { Ids = command.WorkOrderIds };
            }
            catch (Exception ex)
            {
                //响应
                return new ChangeFlowCardStatusToEdit_Multi.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
