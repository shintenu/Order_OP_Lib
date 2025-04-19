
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

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdateProductionOrderPreCheckHandlerShell
    {
        /// <summary>
        /// 更新生产订单验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse UpdateProductionOrderPreCheckHandler(UpdateProductionOrder command)
        {
            var response = new PreCheckResponse();
            var productionOrder = platform.Query<IProductionOrder>().Where(o => o.No == command.ProductionOrderParameterType.No).FirstOrDefault();
            if (productionOrder != null && productionOrder.Id != command.Id) 
            {
                response.SetError(-1, $"生产订单号 <{command.ProductionOrderParameterType.No}> 已存在！");
                return response;
            }
            var productionOrderType = platform.Query<IProductionOrderType>().Where(o => o.Id == command.ProductionOrderParameterType.ProductionOrderTypeId);
            if (productionOrderType == null)
            {
                response.SetError(-1, $"生产订单类型Id <{command.ProductionOrderParameterType.ProductionOrderTypeId}> 不存在！");
                return response;
            }
            var material = platform.ProjectionQuery<IMaterial>().Where(o => o.NId == command.ProductionOrderParameterType.MaterialNId && o.IsCurrent);
            if (material == null)
            {
                response.SetError(-1, $"物料 <{command.ProductionOrderParameterType.MaterialNId}> 不存在！");
                return response;
            }
            if (command.ProductionOrderParameterType.TurntoPlanWoQty > command.ProductionOrderParameterType.Qty)
            {
                response.SetError(-1, $"已转工单数量大于订单计划数量！");
                return response;
            }
            if (string.IsNullOrEmpty(command.ProductionOrderParameterType.Creator))
            {
                response.SetError(-1, $"创建人不能为空！");
                return response;
            }
            if (string.IsNullOrEmpty(command.ProductionOrderParameterType.WarehouseNId))
            {
                response.SetError(-1, $"库存地点不能为空！");
                return response;
            }
            return response;
        }
    }
}
