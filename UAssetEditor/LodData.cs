using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;
using UAssetAPI.UnrealTypes;

namespace UAssetEditor
{
    public static class LodData
    {
        // 复制Vertices属性值
        public static void CopyVertices(PropertyData sourceLodData, PropertyData targetLodData)
        {
            var sourceVerticesEnumerator = handleLODData(sourceLodData, "Vertices", prop => (ArrayPropertyData)((ArrayPropertyData)prop));
            var targetVerticesEnumerator = handleLODData(targetLodData, "Vertices", prop => ((ArrayPropertyData)prop));

            if (sourceVerticesEnumerator.Count() != targetVerticesEnumerator.Count())
            {
                throw new Exception("LodData sourceVerticesEnumerator.Count() != targetVerticesEnumerator.Count()");
            }

            var sourceVerticesIterator = sourceVerticesEnumerator.GetEnumerator();
            var targetVerticesIterator = targetVerticesEnumerator.GetEnumerator();

            while (sourceVerticesIterator.MoveNext() && targetVerticesIterator.MoveNext())
            {
                var sourceVertices = (ArrayPropertyData)sourceVerticesIterator.Current;
                var targetVertices = (ArrayPropertyData)targetVerticesIterator.Current;

                //if (sourceVertices.Value.Length != targetVertices.Value.Length)
                //{
                //    throw new Exception("Vertices sourceVertices.Value.Length != targetVertices.Value.Length");
                //}
                Helper.CopyArrayPropertyData(sourceVertices, targetVertices);
                Console.WriteLine("copy Vertices success");
            }
        }

        // 复制Normals属性值
        public static void CopyNormals(PropertyData sourceLodData, PropertyData targetLodData)
        {
            var sourceNormalsEnumerator = handleLODData(sourceLodData, "Normals", prop => (ArrayPropertyData)((ArrayPropertyData)prop).Clone());
            var targetNormalsEnumerator = handleLODData(targetLodData, "Normals", prop => ((ArrayPropertyData)prop));

            if (sourceNormalsEnumerator.Count() != targetNormalsEnumerator.Count())
            {
                throw new Exception("LodData sourceNormalsEnumerator.Count() != targetNormalsEnumerator.Count()");
            }

            var sourceNormalsIterator = sourceNormalsEnumerator.GetEnumerator();
            var targetNormalsIterator = targetNormalsEnumerator.GetEnumerator();

            while (sourceNormalsIterator.MoveNext() && targetNormalsIterator.MoveNext())
            {
                var sourceNormals = (ArrayPropertyData)sourceNormalsIterator.Current;
                var targetNormals = (ArrayPropertyData)targetNormalsIterator.Current;

                //if (sourceNormals.Value.Length != targetNormals.Value.Length)
                //{
                //    throw new Exception("Normals sourceNormals.Value.Length != targetNormals.Value.Length");
                //}
                Helper.CopyArrayPropertyData(sourceNormals, targetNormals);
                Console.WriteLine("copy Normals success");
            }
        }

        // 复制Indices属性值
        public static void CopyIndices(PropertyData sourceLodData, PropertyData targetLodData)
        {
            var sourceIndicesEnumerator = handleLODData(sourceLodData, "Indices", prop => (ArrayPropertyData)((ArrayPropertyData)prop).Clone());
            var targetIndicesEnumerator = handleLODData(targetLodData, "Indices", prop => ((ArrayPropertyData)prop));

            if (sourceIndicesEnumerator.Count() != targetIndicesEnumerator.Count())
            {
                throw new Exception("LodData sourceIndicesEnumerator.Count() != targetIndicesEnumerator.Count()");
            }

            var sourceIndicesIterator = sourceIndicesEnumerator.GetEnumerator();
            var targetIndicesIterator = targetIndicesEnumerator.GetEnumerator();

            while (sourceIndicesIterator.MoveNext() && targetIndicesIterator.MoveNext())
            {
                var sourceIndices = (ArrayPropertyData)sourceIndicesIterator.Current;
                var targetIndices = (ArrayPropertyData)targetIndicesIterator.Current;

                //if (sourceIndices.Value.Length != targetIndices.Value.Length)
                //{
                //    throw new Exception("Indices sourceIndices.Value.Length != targetIndices.Value.Length");
                //}
                Helper.CopyArrayPropertyData(sourceIndices, targetIndices);
                Console.WriteLine("copy Indices success");
            }
        }



