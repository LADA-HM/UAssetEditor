// See https://aka.ms/new-console-template for more information
using UAssetAPI.UnrealTypes;
using UAssetAPI;
using UAssetAPI.Unversioned;
using UAssetAPI.ExportTypes;
using UAssetAPI.PropertyTypes.Objects;
using UAssetEditor;
using System.IO;
using System.Net.Http.Json;
using System.Text;

// TODOLIST:
// 1. 直接clone对象会出现fname问题，导致代码必须使用大量循环处理初始值
// 2. 存在循环遗漏的情况

var usmap = new Usmap(Path.Combine("Assets", "mmo.usmap"));

var sourceAssetPath = Path.Combine("Assets", "source", "WUCH_NvJuan_Jacket.uasset");
var sourceAsset = new UAsset(sourceAssetPath, EngineVersion.VER_UE5_1, usmap);

var targetAssetPath = Path.Combine("Assets", "target", "WUCH_NvJuan_Jacket.uasset");
var targetAsset = new UAsset(targetAssetPath, EngineVersion.VER_UE5_1, usmap);

var lodConvertMap = new Dictionary<string, string>() 
{
    //{ "qunzi_1", "qunzi_0"},
    { "xiuzi_0", "xiuzi_0"},
    { "shangyi_1", "shangyi_3"},
    { "piaodai_0", "piaodai_1"},
};

foreach(var kvp in lodConvertMap)
{
    var sourceLodData = getData(sourceAsset, kvp.Key, "LodData");
    var targetLodData = getData(targetAsset, kvp.Value, "LodData");

    LodData.CopyVertices(sourceLodData, targetLodData);
    LodData.CopyNormals(sourceLodData, targetLodData);
    LodData.CopyIndices(sourceLodData, targetLodData);
    LodData.CopyWeightMaps(sourceLodData, targetLodData);
    LodData.CopyBoneData(sourceLodData, targetLodData);

    var sourceUsedBoneNamesData = getData(sourceAsset, kvp.Key, "UsedBoneNames");
    var targetUsedBoneNamesData = getData(targetAsset, kvp.Value, "UsedBoneNames");
    
    BoneNames.CopyBoneNames((ArrayPropertyData)sourceUsedBoneNamesData, (ArrayPropertyData)targetUsedBoneNamesData, targetAsset);

    var sourceUsedBoneIndicesData = getData(sourceAsset, kvp.Key, "UsedBoneIndices");
    var targetUsedBoneIndicesData = getData(targetAsset, kvp.Value, "UsedBoneIndices");
    Helper.CopyArrayPropertyData((ArrayPropertyData)sourceUsedBoneIndicesData, (ArrayPropertyData)targetUsedBoneIndicesData);
}
targetAsset.UseSeparateBulkDataFiles = false;
var resultAssetPath = Path.Combine("Assets", "result", "test.uasset");
File.WriteAllText(Path.Combine("Assets", "result", "test.json"), targetAsset.SerializeJson(isFormatted: true), Encoding.UTF8);
targetAsset.Write(resultAssetPath);

PropertyData getData(UAsset asset, string ClothingAssetCommonName, string propertynName)
{
    foreach (Export exp in asset.Exports)
    {
        if (Helper.StringsEqual(exp.GetExportClassType().Value.Value, "ClothingAssetCommon") && Helper.StringsEqual(exp.ObjectName.ToString(), ClothingAssetCommonName))
        {
            if (exp is NormalExport normalExport)
            {
                foreach (var data in normalExport.Data)
                {
                    if (Helper.StringsEqual(data.Name.Value.Value, propertynName))
                    {
                        return data;
                    }
                }
            }

            break;
        }
    }
    throw new Exception($"{asset.FilePath} LodData {ClothingAssetCommonName} nod found");
}
