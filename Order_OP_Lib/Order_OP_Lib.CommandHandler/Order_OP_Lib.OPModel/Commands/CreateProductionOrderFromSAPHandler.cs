using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events;
using Siemens.SimaticIT.SDK.Diagnostics.Common;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateProductionOrderFromSAPHandlerShell
    {
        /// <summary>
        /// SAP集成生产订单
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateProductionOrderFromSAP.Response CreateProductionOrderFromSAPHandler(CreateProductionOrderFromSAP command)
        {
            try
            {
                //1、查询生产订单是否存在
                var order_Id = Guid.Empty;
                var productionOrder = platform.Query<IProductionOrder>().Where(o => o.No == command.ProductionOrderParameterType.No).FirstOrDefault();
                //1-1、查询生产订单类型
                var type = platform.Query<IProductionOrderType>().Where(o => o.Name == command.Type).FirstOrDefault();
                //1-2、不存在创建生产订单
                if (productionOrder == null)
                {
                    var create_Order = platform.Create<IProductionOrder>();
                    create_Order.No = command.ProductionOrderParameterType.No;
                    if (type != null)
                        create_Order.ProductionOrderType_Id = type.Id;
                    create_Order.MaterialNId = command.ProductionOrderParameterType.MaterialNId;
                    create_Order.Qty = command.ProductionOrderParameterType.Qty;
                    create_Order.TurntoPlanWoQty = command.ProductionOrderParameterType.TurntoPlanWoQty;
                    create_Order.MRPController = command.ProductionOrderParameterType.MRPController;
                    create_Order.ProductionManager = command.ProductionOrderParameterType.ProductionManager;
                    create_Order.PlanStartDate = command.ProductionOrderParameterType.PlanStartDate;
                    create_Order.PlanEndDate = command.ProductionOrderParameterType.PlanEndDate;
                    create_Order.ReleaseDate = command.ProductionOrderParameterType.ReleaseDate;
                    create_Order.Creator = command.ProductionOrderParameterType.Creator;
                    create_Order.CreateDate = command.ProductionOrderParameterType.CreateDate;
                    create_Order.LastUpdatePerson = command.ProductionOrderParameterType.LastUpdatePerson;
                    create_Order.UpdateDate = command.ProductionOrderParameterType.UpdateDate;
                    create_Order.WarehouseNId = command.ProductionOrderParameterType.WarehouseNId;
                    create_Order.Note = command.ProductionOrderParameterType.Note;
                    create_Order.Status = new StatusType { StateMachineNId = "ProductionOrderLifecycle", StatusNId = command.Status };
                    create_Order.IsValid = true;
                    create_Order.IsBatch = command.ProductionOrderParameterType.IsBatch.Value;
                    create_Order.IsSerialized = command.ProductionOrderParameterType.IsSerialized.Value;
                    create_Order.CustomerDemand = command.ProductionOrderParameterType.CustomerDemand;
                    create_Order.ModificationOrderNo = command.ProductionOrderParameterType.ModificationOrderNo;
                    create_Order.NationalAllocationCode = command.ProductionOrderParameterType.NationalAllocationCode;
                    create_Order.OverDlvyAlwc = command.ProductionOrderParameterType.OverDlvyAlwc;
                    create_Order.RaiseCode = command.ProductionOrderParameterType.RaiseCode;
                    create_Order.RepairOrderNo = command.ProductionOrderParameterType.RepairOrderNo;
                    create_Order.RepairType = command.ProductionOrderParameterType.RepairType;
                    create_Order.SaleOrderNo = command.ProductionOrderParameterType.SaleOrderNo;
                    create_Order.SaleOrderProjectNo = command.ProductionOrderParameterType.SaleOrderProjectNo;
                    create_Order.Plant = command.ProductionOrderParameterType.Plant;

                    //无物料生产订单
                    if (!string.IsNullOrEmpty(command.ProductionOrderParameterType.MaterialNId))
                    {
                        var material = platform.ProjectionQuery<IMaterial>().Include("Properties").Where(o => o.NId == command.ProductionOrderParameterType.MaterialNId && o.IsCurrent).FirstOrDefault();

                        if (material == null)
                            throw new Exception("查询产品物料编码失败!【" + command.ProductionOrderParameterType.MaterialNId + "】");

                        var material_property = material.Properties.Where(o => o.NId == "PDM编码").FirstOrDefault();

                        create_Order.PDM_No = material_property?.PropertyValue;
                    }
                        
                    platform.Submit(create_Order);

                    order_Id = create_Order.Id;

                    //生产订单触发事件
                    var evt = new OnProductionOrderCreated() { Id = create_Order.Id };

                    var t1 = platform.FireEvent(evt, new EventEnvelope() {
                        UserField1 = create_Order.No,
                        UserField2 = create_Order.Creator,
                        UserField3 = create_Order.ProductionManager
                    });

                    platform.Tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Warning, "生产订单已创建...触发OnProductionOrderCreated事件【" + create_Order.No + "】");
                }
                //1-3、存在更新生产订单
                else
                {
                    //productionOrder.Status.StatusNId = command.Status;
                    if (type != null)
                        productionOrder.ProductionOrderType_Id = type.Id;
                    productionOrder.MaterialNId = command.ProductionOrderParameterType.MaterialNId;
                    productionOrder.Qty = command.ProductionOrderParameterType.Qty;
                    //productionOrder.TurntoPlanWoQty = command.ProductionOrderParameterType.TurntoPlanWoQty;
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
                    productionOrder.IsValid = true;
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
                    order_Id = productionOrder.Id;
                }
                //2、创建序列号信息
                var info_Resp = platform.CallCommand<CreateSerialNumberInfosFromSAP, CreateSerialNumberInfosFromSAP.Response>(new CreateSerialNumberInfosFromSAP { SerialNumberInfoParameterTypes = command.SerialNumberInfoParameterTypes });
                if (!info_Resp.Succeeded)
                    throw new Exception("集成创建序列号失败：" + info_Resp.Error.ErrorMessage);
                //3、创建关键工序信息
                var procedure_Resp = platform.CallCommand<CreateCriticalProceduresFromSAP, CreateCriticalProceduresFromSAP.Response>(new CreateCriticalProceduresFromSAP { CriticalProcedureParameterTypes = command.CriticalProcedureParameterTypes });
                if (!procedure_Resp.Succeeded)
                    throw new Exception("集成创建关键工序失败：" + procedure_Resp.Error.ErrorMessage);
                //4、创建组件清单信息
                var bill_Resp = platform.CallCommand<CreateBillOfComponentsFromSAP, CreateBillOfComponentsFromSAP.Response>(new CreateBillOfComponentsFromSAP {  BillOfComponentParameterTypes = command.BillOfComponentParameterTypes });
                if (!bill_Resp.Succeeded)
                    throw new Exception("集成创建组件清单失败：" + bill_Resp.Error.ErrorMessage);
                //响应
                return new CreateProductionOrderFromSAP.Response() { Id = order_Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateProductionOrderFromSAP.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
