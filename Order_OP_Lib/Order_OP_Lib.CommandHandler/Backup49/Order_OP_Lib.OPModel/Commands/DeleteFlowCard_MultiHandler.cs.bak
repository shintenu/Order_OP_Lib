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
    public partial class DeleteFlowCard_MultiHandlerShell 
    {
        /// <summary>
        /// 批量删除流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private DeleteFlowCard_Multi.Response DeleteFlowCard_MultiHandler(DeleteFlowCard_Multi command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var respList = new List<DeleteFlowCard.Response>();

                foreach (var id in command.Ids)
                {
                    var resp = platform.CallCommand<DeleteFlowCard, DeleteFlowCard.Response>(new DeleteFlowCard() { Id = id });
                    respList.Add(resp);
                }
                var resp_failed = respList.Where(o => o.Succeeded == false).FirstOrDefault();

                if (resp_failed != null)
                    throw new Exception("批量删除流转卡失败：" + resp_failed.Error.ErrorMessage);


                //响应
                return new DeleteFlowCard_Multi.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new DeleteFlowCard_Multi.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
