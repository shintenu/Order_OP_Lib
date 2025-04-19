using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events;
using Siemens.SimaticIT.SDK.Diagnostics.Common;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateProductionOrderHandlerShell 
    {
        /// <summary>
        /// 创建生产订单
        /// </summary>
        /// <param name="command"></param>
        /// <returns>生产订单</returns>
        [HandlerEntryPoint]
        private CreateProductionOrder.Response CreateProductionOrderHandler(CreateProductionOrder command)
        {
            try
            {
                var productionOrder = platform.Create<IProductionOrder>();
                productionOrder.No = command.ProductionOrderParameterType.No;
                productionOrder.ProductionOrderType_Id = command.ProductionOrderParameterType.ProductionOrderTypeId;
                productionOrder.MaterialNId = command.ProductionOrderParameterType.MaterialNId;
                productionOrder.Qty = command.ProductionOrderParameterType.Qty;
                productionOrder.TurntoPlanWoQty = command.ProductionOrderParameterType.TurntoPlanWoQty;
                productionOrder.MRPController = command.ProductionOrderParameterType.MRPController;
                productionOrder.ProductionManager = command.ProductionOrderParameterType.ProductionManager;
                productionOrder.PlanStartDate = command.ProductionOrderParameterType.PlanStartDate;
                productionOrder.PlanEndDate = command.ProductionOrderParameterType.PlanEndDate;
                productionOrder.ReleaseDate = command.ProductionOrderParameterType.ReleaseDate;
                productionOrder.Creator = command.ProductionOrderParameterType.Creator;
                productionOrder.CreateDate = command.ProductionOrderParameterType.CreateDate;
                productionOrder.LastUpdatePerson = command.ProductionOrderParameterType.LastUpdatePerson;
                productionOrder.UpdateDate = command.ProductionOrderParameterType.UpdateDate;
                productionOrder.WarehouseNId = command.ProductionOrderParameterType.WarehouseNId;
                productionOrder.Note = command.ProductionOrderParameterType.Note;
                productionOrder.Status = new StatusType { StateMachineNId = "ProductionOrderLifecycle", StatusNId = "Created" };
                productionOrder.IsValid = command.ProductionOrderParameterType.IsValid;
                productionOrder.IsBatch = command.ProductionOrderParameterType.IsBatch.Value;
                productionOrder.IsSerialized = command.ProductionOrderParameterType.IsSerialized.Value;
                productionOrder.CustomerDemand = command.ProductionOrderParameterType.CustomerDemand;
                productionOrder.ModificationOrderNo = command.ProductionOrderParameterType.ModificationOrderNo;
                productionOrder.NationalAllocationCode = command.ProductionOrderParameterType.NationalAllocationCode;
                productionOrder.OverDlvyAlwc = command.ProductionOrderParameterType.OverDlvyAlwc;
                productionOrder.RaiseCode = command.ProductionOrderParameterType.RaiseCode;
                productionOrder.RepairOrderNo = command.ProductionOrderParameterType.RepairOrderNo;
                productionOrder.RepairType = command.ProductionOrderParameterType.RepairType;
                productionOrder.SaleOrderNo = command.ProductionOrderParameterType.SaleOrderNo;
                productionOrder.SaleOrderProjectNo = command.ProductionOrderParameterType.SaleOrderProjectNo;
                productionOrder.Plant = command.ProductionOrderParameterType.Plant;

                //无物料生产订单
                if (!string.IsNullOrEmpty(command.ProductionOrderParameterType.MaterialNId))
                {
                    var material = platform.ProjectionQuery<IMaterial>().Include("Properties").Where(o => o.NId == command.ProductionOrderParameterType.MaterialNId && o.IsCurrent).FirstOrDefault();

                    if (material == null)
                        throw new Exception("查询产品物料编码失败!【" + command.ProductionOrderParameterType.MaterialNId + "】");
                    var material_property = material.Properties.Where(o => o.NId == "PDM编码").FirstOrDefault();
                    productionOrder.PDM_No = material_property?.PropertyValue;
                }

                platform.Submit(productionOrder);

                //生产订单触发事件
                var evt = new OnProductionOrderCreated() { Id = productionOrder.Id };

                var t1 = platform.FireEvent(evt, new EventEnvelope() { UserField1 = productionOrder.No ,UserField2 = productionOrder.Creator,UserField3 = productionOrder.ProductionManager});

                platform.Tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Warning, "生产订单已创建...触发OnProductionOrderCreated事件【" + productionOrder.No + "】");

                //platform.FireEvent(evt, new EventEnvelope() { UserField1 = productionOrder.No });

                //响应
                return new CreateProductionOrder.Response() { Id = productionOrder.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateProductionOrder.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
