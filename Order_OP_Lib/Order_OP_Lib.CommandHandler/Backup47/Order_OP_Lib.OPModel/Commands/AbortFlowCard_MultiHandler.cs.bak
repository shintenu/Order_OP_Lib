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
    public partial class AbortFlowCard_MultiHandlerShell 
    {
        /// <summary>
        /// 批量禁用流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private AbortFlowCard_Multi.Response AbortFlowCard_MultiHandler(AbortFlowCard_Multi command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var respList = new List<AbortFlowCard.Response>();

                foreach (var parameter in command.WorkOrderIdentifiers)
                {
                    var resp = platform.CallCommand<AbortFlowCard, AbortFlowCard.Response>(new AbortFlowCard() { WorkOrderIdentifiers = parameter });
                    respList.Add(resp);
                }
                var resp_failed = respList.Where(o => o.Succeeded == false).FirstOrDefault();

                if (resp_failed != null)
                    throw new Exception("批量禁用流转卡失败：" + resp_failed.Error.ErrorMessage);


                //响应
                return new AbortFlowCard_Multi.Response() { WorkOrderIdentifiers = command.WorkOrderIdentifiers };
            }
            catch (Exception ex)
            {
                //响应
                return new AbortFlowCard_Multi.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
