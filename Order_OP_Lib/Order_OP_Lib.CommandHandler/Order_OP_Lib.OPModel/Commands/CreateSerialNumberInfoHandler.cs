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
    public partial class CreateSerialNumberInfoHandlerShell 
    {
        /// <summary>
        /// 创建序列号信息
        /// </summary>
        /// <param name="command">序列号信息</param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateSerialNumberInfo.Response CreateSerialNumberInfoHandler(CreateSerialNumberInfo command)
        {
            try
            {
                var serialNumberInfo = platform.Create<ISerialNumberInfo>();
                serialNumberInfo.ProductionOrderNo = command.ProductionOrderNo;
                serialNumberInfo.No = command.No;
                serialNumberInfo.IsValid = true;
                platform.Submit(serialNumberInfo);
                //响应

                return new CreateSerialNumberInfo.Response() { Id = serialNumberInfo.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateSerialNumberInfo.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
