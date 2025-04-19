using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Commands;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class DeleteFlowCardHandlerShell 
    {
        /// <summary>
        /// 删除流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private DeleteFlowCard.Response DeleteFlowCardHandler(DeleteFlowCard command)
        {
            try
            {

                //更新
                CommandHelper.AfterDeleteOrAbortFlowCard(platform, command.Id);

                //删除流转卡
                var resp = platform.CallCommand<DeleteWorkOrder, DeleteWorkOrder.Response>(new DeleteWorkOrder { Id = command.Id });
                if (!resp.Succeeded)
                    throw new Exception("删除流转卡失败：" + resp.Error.ErrorMessage);
                
                return new DeleteFlowCard.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new DeleteFlowCard.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