        // 复制WeightMaps属性值
        public static void CopyWeightMaps(PropertyData sourceLodData, PropertyData targetLodData)
        {
            var sourceWeightMapsEnumerator = handleLODData(sourceLodData, "WeightMaps", prop => (MapPropertyData)((MapPropertyData)prop).Clone());
            var targetWeightMapsEnumerator = handleLODData(targetLodData, "WeightMaps", prop => ((MapPropertyData)prop));

            if (sourceWeightMapsEnumerator.Count() != targetWeightMapsEnumerator.Count())
            {
                throw new Exception("LodData sourceWeightMapsEnumerator.Count() != targetWeightMapsEnumerator.Count()");
            }

            var sourceWeightMapsIterator = sourceWeightMapsEnumerator.GetEnumerator();
            var targetWeightMapsIterator = targetWeightMapsEnumerator.GetEnumerator();

            while (sourceWeightMapsIterator.MoveNext() && targetWeightMapsIterator.MoveNext())
            {
                var sourceWeightMaps = (MapPropertyData)sourceWeightMapsIterator.Current;
                var targetWeightMaps = (MapPropertyData)targetWeightMapsIterator.Current;

                //if (sourceWeightMaps.Value.Length != targetWeightMaps.Value.Length)
                //{
                //    throw new Exception("WeightMaps sourceWeightMaps.Value.Length != targetWeightMaps.Value.Length");
                //}
                sourceWeightMaps.Name.Value = new FString("WeightMaps");
                var tempKey = targetWeightMaps.Value.Keys.First();
                var tempValue = (StructPropertyData)targetWeightMaps.Value.Values.First();
                
                var res = new TMap<PropertyData, PropertyData>();
                targetWeightMaps.Value.Values.ToList()[0] = sourceWeightMaps.Value.Values.ToList()[0];

                var count = 0;
                foreach (var item in sourceWeightMaps.Value)
                {
                    var subKey = (PropertyData)tempKey.Clone();
                    var subValue = (StructPropertyData)tempValue.Clone();

                    subKey.RawValue = item.Key.RawValue;

                    var target1 = ((ArrayPropertyData)subValue.Value[0]);
                    var source1 = (ArrayPropertyData)((StructPropertyData)item.Value).Value[0];
                    var temp1 = target1.Value[0];
                    var res1 = new List<PropertyData>();
                    foreach (var item1 in source1.Value)
                    {
                        var sub1 = (PropertyData)temp1.Clone();
                        ((FloatPropertyData)sub1).Value = ((FloatPropertyData)item1).Value;
                        res1.Add((PropertyData)sub1.Clone());
                    }
                    target1.Value = res1.ToArray();

                    //Helper.CopyArrayPropertyData((ArrayPropertyData)((StructPropertyData)item.Value).Value[0], ((ArrayPropertyData)subValue.Value[0]));

                    res.Add(subKey, subValue);

                    if (count == 0)
                    {
                        // 外层的pointWeightMaps,todo:只适用一层的情况
                        var pointWeightMaps = (ArrayPropertyData)((List<PropertyData>)((ClothLODDataCommonPropertyData)((StructPropertyData)((ArrayPropertyData)targetLodData).Value[0]).Value[0]).RawValue)[5];
                        ((ArrayPropertyData)((StructPropertyData)pointWeightMaps.Value[0]).Value[0]).Value = res1.ToArray();
                    }
                    count ++;
                }
                targetWeightMaps.Value = res;

                Console.WriteLine("copy WeightMaps success");
            }
        }

        // 复制BoneData属性值
        public static void CopyBoneData(PropertyData sourceLodData, PropertyData targetLodData)
        {
            var sourceBoneDataEnumerator = handleLODData(sourceLodData, "BoneData", prop => (ArrayPropertyData)((ArrayPropertyData)prop).Clone());
            var targetBoneDataEnumerator = handleLODData(targetLodData, "BoneData", prop => ((ArrayPropertyData)prop));

            if (sourceBoneDataEnumerator.Count() != targetBoneDataEnumerator.Count())
            {
                throw new Exception("LodData sourceBoneDataEnumerator.Count() != targetBoneDataEnumerator.Count()");
            }

            var sourceBoneDataIterator = sourceBoneDataEnumerator.GetEnumerator();
            var targetBoneDataIterator = targetBoneDataEnumerator.GetEnumerator();

            while (sourceBoneDataIterator.MoveNext() && targetBoneDataIterator.MoveNext())
            {
                var sourceBoneData = (ArrayPropertyData)sourceBoneDataIterator.Current;
                var targetBoneData = (ArrayPropertyData)targetBoneDataIterator.Current;

                //if (sourceBoneData.Value.Length != targetBoneData.Value.Length)
                //{
                //    throw new Exception("BoneData sourceBoneData.Value.Length != targetBoneData.Value.Length");
                //}

                //Helper.CopyArrayPropertyData(sourceBoneData, targetBoneData);

                var temp = targetBoneData.Value[0];
                var res = new List<PropertyData>();
                foreach (var item in sourceBoneData.Value)
                {
                    var sub = (PropertyData)temp.Clone();

                    var tempBoneData = ((List<PropertyData>)sub.RawValue);
                    var dicTemp = tempBoneData.GroupBy(p => p.PropertyType).ToDictionary(g => g.Key, g => g.ToList());
                    var resBoneData = new List<PropertyData>();
                    ((IntPropertyData)tempBoneData[0]).Value = ((IntPropertyData)(((List<PropertyData>)item.RawValue)[0])).Value;
                    for (var i = 1; i < 13; i++)
                    {
                        ((UInt16PropertyData)tempBoneData[i]).Value = ((UInt16PropertyData)(((List<PropertyData>)item.RawValue)[i])).Value;
                    }
                    for (var i = 13; i < 25; i++)
                    {
                        ((FloatPropertyData)tempBoneData[i]).Value = ((FloatPropertyData)(((List<PropertyData>)item.RawValue)[i])).Value;
                    }
                    res.Add((PropertyData)sub.Clone());
                }
                targetBoneData.Value = res.ToArray();

                Console.WriteLine("copy Vertices success");
            }
        }
        static IEnumerable<PropertyData> handleLODData(PropertyData lodData, string propertyName, Func<PropertyData, PropertyData> propertyHandler)
        {
            var arrProp = (ArrayPropertyData)lodData;
            foreach (StructPropertyData data in arrProp.Value)
            {
                foreach (ClothLODDataCommonPropertyData lod in data.Value)
                {
                    foreach (PropertyData physicalMeshData in lod.Value)
                    {
                        if (Helper.StringsEqual(physicalMeshData.Name.Value.Value, "PhysicalMeshData"))
                        {
                            foreach (PropertyData propertyData in ((StructPropertyData)physicalMeshData).Value)
                            {
                                if (Helper.StringsEqual(propertyData.Name.Value.Value, propertyName))
                                {
                                    yield return propertyHandler(propertyData);
                                }
                            }
                        }

                    }
                }
            }
        }
    }
}
