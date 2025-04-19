using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdateWorkhourToFlowCardHandlerShell 
    {
        /// <summary>
        /// 完工流转卡修改工时
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private UpdateWorkhourToFlowCard.Response UpdateWorkhourToFlowCardHandler(UpdateWorkhourToFlowCard command)
        {
            try
            {
                //查询流转卡扩展表信息----修改流转卡工时
                var flowCard = platform.Query<IFlowCardFct>().Where(o => o.WorkOrder_Id == command.Id).FirstOrDefault();
                if (flowCard != null)
                    flowCard.WorkHours_Report = command.WorkHour;
                platform.Submit(flowCard);
                //响应
                return new UpdateWorkhourToFlowCard.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdateWorkhourToFlowCard.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
