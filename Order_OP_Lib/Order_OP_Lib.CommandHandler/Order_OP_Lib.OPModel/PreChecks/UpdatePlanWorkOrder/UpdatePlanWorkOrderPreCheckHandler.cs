
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.MasterData.MatTool.MSModel.DataModel.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdatePlanWorkOrderPreCheckHandlerShell
    {
        /// <summary>
        /// 更新生产工单验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse UpdatePlanWorkOrderPreCheckHandler(UpdatePlanWorkOrder command)
        {
            var response = new PreCheckResponse();
            var productionOrder = platform.Query<IProductionOrder>().Where(o => o.Id == command.PlanWorkOrderParameterType.ProductionOrderId).FirstOrDefault();
            if (productionOrder == null)
            {
                response.SetError(-1, $"生产订单 <{command.PlanWorkOrderParameterType.ProductionOrderId}> 不存在！");
                return response;
            }
            var material = platform.ProjectionQuery<IMaterial>().Where(o => o.NId == command.PlanWorkOrderParameterType.MaterialNId && o.IsCurrent);
            if (material == null)
            {
                response.SetError(-1, $"物料 <{command.PlanWorkOrderParameterType.MaterialNId}> 不存在！");
                return response;
            }
            if (command.PlanWorkOrderParameterType.FinishedQty > command.PlanWorkOrderParameterType.Qty)
            {
                response.SetError(-1, $"完成数量大于工单数量！");
                return response;
            }
            var team = platform.ProjectionQuery<ITeam>().Where(o => o.NId == command.PlanWorkOrderParameterType.TeamNId);
            if (team == null)
            {
                response.SetError(-1, $"班组 <{command.PlanWorkOrderParameterType.TeamNId}> 不存在！");
                return response;
            }
            return response;
        }
    }
}
