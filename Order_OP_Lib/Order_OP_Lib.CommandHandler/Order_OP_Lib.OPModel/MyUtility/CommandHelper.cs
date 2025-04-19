using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events;
using Siemens.SimaticIT.U4DM.MasterData.FB_MS_BOP.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.UADM.MasterData.FB_MS_MAT.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Siemens.SimaticIT.UADM.OperationalData.FB_OP_MAT.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility
{
    public static class CommandHelper
    {
        public static void AfterDeleteOrAbortFlowCard(IUnifiedSdk platform, Guid workOrderId)
        {
            //根据流转卡查询生产订单
            //查询流转卡Facet
            var flowCard = platform.Query<IWorkOrder>().Include("Facets").Include("WorkOrderOperations").Include("ProducedMaterialItems").Where(o => o.Id == workOrderId).FirstOrDefault();
            var readFacet = flowCard.Facets.OfType<IFlowCardFct>().SingleOrDefault();
            //查询生产订单
            var productionOrder = platform.GetEntity<IProductionOrder>(readFacet.ProductionOrderId.Value);
            //更新生产订单
            //更新流转卡生产订单的转流转卡数量
            List<IProductionOrder> productionOrderImport = new List<IProductionOrder>();
            productionOrder.TurntoPlanWoQty = productionOrder.TurntoPlanWoQty - flowCard.InitialQuantity;
            if (productionOrder.TurntoPlanWoQty == 0)
                productionOrder.Status.StatusNId = "REL  PRC  CSER MANC SETC";
            productionOrderImport.Add(productionOrder);
            platform.BulkImport(productionOrderImport, new BulkImportOptions());

            //更新序列号状态(待补充)
            //查询序列号信息
            var numbers = platform.Query<ISerialNumberInfo>().Where(o => o.ProductionOrderNo == productionOrder.No);
            var DM_MaterialTrackingUnits = platform.Query<IDM_MaterialTrackingUnit>().Include("MaterialTrackingUnit");

            //查询流转卡序列号/批次号
            var code = string.Empty;
            var producedMaterialItem = flowCard.ProducedMaterialItems.FirstOrDefault();
            if (producedMaterialItem != null)
            {
                if (producedMaterialItem.DM_MaterialTrackingUnit.HasValue)
                {
                    var DM_MaterialTrackingUnit = DM_MaterialTrackingUnits.Where(o => o.Id == producedMaterialItem.DM_MaterialTrackingUnit.Value).FirstOrDefault();
                    code = DM_MaterialTrackingUnit.MaterialTrackingUnit.Code;
                }
            }
            //更新序列号状态
            if (!string.IsNullOrEmpty(code))
            {
                var numberInfo = numbers.Where(o => o.No == code).FirstOrDefault();
                if (numberInfo != null)
                {
                    numberInfo.IsUsed = false;
                    platform.Submit(numberInfo);

                }
            }
        }
        public static string GetFlowCardType(IUnifiedSdk platform, Guid productionOrderId, Guid productionTypeId)
        {
            string FlowCardType = string.Empty;

            var productionOrder = platform.GetEntity<IProductionOrder>(productionOrderId);
            var productionOrderType = platform.GetEntity<IProductionOrderType>(productionOrder.ProductionOrderType_Id.Value);
            var productionType = platform.GetEntity<IProductionType>(productionTypeId);

            //ERP生产管理者
            var ProductionManager = productionOrder.ProductionManager;
            //生产订单有无物料
            var MaterialNId = productionOrder.MaterialNId;
            //订单类型
            var ProductionOrderTypeName = productionOrderType.Name;
            //生产模式
            var ProductionTypeNId = productionType.NId;


            if (ProductionManager == "ZJ1")
            {
                if (string.IsNullOrEmpty(MaterialNId))
                {
                    if (ProductionOrderTypeName == "产品订单")
                    {
                        if (ProductionTypeNId == "Serialized")
                        {
                            FlowCardType = "1";
                        }
                    }
                    else if (ProductionOrderTypeName == "配件订单")
                    {
                        if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "2";
                        }
                    }
                    else if (ProductionOrderTypeName == "半成品订单")
                    {
                        if (ProductionTypeNId == "Serialized")
                        {
                            FlowCardType = "3";
                        }
                        else if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "4";
                        }
                    }
                }
                else
                {
                    if (ProductionOrderTypeName == "返修订单")
                    {
                        if (ProductionTypeNId == "Serialized")
                        {
                            FlowCardType = "5";
                        }
                        else if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "6";
                        }
                    }
                    else if (ProductionOrderTypeName == "其他")
                    {
                        if (ProductionTypeNId == "Serialized")
                        {
                            FlowCardType = "7";
                        }
                        else if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "8";
                        }
                    }
                }
            }
            else if (ProductionManager == "ZJ2" || ProductionManager == "ZT1")
            {
                if (string.IsNullOrEmpty(MaterialNId))
                {
                    if (ProductionOrderTypeName == "产品订单")
                    {
                        if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "9";
                        }
                    }
                    else if (ProductionOrderTypeName == "半成品订单")
                    {
                        if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "10";
                        }
                    }
                }
                else
                {
                    if (ProductionOrderTypeName == "返修订单")
                    {
                        if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "11";
                        }
                    }
                    else if (ProductionOrderTypeName == "其他")
                    {
                        if (ProductionTypeNId == "FullQuantity")
                        {
                            FlowCardType = "12";
                        }
                    }
                }
            }


            return FlowCardType;
        }


        ///// <summary>
        ///// 验证当前用户是否为流转卡生产班组的班组长
        ///// </summary>
        ///// <param name="platform"></param>
        ///// <param name="flowCardId"></param>
        ///// <returns></returns>
        //public static bool CheckUserIsTeamLeader(IUnifiedSdkPreCheck platform, Guid flowCardId, string user)
        //{
        //    List<string> teamLeaders = new List<string>();
        //    var team = SearchTeamByFlowCard(platform, flowCardId);
        //    var teamUsers = platform.ProjectionQuery<ITeamUserAssociation>().Include("Facets").Where(o => o.Team_Id == team.Id).ToList();
        //    foreach (var teamUser in teamUsers)
        //    {
        //        var facet = teamUser.Facets.OfType<ITeamUserAssociationFct>().SingleOrDefault();
        //        if (facet != null && facet.IsLeader == true)
        //        {
        //            teamLeaders.Add(teamUser.User);
        //        }
        //    }

        //    if (teamLeaders.Contains(user))
        //        return true;
        //    else
        //        return false;
        //}
        ///// <summary>
        ///// 查询流转卡生产班组
        ///// </summary>
        ///// <param name="platform"></param>
        ///// <param name="flowCardId"></param>
        ///// <returns></returns>
        //public static ITeam SearchTeamByFlowCard(IUnifiedSdkPreCheck platform, Guid flowCardId)
        //{
        //    var flowCard = platform.Query<IWorkOrder>().Include("Facets").Where(o => o.Id == flowCardId).FirstOrDefault();
        //    var flowCard_facet = flowCard.Facets.OfType<IFlowCardFct>().SingleOrDefault();
        //    var teamNId = flowCard_facet.TeamNId;
        //    return platform.ProjectionQuery<ITeam>().Where(o => o.NId == teamNId).FirstOrDefault();
        //}
    }
}
