
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class DeleteSerialNumberInfoPreCheckHandlerShell
    {
        /// <summary>
        /// 删除序列信息验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse DeleteSerialNumberInfoPreCheckHandler(DeleteSerialNumberInfo command)
        {
            var response = new PreCheckResponse();
            var serialNumberInfos = platform.Query<ISerialNumberInfo>().Where(o => command.Ids.Contains(o.Id)).ToList();
            if (serialNumberInfos.Count() != command.Ids.Count())
            {
                response.SetError(-1, "Ids中包含了不存在的序列信息Id！");
                return response;
            }
            return response;
        }
    }
}
