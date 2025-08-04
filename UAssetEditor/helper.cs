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
    public static class Helper
    {
        public static bool StringsEqual(string t1, string t2)
        {
            return t1.Equals(t2, StringComparison.CurrentCultureIgnoreCase);
        }

        // 防止Fname报错,只适用于单层ArrayPropertyData，即item.RawValue不属于UAssetAPI
        public static void CopyArrayPropertyData(ArrayPropertyData source, ArrayPropertyData target)
        {
            var temp = target.Value[0];
            var res = new List<PropertyData>();
            foreach (var item in source.Value)
            {
                var sub = (PropertyData)temp.Clone();
                sub.RawValue = item.RawValue;
                res.Add((PropertyData)sub.Clone());
            }
            target.Value = res.ToArray();
        }
    }
}
