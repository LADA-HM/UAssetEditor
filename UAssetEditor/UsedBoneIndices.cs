using UAssetAPI;
using UAssetAPI.PropertyTypes.Objects;

namespace UAssetEditor
{
    public static class UsedBoneIndices
    {
        // 复制UsedBoneIndices属性值
        public static void CopyUsedBoneIndices(ArrayPropertyData sourceUsedBoneIndicesData, ArrayPropertyData targetUsedBoneIndicesData)
        {
            Helper.CopyArrayPropertyData(sourceUsedBoneIndicesData, targetUsedBoneIndicesData);
        }
    }
}
