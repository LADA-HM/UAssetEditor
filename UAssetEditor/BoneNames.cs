using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UAssetAPI;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;
using UAssetAPI.UnrealTypes;

namespace UAssetEditor
{
    public static class BoneNames
    {
        // 复制BoneNames属性值
        public static void CopyBoneNames(ArrayPropertyData sourceBoneNames, ArrayPropertyData targetBoneNames, UAsset targetAsset)
        {
            var nameMap = targetAsset.GetNameMapIndexList();
            var temp = targetBoneNames.Value[0];
            var res = new List<PropertyData>();
            foreach (NamePropertyData item in sourceBoneNames.Value)
            {
                var sub = (PropertyData)temp.Clone();
                try
                {
                    var index = targetAsset.SearchNameReference(new FString(item.RawValue.ToString()));
                    sub.RawValue = new FName(targetAsset, index);
                    res.Add((PropertyData)sub.Clone());
                }
                catch (NameMapOutOfRangeException ex) {
                    throw new Exception($"目标文件缺少了源文件骨骼数据{item.RawValue.ToString()}，检查是否改动了骨骼数据，err:{ex.ToString()}");
                }

            }
            targetBoneNames.Value = res.ToArray();
        }
    }
}
