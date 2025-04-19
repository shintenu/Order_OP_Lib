using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdateTemporaryTaskManagementHandlerShell 
    {
        /// <summary>
        /// 更新临时任务管理
        /// </summary>
        /// <param name="command"></param>
        /// <returns>临时任务管理</returns>
        [HandlerEntryPoint]
        private UpdateTemporaryTaskManagement.Response UpdateTemporaryTaskManagementHandler(UpdateTemporaryTaskManagement command)
        {
            try
            {
                var temporaryTaskManagement = platform.GetEntity<ITemporaryTaskManagement>(command.Id);
                if (temporaryTaskManagement == null) return null;
                temporaryTaskManagement.FlowCard_Id = command.TemporaryTaskManagementParameterType.FlowCardId;
                temporaryTaskManagement.Account = command.TemporaryTaskManagementParameterType.Account;
                temporaryTaskManagement.StartDate = command.TemporaryTaskManagementParameterType.StartDate;
                temporaryTaskManagement.EndDate = command.TemporaryTaskManagementParameterType.EndDate;
                temporaryTaskManagement.Description = command.TemporaryTaskManagementParameterType.Description;
                temporaryTaskManagement.WorkHour = command.TemporaryTaskManagementParameterType.WorkHour;
                platform.Submit(temporaryTaskManagement);
                //响应
                return new UpdateTemporaryTaskManagement.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdateTemporaryTaskManagement.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
