
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdateTemporaryTaskManagementPreCheckHandlerShell
    {
        /// <summary>
        /// 更新临时任务验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse UpdateTemporaryTaskManagementPreCheckHandler(UpdateTemporaryTaskManagement command)
        {
            var response = new PreCheckResponse();
            var flowCard = platform.Query<IWorkOrder>().Where(o => o.Id == command.TemporaryTaskManagementParameterType.FlowCardId).FirstOrDefault();
            if (flowCard == null)
            {
                response.SetError(-1, $"流程卡 <{command.TemporaryTaskManagementParameterType.FlowCardId}> 不存在！");
                return response;
            }
            if (string.IsNullOrEmpty(command.TemporaryTaskManagementParameterType.Account))
            {
                response.SetError(-1, $"员工工号为空！");
                return response;
            }
            if (command.TemporaryTaskManagementParameterType.WorkHour <= 0)
            {
                response.SetError(-1, $"工时不能低于0！");
                return response;
            }
            return response;
        }
    }
}
