using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateTemporaryTaskManagementHandlerShell 
    {
        /// <summary>
        /// 创建临时任务管理
        /// </summary>
        /// <param name="command"></param>
        /// <returns>临时任务管理</returns>
        [HandlerEntryPoint]
        private CreateTemporaryTaskManagement.Response CreateTemporaryTaskManagementHandler(CreateTemporaryTaskManagement command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;

                var temporaryTaskManagement = platform.Create<ITemporaryTaskManagement>();
                temporaryTaskManagement.No = NumberHelper.GenerateNumber(platform, temporaryTaskManagement);
                temporaryTaskManagement.FlowCard_Id = command.TemporaryTaskManagementParameterType.FlowCardId;
                temporaryTaskManagement.Account = command.TemporaryTaskManagementParameterType.Account;
                temporaryTaskManagement.StartDate = command.TemporaryTaskManagementParameterType.StartDate;
                temporaryTaskManagement.EndDate = command.TemporaryTaskManagementParameterType.EndDate;
                temporaryTaskManagement.Description = command.TemporaryTaskManagementParameterType.Description;
                temporaryTaskManagement.CreateDate = DateTime.Now;
                temporaryTaskManagement.Creator = CurrentUser.Name;
                temporaryTaskManagement.WorkHour = command.TemporaryTaskManagementParameterType.WorkHour;
                temporaryTaskManagement.Status = Types.TemporaryTaskManagementStatusEnum.UnSettled;
                platform.Submit(temporaryTaskManagement);
                //响应
                return new CreateTemporaryTaskManagement.Response() { Id = temporaryTaskManagement.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateTemporaryTaskManagement.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
