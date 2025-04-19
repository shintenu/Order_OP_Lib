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
    public partial class UpdateSerialNumberInfoHandlerShell 
    {
        /// <summary>
        /// 更新序列号信息
        /// </summary>
        /// <param name="command"></param>
        /// <returns>序列号信息</returns>
        [HandlerEntryPoint]
        private UpdateSerialNumberInfo.Response UpdateSerialNumberInfoHandler(UpdateSerialNumberInfo command)
        {
            try
            {
                var serialNumberInfo = platform.GetEntity<ISerialNumberInfo>(command.Id);
                if (serialNumberInfo == null) return null;
                serialNumberInfo.ProductionOrderNo = command.ProductionOrderNo;
                serialNumberInfo.No = command.No;
                platform.Submit(serialNumberInfo);
                //响应
                return new UpdateSerialNumberInfo.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdateSerialNumberInfo.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
