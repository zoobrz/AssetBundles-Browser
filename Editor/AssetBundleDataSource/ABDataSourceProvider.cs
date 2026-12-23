using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AssetBundleBrowser.AssetBundleDataSource
{
    internal class ABDataSourceProviderUtility {

        private static List<Type> s_customNodes;

        internal static List<Type> CustomABDataSourceTypes {
            get {
                if(s_customNodes == null) {
                    s_customNodes = BuildCustomABDataSourceList();
                }
                return s_customNodes;
            }
        }

        private static List<Type> BuildCustomABDataSourceList()
        {
            var properList = new List<Type>();
            properList.Add(null); //empty spot for "default" 
            // TypeCache instead of AppDomain.GetAssemblies(), which Unity 6000.7 forbids (analyzer error UAC0005)
            foreach (var type in UnityEditor.TypeCache.GetTypesDerivedFrom<ABDataSource>())
            {
                if (type.Name == "AssetDatabaseABDataSource")
                    properList[0] = type;
                else
                    properList.Add(type);
            }


            return properList;
        }
    }
}
