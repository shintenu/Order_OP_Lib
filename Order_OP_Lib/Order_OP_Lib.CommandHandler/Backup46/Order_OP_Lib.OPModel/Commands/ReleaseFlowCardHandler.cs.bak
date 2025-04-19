using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Commands;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;
using Siemens.SimaticIT.U4DM.MasterData.FB_MS_BOP.MSModel.DataModel.ProjectionModel;
using Xunsheng.Mom.ZMKG.MasterData.FileInfo_MS_Lib.MSModel.DataModel.ProjectionModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.MasterData.FileInfo_MS_Lib.MSModel.Types.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class ReleaseFlowCardHandlerShell
    {
        /// <summary>
        /// 发布流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private ReleaseFlowCard.Response ReleaseFlowCardHandler(ReleaseFlowCard command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;
                //查询流转卡信息
                var workOrder = platform.GetEntity<IWorkOrder>(command.Id);
                //var workOrder = platform.Query<IWorkOrder>().Include("Facets").Where(o => o.Id == command.Id).FirstOrDefault();
                //var wo_fct = workOrder.Facets.OfType<IFlowCardFct>().FirstOrDefault();
                //调用U4DM本身的发布流转卡接口
                List<ReleaseWorkOrderParameterType> parameterTypeList = new List<ReleaseWorkOrderParameterType>();
                var ReleaseWorkOrderParameterType = new ReleaseWorkOrderParameterType
                {
                    WorkOrderNId = workOrder.NId,
                    WorkOrderId = workOrder.Id
                };
                parameterTypeList.Add(ReleaseWorkOrderParameterType);
                var ReleaseWorkOrder = new ReleaseWorkOrder
                {
                    ReleaseWorkOrderDetails = parameterTypeList
                };
                var resp = platform.CallCommand<ReleaseWorkOrder, ReleaseWorkOrder.Response>(ReleaseWorkOrder);
                if (!resp.Succeeded)
                    throw new Exception("发布流转卡失败！" + resp.Error.ErrorMessage);

                var workOrderOperations = platform.Query<IWorkOrderOperation>().Where(o => o.WorkOrder_Id == workOrder.Id).ToList();
                //查询OperationIds
                //查询流转卡下所有的工序信息
                var operationIds = workOrderOperations.Select(o => o.Operation).ToList();
                //查询WorkOrderOperationIds
                var workOrderOperationIds = workOrderOperations.Select(o => o.Id).ToList();
                //if(workOrderOperations.Count()==0)
                //    throw new Exception("流转卡{"+workOrder.NId+"}暂无工序");

                //查询工序下的所有工序物料模板以及工序物料实例化
                //查询工序物料模板---根据工序OperationId查询物料模板
                var materialSpecifications = platform.ProjectionQuery<IMaterialSpecification>().Include("Facets").Where(o => operationIds.Contains(o.Operation_Id)).ToList();
                //查询物料模板Ids
                var speIds = materialSpecifications.Select(o => o.Id).ToList();
                var spe_Facets = platform.ProjectionQuery<ITCM2ImportMaterialSpecificationFct>().Where(o => speIds.Contains(o.MaterialSpecification_Id.Value)).ToList();

                //查询工序物料实例化---根据WorkOrderOperationId查询工序物料实例化
                var toBeConsumedMaterials = platform.Query<IToBeConsumedMaterial>().Include("Facets").Where(o => workOrderOperationIds.Contains(o.WorkOrderOperation_Id.Value)).ToList();


                //判断是否为自动创建工艺
                bool IsAutoBoP = false;
                var bop = platform.ProjectionQuery<IAsPlannedBOP>().Include("Facets").Where(o => o.Id == workOrder.AsPlanned.Value).FirstOrDefault();
                var bop_fct = bop.Facets.OfType<IBoP_Fct>().FirstOrDefault();
                if (bop_fct != null && bop_fct.Type == BoPTypeEnum.Auto) IsAutoBoP = true;


                //匹配模板和实例化，将模板Fct序号赋值给实例化
                //循环WorkOrderOperation
                foreach (var wop in workOrderOperations)
                {
                    var materialSpes = materialSpecifications.Where(o => o.Operation_Id == wop.Operation).ToList();
                    var toBeMaterials = toBeConsumedMaterials.Where(o => o.WorkOrderOperation_Id == wop.Id).ToList();
                    //查询Facet，匹配赋值
                    foreach (var toBeMat in toBeMaterials)
                    {
                        var materialSpe = materialSpes.Where(o => o.DM_MaterialId == toBeMat.MaterialDefinition).FirstOrDefault();
                        //查询工序物料模板Fct
                        var spe_Facet = spe_Facets.Where(o => o.MaterialSpecification_Id == materialSpe.Id).FirstOrDefault();
                        //var toBeMaterial = toBeMaterials.Where(o => o.MaterialDefinition == spe.DM_MaterialId).FirstOrDefault();
                        //查询工序物料实例化Fct，创建Fct
                        var toBeMaterialFacet = toBeMat.Facets.OfType<IToBeConsumedMaterialFct>().SingleOrDefault();
                        if (toBeMaterialFacet == null)
                        {
                            var createToBeMaterialFacet = platform.Create<IToBeConsumedMaterialFct>();
                            createToBeMaterialFacet.Sequence = spe_Facet != null ? spe_Facet.Sequence : null;
                            toBeMat.Facets.Add(createToBeMaterialFacet);

                        }
                        if (IsAutoBoP)
                        {
                            toBeMat.Quantity = toBeMat.Quantity / workOrder.InitialQuantity.Value;
                        }


                        platform.Submit(toBeMat);
                    }

                }
                //响应
                return new ReleaseFlowCard.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new ReleaseFlowCard.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
