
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
    public partial class UpdateWorkhourToFlowCardPreCheckHandlerShell
    {
        /// <summary>
        /// 修改工时验证（完工流转卡确认页面）
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse UpdateWorkhourToFlowCardPreCheckHandler(UpdateWorkhourToFlowCard command)
        {
            var response = new PreCheckResponse();
            var flowCard = platform.GetEntity<IWorkOrder>(command.Id);
            if (flowCard == null)
            {
                response.SetError(-1, $"流程卡 <{command.Id}> 不存在！");
                return response;
            }
            if (command.WorkHour < 0)
            {
                response.SetError(-1, $"流程卡修改工时不能低于0！");
                return response;
            }
            return response;
        }
    }
}
