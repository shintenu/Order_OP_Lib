
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class SettledTemporaryTaskManagementPreCheckHandlerShell
    {
        /// <summary>
        /// 结算临时任务验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse SettledTemporaryTaskManagementPreCheckHandler(SettledTemporaryTaskManagement command)
        {
            var response = new PreCheckResponse();
            var temporaryTask = platform.GetEntity<ITemporaryTaskManagement>(command.Id);
            if (temporaryTask == null)
            {
                response.SetError(-1, $"当前临时任务不存在！");
                return response;
            }
            if (temporaryTask.Status == Types.TemporaryTaskManagementStatusEnum.Settled)
            {
                response.SetError(-1, $"当前临时任务已结算，请勿重复结算！");
                return response;
            }
            return response;
        }
    }
}
