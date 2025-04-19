using Siemens.SimaticIT.U4DM.OperationalData.IdGenerate.OPModel.Commands;
using Siemens.SimaticIT.U4DM.OperationalData.IdGenerate.OPModel.DataModel;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility
{
    public static class NumberHelper
    {
        public static string GenerateSerialNumber(IUnifiedSdk platform, string materialNId)
        {
            var template = platform.Query<ITemplate>().Where(o => o.NId == "SerialNumberTemplate").FirstOrDefault();

            if (template == null)
                throw new Exception("序列号标识符模板不存在！请联系管理员...");

            ResetTemplate(platform, template);

            var GenerateSerialNumberCodeInstance = new GenerateSerialNumberCode
            {
                MaterialId = materialNId,
                TemplateId = template.Id
            };
            var resp = platform.CallCommand<GenerateSerialNumberCode, GenerateSerialNumberCode.Response>(GenerateSerialNumberCodeInstance);

            if (!resp.Succeeded)
                throw new Exception("序列号生成失败！"+ resp.Error.ErrorMessage);

            return resp.SerialNumberCode;
        }

        public static string GenerateNumber(IUnifiedSdk platform, object obj)
        {
            Type t = obj.GetType();
            var className = t.Name.Split('_')[0];

            var propertyName = string.Empty;
            var properties = t.GetProperties();
            if (properties.Where(o => o.Name == "No").Count() > 0)
                propertyName = "No";
            else if (properties.Where(o => o.Name == "NId").Count() > 0)
                propertyName = "NId";
            else
                throw new Exception(className + "不存在No或NId属性，无法查询对应编号模板！");

            var templateNId = className + "_" + propertyName;

            var template = platform.Query<ITemplate>().Where(o => o.NId == templateNId).FirstOrDefault();

            if (template == null)
                throw new Exception(templateNId + "编号模板不存在！");

            ResetTemplate(platform, template);

            var GenerateSerialNumberCodeInstance = new GenerateSerialNumberCode
            {
                MaterialId = "AAA",
                TemplateId = template.Id
            };
            var resp = platform.CallCommand<GenerateSerialNumberCode, GenerateSerialNumberCode.Response>(GenerateSerialNumberCodeInstance);

            if (!resp.Succeeded)
                throw new Exception(templateNId + "编码生成失败！");

            return resp.SerialNumberCode;
        }

        private static void ResetTemplate(IUnifiedSdk platform, ITemplate template)
        {
            var templateBlocks = platform.Query<ITemplateBlock>().Where(o => o.Template_Id == template.Id);
            //查询自增量（类型为Inc）
            var templateBlocks_Inc = templateBlocks.Where(o => o.BlockType == "Inc");
            //获取自增量的最后更新时间
            var lastUpdateTime = templateBlocks_Inc.FirstOrDefault().LastUpdatedOn;
            //获取当前时间
            DateTime now = DateTime.Now;
            List<ITemplateBlock> updateTemplateBlocks = new List<ITemplateBlock>();
            StringBuilder Old = new StringBuilder();
            StringBuilder New = new StringBuilder();
            foreach (var block in templateBlocks)
            {
                switch (block.BlockType)
                {
                    case "Yr":
                        Old.Append(lastUpdateTime.Year.ToString());
                        New.Append(now.Year.ToString());
                        break;
                    case "Mon":
                        Old.Append(lastUpdateTime.Month.ToString());
                        New.Append(now.Month.ToString());
                        break;
                    case "Day":
                        Old.Append(lastUpdateTime.Day.ToString());
                        New.Append(now.Day.ToString());
                        break;
                    default:
                        break;
                }
            }
            if (Old.ToString() != New.ToString())
            {
                var BeginIdTemplateEditing = new BeginIdTemplateEditing
                {
                    TemplateId = template.Id
                };
                var beginResp = platform.CallCommand<BeginIdTemplateEditing, BeginIdTemplateEditing.Response>(BeginIdTemplateEditing);
                if (!beginResp.Succeeded)
                    throw new Exception(beginResp.Error.ErrorMessage);
                foreach (var block in templateBlocks_Inc)
                {
                    var UpdateTemplateBlock = new UpdateTemplateBlock
                    {
                        BlockInfo = new Siemens.SimaticIT.U4DM.OperationalData.IdGenerate.OPModel.Types.IdTemplateBlockInfoParameterType
                        {
                            ExtendedYear = block.ExtendedYear,
                            NextValue = 1,
                            NumDigits = block.NumDigits,
                            Separator = block.Separator,
                            Sequence = block.Sequence,
                            ZeroPadding = block.ZeroPadding
                        },
                        Id = block.Id
                    };

                    var updateResp = platform.CallCommand<UpdateTemplateBlock, UpdateTemplateBlock.Response>(UpdateTemplateBlock);
                    if (!updateResp.Succeeded)
                        throw new Exception(updateResp.Error.ErrorMessage);
                }
                var EndIdTemplateEditing = new EndIdTemplateEditing
                {
                    TemplateId = template.Id
                };
                var endResp = platform.CallCommand<EndIdTemplateEditing, EndIdTemplateEditing.Response>(EndIdTemplateEditing);
                if (!endResp.Succeeded)
                    throw new Exception(endResp.Error.ErrorMessage);
            }
        }

        public static string GenerateBatchId(IUnifiedSdk platform, Guid DM_Material, string MaterialNId)
        {
            var templateType = platform.Query<ITemplateType>().Where(o => o.NId == "MaterialBatchId").FirstOrDefault();

            if (templateType == null)
                throw new Exception("不存在 <MaterialBatchId> 标识符模板类型，无法查询对应批次号模板！");

            //物料绑定的标识符模板
            var templateToMaterialPlants = platform.Query<ITemplateToMaterialPlant>().Where(o => o.DM_Material == DM_Material).Include("Template").ToList();

            //批次模板
            var templateToMaterialPlant = templateToMaterialPlants.Where(o => o.Template.TemplateType_Id == templateType.Id).FirstOrDefault();

            if (templateToMaterialPlant == null)
                throw new Exception(MaterialNId + "尚未绑定 <MaterialBatchId> 类型的标识符模板！");

            ResetTemplate(platform, templateToMaterialPlant.Template);

            var GenerateMaterialBatchIdInstance = new GenerateMaterialBatchId
            {
                MaterialId = MaterialNId,
                TemplateId = templateToMaterialPlant.Template.Id
            };
            var resp = platform.CallCommand<GenerateMaterialBatchId, GenerateMaterialBatchId.Response>(GenerateMaterialBatchIdInstance);

            if (!resp.Succeeded)
                throw new Exception("物料批次编码生成失败！");

            return resp.MaterialBatchId;
        }
    }
}
