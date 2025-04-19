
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
    public partial class DeleteCriticalProcedurePreCheckHandlerShell
    {
        /// <summary>
        /// 删除关键工序验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse DeleteCriticalProcedurePreCheckHandler(DeleteCriticalProcedure command)
        {
            var response = new PreCheckResponse();
            var criticalProcedures = platform.Query<ICriticalProcedure>().Where(o => command.Ids.Contains(o.Id)).ToList();
            if (criticalProcedures.Count() != command.Ids.Count())
            {
                response.SetError(-1, "Ids中包含了不存在的关键工序Id！");
                return response;
            }
            return response;
        }
    }
}
