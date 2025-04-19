using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using System.Threading.Tasks;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class ReleaseFlowCard_MultiHandlerShell
    {
        /// <summary>
        /// 批量发布流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private ReleaseFlowCard_Multi.Response ReleaseFlowCard_MultiHandler(ReleaseFlowCard_Multi command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var tasks = new List<Task<ReleaseFlowCard.Response>>();

                foreach (var id in command.Ids)
                {
                    var task = platform.SendCommand<ReleaseFlowCard, ReleaseFlowCard.Response>(new ReleaseFlowCard() { Id = id });
                    tasks.Add(task);
                }

                Task.WaitAll(tasks.ToArray());

                var task_failed = tasks.Where(o => o.Result.Succeeded == false).FirstOrDefault();

                if (task_failed != null)
                    throw new Exception("发布流转卡失败：" + task_failed.Result.Error.ErrorMessage);

                //响应
                return new ReleaseFlowCard_Multi.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new ReleaseFlowCard_Multi.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
